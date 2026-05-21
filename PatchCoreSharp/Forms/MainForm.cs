using OpenCvSharp;
using PatchCoreSharp.Helpers;
using PatchCoreSharp.Interfaces;
using PatchCoreSharp.Models;

namespace PatchCoreSharp.Forms;

public partial class MainForm : Form
{
    private readonly ICameraService _cameraService;
    private readonly IPatchCoreService _patchCoreService;
    private readonly IImageProcessor _imageProcessor;
    private readonly ILoggerService _logger;
    private Mat? _capturedImage;
    private Mat? _lastResultImage;

    public MainForm(ICameraService cameraService, IPatchCoreService patchCoreService, IImageProcessor imageProcessor, ILoggerService logger)
    {
        _cameraService = cameraService;
        _patchCoreService = patchCoreService;
        _imageProcessor = imageProcessor;
        _logger = logger;

        InitializeComponent();
        _cameraService.FrameReady += CameraServiceOnFrameReady;
        _logger.MessageLogged += LoggerOnMessageLogged;
        UpdateStatus("Ready");
    }

    protected override async void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        _cameraService.FrameReady -= CameraServiceOnFrameReady;
        _logger.MessageLogged -= LoggerOnMessageLogged;
        await _cameraService.StopAsync();
        _capturedImage?.Dispose();
        _lastResultImage?.Dispose();
    }

    private async void StartCameraButton_Click(object sender, EventArgs e)
    {
        await RunUiActionAsync(async () =>
        {
            await _cameraService.StartAsync(0);
            UpdateStatus("Camera running");
        });
    }

    private async void StopCameraButton_Click(object sender, EventArgs e)
    {
        await RunUiActionAsync(async () =>
        {
            await _cameraService.StopAsync();
            UpdateStatus("Camera stopped");
        });
    }

    private async void CaptureButton_Click(object sender, EventArgs e)
    {
        await RunUiActionAsync(async () =>
        {
            using Mat? frame = await _cameraService.CaptureCurrentFrameAsync();
            if (frame is null || frame.Empty())
            {
                MessageBox.Show("No camera frame is available.", "Capture", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _capturedImage?.Dispose();
            _capturedImage = frame.Clone();
            SetPictureBoxImage(resultPictureBox, _imageProcessor.ToBitmap(_capturedImage));
            UpdateStatus("Image captured");
            _logger.Info("Image captured from live camera.");
        });
    }

    private async void SaveImageButton_Click(object sender, EventArgs e)
    {
        await RunUiActionAsync(() =>
        {
            Mat? image = _lastResultImage ?? _capturedImage;
            if (image is null || image.Empty())
            {
                MessageBox.Show("Capture or test an image before saving.", "Save Image", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return Task.CompletedTask;
            }

            string? path = FileDialogHelper.SelectSaveImagePath();
            if (path is null)
            {
                return Task.CompletedTask;
            }

            _imageProcessor.SaveImage(image, path);
            _logger.Info($"Image saved: {path}");
            UpdateStatus("Image saved");
            return Task.CompletedTask;
        });
    }

    private async void TrainButton_Click(object sender, EventArgs e)
    {
        string? folder = FileDialogHelper.SelectFolder("Select folder containing GOOD training images");
        if (folder is null)
        {
            return;
        }

        await RunUiActionAsync(async () =>
        {
            trainingProgressBar.Value = 0;
            Progress<TrainingProgress> progress = new(value =>
            {
                trainingProgressBar.Value = value.Percent;
                UpdateStatus(value.Message);
            });

            await _patchCoreService.TrainAsync(folder, progress);
            trainingProgressBar.Value = 100;
            UpdateStatus("Training completed");
        });
    }

    private async void TestLiveButton_Click(object sender, EventArgs e)
    {
        await RunUiActionAsync(async () =>
        {
            using Mat? frame = await _cameraService.CaptureCurrentFrameAsync();
            if (frame is null || frame.Empty())
            {
                MessageBox.Show("No live frame is available.", "Inference", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await DisplayInferenceAsync(frame);
        });
    }

    private async void TestImageButton_Click(object sender, EventArgs e)
    {
        string? path = FileDialogHelper.SelectImageFile();
        if (path is null)
        {
            return;
        }

        await RunUiActionAsync(async () =>
        {
            using Mat image = _imageProcessor.LoadImage(path);
            await DisplayInferenceAsync(image);
        });
    }

    private async void SaveModelButton_Click(object sender, EventArgs e)
    {
        await RunUiActionAsync(async () =>
        {
            string? path = FileDialogHelper.SelectSaveModelPath();
            if (path is not null)
            {
                await _patchCoreService.SaveModelAsync(path);
                UpdateStatus("Model saved");
            }
        });
    }

    private async void LoadModelButton_Click(object sender, EventArgs e)
    {
        await RunUiActionAsync(async () =>
        {
            string? path = FileDialogHelper.SelectModelFile();
            if (path is not null)
            {
                await _patchCoreService.LoadModelAsync(path);
                UpdateStatus("Model loaded");
            }
        });
    }

    private async Task DisplayInferenceAsync(Mat image)
    {
        InferenceResult result = await _patchCoreService.InferAsync(image);
        _lastResultImage?.Dispose();
        _lastResultImage = result.ResultImage?.Clone();

        if (_lastResultImage is not null)
        {
            SetPictureBoxImage(resultPictureBox, _imageProcessor.ToBitmap(_lastResultImage));
        }

        resultLabel.Text = $"Result: {result.Label}";
        scoreLabel.Text = $"Score: {result.Score:F4} / Threshold: {result.Threshold:F4}";
        resultLabel.ForeColor = result.IsGood ? Color.SeaGreen : Color.Firebrick;
        UpdateStatus($"Inference: {result.Label}");
    }

    private void CameraServiceOnFrameReady(object? sender, CameraFrameEventArgs e)
    {
        try
        {
            using Mat frame = e.Frame;
            Bitmap bitmap = _imageProcessor.ToBitmap(frame);
            if (cameraPictureBox.InvokeRequired)
            {
                cameraPictureBox.BeginInvoke(() => SetPictureBoxImage(cameraPictureBox, bitmap));
            }
            else
            {
                SetPictureBoxImage(cameraPictureBox, bitmap);
            }
        }
        catch (Exception ex)
        {
            _logger.Error("Unable to display camera frame", ex);
        }
    }

    private void LoggerOnMessageLogged(object? sender, string message)
    {
        if (logsTextBox.InvokeRequired)
        {
            logsTextBox.BeginInvoke(() => AppendLog(message));
        }
        else
        {
            AppendLog(message);
        }
    }

    private async Task RunUiActionAsync(Func<Task> action)
    {
        SetButtonsEnabled(false);
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            _logger.Error("Operation failed", ex);
            MessageBox.Show(ex.Message, "PatchCoreSharp", MessageBoxButtons.OK, MessageBoxIcon.Error);
            UpdateStatus("Error");
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private void SetButtonsEnabled(bool enabled)
    {
        foreach (Control control in topPanel.Controls)
        {
            if (control is Button button)
            {
                button.Enabled = enabled;
            }
        }
    }

    private void SetPictureBoxImage(PictureBox pictureBox, Bitmap bitmap)
    {
        Image? previous = pictureBox.Image;
        pictureBox.Image = bitmap;
        previous?.Dispose();
    }

    private void AppendLog(string message)
    {
        logsTextBox.AppendText(message + Environment.NewLine);
    }

    private void UpdateStatus(string status)
    {
        statusLabel.Text = $"Status: {status}";
    }
}
