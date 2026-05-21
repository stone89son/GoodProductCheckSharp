namespace PatchCoreSharp.Models;

public sealed class TrainingOptions
{
    public required string TrainingFolder { get; init; }
    public bool IncludeReferenceImage { get; init; } = true;
}
