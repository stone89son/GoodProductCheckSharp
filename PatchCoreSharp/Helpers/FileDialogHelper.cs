namespace PatchCoreSharp.Helpers;

public static class FileDialogHelper
{
    public static string? SelectFolder(string description)
    {
        using FolderBrowserDialog dialog = new()
        {
            Description = description,
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true
        };

        return dialog.ShowDialog() == DialogResult.OK ? dialog.SelectedPath : null;
    }

    public static string? SelectImageFile()
    {
        using OpenFileDialog dialog = new()
        {
            Title = "Select image",
            Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp;*.tif;*.tiff|All files|*.*"
        };

        return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
    }

    public static string? SelectModelFile()
    {
        using OpenFileDialog dialog = new()
        {
            Title = "Load PatchCore model",
            Filter = "PatchCore model|*.json|All files|*.*"
        };

        return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
    }

    public static string? SelectSaveImagePath()
    {
        using SaveFileDialog dialog = new()
        {
            Title = "Save image",
            Filter = "PNG image|*.png|JPEG image|*.jpg|Bitmap image|*.bmp",
            FileName = $"capture_{DateTime.Now:yyyyMMdd_HHmmss}.png"
        };

        return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
    }

    public static string? SelectSaveModelPath()
    {
        using SaveFileDialog dialog = new()
        {
            Title = "Save PatchCore model",
            Filter = "PatchCore model|*.json",
            FileName = "patchcore-model.json"
        };

        return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
    }
}
