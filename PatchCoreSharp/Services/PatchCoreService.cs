using OpenCvSharp;
using PatchCoreSharp.Configuration;
using PatchCoreSharp.Interfaces;
using PatchCoreSharp.Models;

namespace PatchCoreSharp.Services;

public sealed class PatchCoreService : IPatchCoreService
{
    private static readonly string[] SupportedExtensions = [".png", ".jpg", ".jpeg", ".bmp", ".tif", ".tiff"];
    private readonly AppSettings _settings;
    private readonly IImageProcessor _imageProcessor;
    private readonly IModelStorageService _modelStorage;
    private readonly ILoggerService _logger;

    public PatchCoreService(AppSettings settings, IImageProcessor imageProcessor, IModelStorageService modelStorage, ILoggerService logger)
    {
        _settings = settings;
        _imageProcessor = imageProcessor;
        _modelStorage = modelStorage;
        _logger = logger;
    }

    public bool HasModel => CurrentModel is not null;

    public PatchCoreModel? CurrentModel { get; private set; }

    public async Task<PatchCoreModel> TrainAsync(string trainingFolder, IProgress<TrainingProgress>? progress = null, CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(trainingFolder))
        {
            throw new DirectoryNotFoundException($"Training folder was not found: {trainingFolder}");
        }

        List<string> imagePaths = Directory.EnumerateFiles(trainingFolder)
            .Where(path => SupportedExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
            .ToList();

        if (File.Exists(_settings.GoodReferencePath) && !imagePaths.Contains(_settings.GoodReferencePath, StringComparer.OrdinalIgnoreCase))
        {
            imagePaths.Insert(0, _settings.GoodReferencePath);
        }

        if (imagePaths.Count == 0)
        {
            throw new InvalidOperationException("No GOOD training images were found.");
        }

        _logger.Info($"Training started with {imagePaths.Count} GOOD image(s).");
        List<IReadOnlyList<PatchFeature>> trainingFeatures = [];
        List<PatchFeature> memoryBank = [];

        for (int i = 0; i < imagePaths.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string path = imagePaths[i];
            progress?.Report(new TrainingProgress { Current = i, Total = imagePaths.Count, Message = $"Processing {Path.GetFileName(path)}" });

            using Mat image = _imageProcessor.LoadImage(path);
            using Mat preprocessed = _imageProcessor.Preprocess(image, _settings.PreprocessWidth, _settings.PreprocessHeight);
            IReadOnlyList<PatchFeature> features = _imageProcessor.ExtractPatchFeatures(preprocessed, _settings.PatchSize, _settings.PatchStride);
            trainingFeatures.Add(features);
            memoryBank.AddRange(features.Select(ClonePatchFeature));
            await Task.Yield();
        }

        PatchCoreModel model = new()
        {
            ImageWidth = _settings.PreprocessWidth,
            ImageHeight = _settings.PreprocessHeight,
            PatchSize = _settings.PatchSize,
            PatchStride = _settings.PatchStride,
            TrainingImageCount = imagePaths.Count,
            MemoryBank = memoryBank
        };

        model.Threshold = CalculateThreshold(trainingFeatures, model.MemoryBank);
        CurrentModel = model;
        await SaveModelAsync(_settings.DefaultModelPath, cancellationToken).ConfigureAwait(false);
        progress?.Report(new TrainingProgress { Current = imagePaths.Count, Total = imagePaths.Count, Message = "Training completed" });
        _logger.Info($"Training completed. Features: {memoryBank.Count}, threshold: {model.Threshold:F4}");
        return model;
    }

