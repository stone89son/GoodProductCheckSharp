using PatchCoreSharp.Interfaces;

namespace PatchCoreSharp.Services;

public sealed class UiLoggerService : ILoggerService
{
    public event EventHandler<string>? MessageLogged;

    public void Info(string message) => Log("INFO", message);

    public void Warning(string message) => Log("WARN", message);

    public void Error(string message, Exception? exception = null)
    {
        string details = exception is null ? message : $"{message}: {exception.Message}";
        Log("ERROR", details);
    }

    private void Log(string level, string message)
    {
        MessageLogged?.Invoke(this, $"[{DateTime.Now:HH:mm:ss}] {level}: {message}");
    }
}
