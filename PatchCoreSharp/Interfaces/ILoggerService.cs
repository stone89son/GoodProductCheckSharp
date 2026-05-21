namespace PatchCoreSharp.Interfaces;

public interface ILoggerService
{
    event EventHandler<string>? MessageLogged;
    void Info(string message);
    void Warning(string message);
    void Error(string message, Exception? exception = null);
}
