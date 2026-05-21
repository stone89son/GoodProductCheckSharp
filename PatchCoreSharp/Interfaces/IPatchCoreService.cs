using OpenCvSharp;
using PatchCoreSharp.Models;

namespace PatchCoreSharp.Interfaces;

public interface IPatchCoreService
{
    bool HasModel { get; }
    PatchCoreModel? CurrentModel { get; }
    Task<PatchCoreModel> TrainAsync(string trainingFolder, IProgress<TrainingProgress>? progress = null, CancellationToken cancellationToken = default);
    Task<InferenceResult> InferAsync(Mat image, CancellationToken cancellationToken = default);
    Task<InferenceResult> InferFileAsync(string imagePath, CancellationToken cancellationToken = default);
    Task SaveModelAsync(string path, CancellationToken cancellationToken = default);
    Task LoadModelAsync(string path, CancellationToken cancellationToken = default);
}
