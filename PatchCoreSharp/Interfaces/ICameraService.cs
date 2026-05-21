using OpenCvSharp;
using PatchCoreSharp.Models;

namespace PatchCoreSharp.Interfaces;

public interface ICameraService : IAsyncDisposable
{
    event EventHandler<CameraFrameEventArgs>? FrameReady;
    bool IsRunning { get; }
    Task StartAsync(int cameraIndex, CancellationToken cancellationToken = default);
    Task StopAsync();
    Task<Mat?> CaptureCurrentFrameAsync();
}
