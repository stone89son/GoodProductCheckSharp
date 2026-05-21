using OpenCvSharp;
using PatchCoreSharp.Configuration;
using PatchCoreSharp.Helpers;
using PatchCoreSharp.Interfaces;
using PatchCoreSharp.Models;

namespace PatchCoreSharp.Services;

public sealed class OpenCvImageProcessor : IImageProcessor
{
    private readonly AppSettings _settings;

    public OpenCvImageProcessor(AppSettings settings)
    {
        _settings = settings;
    }

    public Mat LoadImage(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Image file was not found.", path);
        }

        Mat image = Cv2.ImRead(path, ImreadModes.Color);
        if (image.Empty())
        {
            image.Dispose();
            throw new InvalidOperationException($"Unable to load image: {path}");
        }

        return image;
    }

    public Mat Preprocess(Mat image, int width, int height)
    {
        if (image.Empty())
        {
            throw new ArgumentException("Image is empty.", nameof(image));
        }

        Mat resized = new();
        Cv2.Resize(image, resized, new OpenCvSharp.Size(width, height), 0, 0, InterpolationFlags.Area);
        return resized;
    }

    public IReadOnlyList<PatchFeature> ExtractPatchFeatures(Mat preprocessed, int patchSize, int stride)
    {
        if (preprocessed.Empty())
        {
            throw new ArgumentException("Image is empty.", nameof(preprocessed));
        }

        using Mat bgr = EnsureBgr(preprocessed);
        using Mat gray = new();
        using Mat grayFloat = new();
        using Mat edges = new();
        Cv2.CvtColor(bgr, gray, ColorConversionCodes.BGR2GRAY);
        gray.ConvertTo(grayFloat, MatType.CV_32F, 1d / 255d);
        Cv2.Canny(gray, edges, 70, 150);

        List<PatchFeature> features = [];
        for (int y = 0; y <= bgr.Rows - patchSize; y += stride)
        {
            for (int x = 0; x <= bgr.Cols - patchSize; x += stride)
            {
                Rect roi = new(x, y, patchSize, patchSize);
                using Mat patch = new(bgr, roi);
                using Mat grayPatch = new(grayFloat, roi);
                using Mat edgePatch = new(edges, roi);

                Scalar mean = Cv2.Mean(patch);
                Cv2.MeanStdDev(grayPatch, out Scalar grayMean, out Scalar grayStd);
                double edgeDensity = Cv2.CountNonZero(edgePatch) / (double)(patchSize * patchSize);
                double centerX = (x + patchSize / 2d) / Math.Max(1, bgr.Cols);
                double centerY = (y + patchSize / 2d) / Math.Max(1, bgr.Rows);

                features.Add(new PatchFeature
                {
                    X = x,
                    Y = y,
                    Width = patchSize,
                    Height = patchSize,
                    Values =
                    [
                        mean.Val0 / 255d,
                        mean.Val1 / 255d,
                        mean.Val2 / 255d,
                        grayMean.Val0,
                        grayStd.Val0,
                        edgeDensity,
                        centerX * 0.25d,
                        centerY * 0.25d
                    ]
                });
            }
        }

        return features;
    }

    public Mat BuildHeatmap(OpenCvSharp.Size imageSize, IReadOnlyList<PatchFeature> patchFeatures, IReadOnlyList<double> anomalyDistances, int patchSize, int stride)
    {
        if (patchFeatures.Count != anomalyDistances.Count)
        {
            throw new ArgumentException("Patch feature and distance counts do not match.");
        }

        using Mat scores = new(imageSize, MatType.CV_32F, Scalar.All(0));
        using Mat counts = new(imageSize, MatType.CV_32F, Scalar.All(0));
        double max = anomalyDistances.Count == 0 ? 1d : Math.Max(1e-9, anomalyDistances.Max());

        for (int i = 0; i < patchFeatures.Count; i++)
        {
            PatchFeature patch = patchFeatures[i];
            Rect roi = new(patch.X, patch.Y, Math.Min(patch.Width, imageSize.Width - patch.X), Math.Min(patch.Height, imageSize.Height - patch.Y));
            if (roi.Width <= 0 || roi.Height <= 0)
            {
                continue;
            }

            using Mat scoreRoi = new(scores, roi);
            using Mat countRoi = new(counts, roi);
            scoreRoi.SetTo(anomalyDistances[i] / max, null);
            Cv2.Add(countRoi, Scalar.All(1), countRoi);
        }

        using Mat normalized = new();
        using Mat safeCounts = new();
        Cv2.Add(counts, Scalar.All(1e-6), safeCounts);
        Cv2.Divide(scores, safeCounts, normalized);
        using Mat byteMap = new();
        normalized.ConvertTo(byteMap, MatType.CV_8U, 255);
        Mat colorMap = new();
        Cv2.ApplyColorMap(byteMap, colorMap, ColormapTypes.Jet);
        return colorMap;
    }

    public Mat OverlayHeatmap(Mat original, Mat heatmap, double alpha = 0.45)
    {
        using Mat baseImage = EnsureBgr(original);
        using Mat resizedHeatmap = new();
        Cv2.Resize(heatmap, resizedHeatmap, baseImage.Size());
        Mat overlay = new();
        Cv2.AddWeighted(baseImage, 1d - alpha, resizedHeatmap, alpha, 0, overlay);
        return overlay;
    }

    public Bitmap ToBitmap(Mat image) => BitmapConverterHelper.ToBitmapSafe(image);

    public void SaveImage(Mat image, string path)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!Cv2.ImWrite(path, image))
        {
            throw new InvalidOperationException($"Unable to save image: {path}");
        }
    }

    private static Mat EnsureBgr(Mat image)
    {
        Mat result = new();
        if (image.Channels() == 1)
        {
            Cv2.CvtColor(image, result, ColorConversionCodes.GRAY2BGR);
        }
        else if (image.Channels() == 4)
        {
            Cv2.CvtColor(image, result, ColorConversionCodes.BGRA2BGR);
        }
        else
        {
            image.CopyTo(result);
        }

        return result;
    }
}