    public Task<InferenceResult> InferAsync(Mat image, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        PatchCoreModel model = CurrentModel ?? throw new InvalidOperationException("No model is loaded. Train or import a model first.");
        using Mat preprocessed = _imageProcessor.Preprocess(image, model.ImageWidth, model.ImageHeight);
        IReadOnlyList<PatchFeature> features = _imageProcessor.ExtractPatchFeatures(preprocessed, model.PatchSize, model.PatchStride);
        IReadOnlyList<double> distances = features.Select(feature => NearestDistance(feature, model.MemoryBank)).ToList();
        double score = CalculateImageScore(distances);
        using Mat heatmapSmall = _imageProcessor.BuildHeatmap(preprocessed.Size(), features, distances, model.PatchSize, model.PatchStride);
        using Mat heatmap = new();
        Cv2.Resize(heatmapSmall, heatmap, image.Size());
        Mat resultImage = _imageProcessor.OverlayHeatmap(image, heatmap);

        InferenceResult result = new()
        {
            IsGood = score <= model.Threshold,
            Score = score,
            Threshold = model.Threshold,
            ResultImage = resultImage,
            Heatmap = heatmap.Clone()
        };

        _logger.Info($"Inference result: {result.Label}, score: {score:F4}, threshold: {model.Threshold:F4}");
        return Task.FromResult(result);
    }

    public async Task<InferenceResult> InferFileAsync(string imagePath, CancellationToken cancellationToken = default)
    {
        using Mat image = _imageProcessor.LoadImage(imagePath);
        return await InferAsync(image, cancellationToken).ConfigureAwait(false);
    }

    public async Task SaveModelAsync(string path, CancellationToken cancellationToken = default)
    {
        PatchCoreModel model = CurrentModel ?? throw new InvalidOperationException("No model is available to save.");
        await _modelStorage.SaveAsync(model, path, cancellationToken).ConfigureAwait(false);
        _logger.Info($"Model saved: {path}");
    }

    public async Task LoadModelAsync(string path, CancellationToken cancellationToken = default)
    {
        CurrentModel = await _modelStorage.LoadAsync(path, cancellationToken).ConfigureAwait(false);
        _logger.Info($"Model loaded: {path}");
    }

    private double CalculateThreshold(IReadOnlyList<IReadOnlyList<PatchFeature>> trainingFeatures, IReadOnlyList<PatchFeature> memoryBank)
    {
        List<double> scores = [];
        foreach (IReadOnlyList<PatchFeature> imageFeatures in trainingFeatures)
        {
            List<double> distances = [];
            foreach (PatchFeature feature in imageFeatures)
            {
                double distance = memoryBank
                    .Where(memory => memory.X != feature.X || memory.Y != feature.Y || !ReferenceEquals(memory.Values, feature.Values))
                    .Select(memory => Euclidean(feature.Values, memory.Values))
                    .DefaultIfEmpty(0d)
                    .Min();
                distances.Add(distance);
            }

            scores.Add(CalculateImageScore(distances));
        }

        double percentile = Percentile(scores, 0.95);
        return Math.Max(0.02d, percentile * _settings.ThresholdMargin);
    }

    private static double CalculateImageScore(IReadOnlyList<double> distances)
    {
        if (distances.Count == 0)
        {
            return 0d;
        }

        double max = distances.Max();
        double topMean = distances.OrderByDescending(x => x).Take(Math.Max(1, distances.Count / 10)).Average();
        return (max * 0.7d) + (topMean * 0.3d);
    }

    private static double NearestDistance(PatchFeature feature, IReadOnlyList<PatchFeature> memoryBank)
    {
        double best = double.MaxValue;
        foreach (PatchFeature memory in memoryBank)
        {
            double distance = Euclidean(feature.Values, memory.Values);
            if (distance < best)
            {
                best = distance;
            }
        }

        return best == double.MaxValue ? 0d : best;
    }

    private static double Euclidean(IReadOnlyList<double> left, IReadOnlyList<double> right)
    {
        double sum = 0d;
        int length = Math.Min(left.Count, right.Count);
        for (int i = 0; i < length; i++)
        {
            double delta = left[i] - right[i];
            sum += delta * delta;
        }

        return Math.Sqrt(sum);
    }

    private static double Percentile(IReadOnlyList<double> values, double percentile)
    {
        if (values.Count == 0)
        {
            return 0d;
        }

        List<double> sorted = values.OrderBy(x => x).ToList();
        int index = Math.Clamp((int)Math.Ceiling(percentile * sorted.Count) - 1, 0, sorted.Count - 1);
        return sorted[index];
    }

    private static PatchFeature ClonePatchFeature(PatchFeature feature) => new()
    {
        X = feature.X,
        Y = feature.Y,
        Width = feature.Width,
        Height = feature.Height,
        Values = feature.Values.ToArray()
    };
}
