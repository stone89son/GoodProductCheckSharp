using OpenCvSharp;
using PatchCoreSharp.Models;

namespace PatchCoreSharp.Interfaces;

public interface IImageProcessor
{
    Mat LoadImage(string path);
    Mat Preprocess(Mat image, int width, int height);
    IReadOnlyList<PatchFeature> ExtractPatchFeatures(Mat preprocessed, int patchSize, int stride);
    Mat BuildHeatmap(OpenCvSharp.Size imageSize, IReadOnlyList<PatchFeature> patchFeatures, IReadOnlyList<double> anomalyDistances, int patchSize, int stride);
    Mat OverlayHeatmap(Mat original, Mat heatmap, double alpha = 0.45);
    Bitmap ToBitmap(Mat image);
    void SaveImage(Mat image, string path);
}
