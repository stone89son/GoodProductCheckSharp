using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace PatchCoreSharp.Helpers;

public static class BitmapConverterHelper
{
    public static Bitmap ToBitmapSafe(Mat image)
    {
        if (image.Empty())
        {
            throw new ArgumentException("Image is empty.", nameof(image));
        }

        using Mat display = new();
        if (image.Channels() == 1)
        {
            Cv2.CvtColor(image, display, ColorConversionCodes.GRAY2BGR);
        }
        else
        {
            image.CopyTo(display);
        }

        return BitmapConverter.ToBitmap(display);
    }
}
