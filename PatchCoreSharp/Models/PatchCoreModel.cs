namespace PatchCoreSharp.Models;

public sealed class PatchCoreModel
{
    public string Version { get; init; } = "1.0";
    public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;
    public int ImageWidth { get; init; }
    public int ImageHeight { get; init; }
    public int PatchSize { get; init; }
    public int PatchStride { get; init; }
    public double Threshold { get; set; }
    public int TrainingImageCount { get; init; }
    public List<PatchFeature> MemoryBank { get; init; } = [];
}
