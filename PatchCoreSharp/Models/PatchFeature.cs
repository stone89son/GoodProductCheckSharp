namespace PatchCoreSharp.Models;

public sealed class PatchFeature
{
    public int X { get; init; }
    public int Y { get; init; }
    public int Width { get; init; }
    public int Height { get; init; }
    public double[] Values { get; init; } = [];
}
