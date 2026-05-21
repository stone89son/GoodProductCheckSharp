using OpenCvSharp;
using PatchCoreSharp.Interfaces;
using PatchCoreSharp.Models;

namespace PatchCoreSharp.Services;

public sealed class OpenCvCameraService : ICameraService
{
    private readonly ILoggerService _logger;
    private readonly object _syncRoot = new();
    private VideoCapture? _capture;
    private CancellationTokenSource? _cameraCts;
    private Task? _captureTask;
    private Mat? _currentFrame;

    public OpenCvCameraService(ILoggerService logger)
    {
        _logger = logger;
    }

    public event EventHandler<CameraFrameEventArgs>? FrameReady;

    public bool IsRunning { get; private set; }

    public Task StartAsync(int cameraIndex, CancellationToken cancellationToken = default)
    {
        if (IsRunning)
        {
            return Task.CompletedTask;
        }

        _capture = new VideoCapture(cameraIndex);
        if (!_capture.IsOpened())
        {
            _capture.Dispose();
            _capture = null;
            throw new InvalidOperationException($"Unable to open camera index {cameraIndex}.");
        }

        _cameraCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        IsRunning = true;
        _captureTask = Task.Run(() => CaptureLoop(_cameraCts.Token), CancellationToken.None);
        _logger.Info($"Camera {cameraIndex} started.");
        return Task.CompletedTask;
    }

    public async Task StopAsync()
    {
        if (!IsRunning)
        {
            return;
        }

        _cameraCts?.Cancel();
        if (_captureTask is not null)
        {
            try
            {
                await _captureTask.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
        }

        lock (_syncRoot)
        {
            _currentFrame?.Dispose();
            _currentFrame = null;
        }

        _capture?.Release();
        _capture?.Dispose();
        _capture = null;
        _cameraCts?.Dispose();
        _cameraCts = null;
        _captureTask = null;
        IsRunning = false;
        _logger.Info("Camera stopped.");
    }

    public Task<Mat?> CaptureCurrentFrameAsync()
    {
        lock (_syncRoot)
        {
            return Task.FromResult(_currentFrame?.Clone());
        }
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync().ConfigureAwait(false);
    }

    private async Task CaptureLoop(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && _capture is not null)
            {
                using Mat frame = new();
                if (!_capture.Read(frame) || frame.Empty())
                {
                    await Task.Delay(30, cancellationToken).ConfigureAwait(false);
                    continue;
                }

                Mat eventFrame = frame.Clone();
                lock (_syncRoot)
                {
                    _currentFrame?.Dispose();
                    _currentFrame = frame.Clone();
                }

                FrameReady?.Invoke(this, new CameraFrameEventArgs(eventFrame));
                await Task.Delay(15, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            _logger.Error("Camera capture failed", ex);
        }
    }
}
