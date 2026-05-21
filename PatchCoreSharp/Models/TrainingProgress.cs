namespace PatchCoreSharp.Models;

public sealed class TrainingProgress
{
    public int Current { get; init; }
    public int Total { get; init; }
    public int Percent => Total <= 0 ? 0 : Math.Clamp((int)Math.Round(Current * 100d / Total), 0, 100);
    public string Message { get; init; } = string.Empty;
}
