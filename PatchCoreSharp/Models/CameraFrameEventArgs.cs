using OpenCvSharp;

namespace PatchCoreSharp.Models;

public sealed class CameraFrameEventArgs : EventArgs
{
    public CameraFrameEventArgs(Mat frame)
    {
        Frame = frame;
    }

    public Mat Frame { get; }
}
