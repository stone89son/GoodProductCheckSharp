namespace PatchCoreSharp.Configuration;

public sealed class AppSettings
{
    public int PreprocessWidth { get; init; } = 224;
    public int PreprocessHeight { get; init; } = 224;
    public int PatchSize { get; init; } = 16;
    public int PatchStride { get; init; } = 16;
    public double ThresholdMargin { get; init; } = 1.25;
    public string DefaultModelPath { get; init; } = Path.Combine(AppContext.BaseDirectory, "Models", "patchcore-model.json");
    public string GoodReferencePath { get; init; } = Path.Combine(AppContext.BaseDirectory, "assets", "good_product.png");
}
