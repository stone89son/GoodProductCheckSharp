using OpenCvSharp;

namespace PatchCoreSharp.Models;

public sealed class InferenceResult
{
    public bool IsGood { get; init; }
    public string Label => IsGood ? "GOOD" : "NG";
    public double Score { get; init; }
    public double Threshold { get; init; }
    public Mat? ResultImage { get; init; }
    public Mat? Heatmap { get; init; }
}
