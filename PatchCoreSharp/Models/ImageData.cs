using OpenCvSharp;

namespace PatchCoreSharp.Models;

public sealed class ImageData
{
    public required string Source { get; init; }
    public required Mat Image { get; init; }
}
