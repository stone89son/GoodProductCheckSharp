namespace PatchCoreSharp.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private TableLayoutPanel rootLayout = null!;
    private FlowLayoutPanel topPanel = null!;
    private SplitContainer imageSplitContainer = null!;
    private PictureBox cameraPictureBox = null!;
    private PictureBox resultPictureBox = null!;
    private TextBox logsTextBox = null!;
    private Label statusLabel = null!;
    private Label resultLabel = null!;
    private Label scoreLabel = null!;
    private ProgressBar trainingProgressBar = null!;
    private Button startCameraButton = null!;
    private Button stopCameraButton = null!;
    private Button captureButton = null!;
    private Button saveImageButton = null!;
    private Button trainButton = null!;
    private Button testLiveButton = null!;
    private Button testImageButton = null!;
    private Button saveModelButton = null!;
    private Button loadModelButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        topPanel = new FlowLayoutPanel();
        imageSplitContainer = new SplitContainer();
        cameraPictureBox = new PictureBox();
        resultPictureBox = new PictureBox();
        logsTextBox = new TextBox();
        statusLabel = new Label();
        resultLabel = new Label();
        scoreLabel = new Label();
        trainingProgressBar = new ProgressBar();
        startCameraButton = new Button();
        stopCameraButton = new Button();
        captureButton = new Button();
        saveImageButton = new Button();
        trainButton = new Button();
        testLiveButton = new Button();
        testImageButton = new Button();
        saveModelButton = new Button();
        loadModelButton = new Button();

        SuspendLayout();
        rootLayout.SuspendLayout();
        topPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)imageSplitContainer).BeginInit();
        imageSplitContainer.Panel1.SuspendLayout();
        imageSplitContainer.Panel2.SuspendLayout();
        imageSplitContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cameraPictureBox).BeginInit();
        ((System.ComponentModel.ISupportInitialize)resultPictureBox).BeginInit();

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1280, 820);
        MinimumSize = new Size(1024, 700);
        Text = "PatchCoreSharp - USB Camera AI Anomaly Detection";

        rootLayout.ColumnCount = 1;
        rootLayout.RowCount = 5;
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Padding = new Padding(12);
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));

        topPanel.Dock = DockStyle.Fill;
        topPanel.FlowDirection = FlowDirection.LeftToRight;
        topPanel.WrapContents = true;
        topPanel.Padding = new Padding(0, 0, 0, 8);

        ConfigureButton(startCameraButton, "Start Camera", StartCameraButton_Click);
        ConfigureButton(stopCameraButton, "Stop Camera", StopCameraButton_Click);
        ConfigureButton(captureButton, "Capture", CaptureButton_Click);
        ConfigureButton(saveImageButton, "Save Image", SaveImageButton_Click);
        ConfigureButton(trainButton, "Select Training Folder / Train", TrainButton_Click, 190);
        ConfigureButton(testLiveButton, "Test Live Frame", TestLiveButton_Click, 130);
        ConfigureButton(testImageButton, "Test Image File", TestImageButton_Click, 130);
        ConfigureButton(saveModelButton, "Export Model", SaveModelButton_Click, 120);
        ConfigureButton(loadModelButton, "Import Model", LoadModelButton_Click, 120);

        topPanel.Controls.AddRange([
            startCameraButton,
            stopCameraButton,
            captureButton,
            saveImageButton,
            trainButton,
            testLiveButton,
            testImageButton,
            saveModelButton,
            loadModelButton
        ]);

        imageSplitContainer.Dock = DockStyle.Fill;
        imageSplitContainer.SplitterDistance = 620;
        imageSplitContainer.BackColor = Color.White;

        ConfigurePictureBox(cameraPictureBox);
        ConfigurePictureBox(resultPictureBox);
        imageSplitContainer.Panel1.Controls.Add(cameraPictureBox);
        imageSplitContainer.Panel2.Controls.Add(resultPictureBox);

        resultLabel.AutoSize = true;
        resultLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        resultLabel.ForeColor = Color.DimGray;
        resultLabel.Text = "Result: -";

        scoreLabel.AutoSize = true;
        scoreLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        scoreLabel.ForeColor = Color.DimGray;
        scoreLabel.Text = "Score: - / Threshold: -";

        FlowLayoutPanel resultPanel = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight
        };
        resultPanel.Controls.Add(resultLabel);
        resultPanel.Controls.Add(scoreLabel);

        trainingProgressBar.Dock = DockStyle.Fill;
        trainingProgressBar.Style = ProgressBarStyle.Continuous;

        logsTextBox.Dock = DockStyle.Fill;
        logsTextBox.Multiline = true;
        logsTextBox.ScrollBars = ScrollBars.Vertical;
        logsTextBox.ReadOnly = true;
        logsTextBox.BackColor = Color.FromArgb(30, 34, 40);
        logsTextBox.ForeColor = Color.WhiteSmoke;
        logsTextBox.Font = new Font("Consolas", 9F);

        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        statusLabel.ForeColor = Color.FromArgb(40, 50, 65);
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.Text = "Status: Ready";

        rootLayout.Controls.Add(topPanel, 0, 0);
        rootLayout.Controls.Add(imageSplitContainer, 0, 1);
        rootLayout.Controls.Add(resultPanel, 0, 2);
        rootLayout.Controls.Add(trainingProgressBar, 0, 3);
        rootLayout.Controls.Add(logsTextBox, 0, 4);
        Controls.Add(rootLayout);

        imageSplitContainer.Panel1.ResumeLayout(false);
        imageSplitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)imageSplitContainer).EndInit();
        imageSplitContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)cameraPictureBox).EndInit();
        ((System.ComponentModel.ISupportInitialize)resultPictureBox).EndInit();
        topPanel.ResumeLayout(false);
        rootLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void ConfigureButton(Button button, string text, EventHandler clickHandler, int width = 110)
    {
        button.Text = text;
        button.Width = width;
        button.Height = 36;
        button.Margin = new Padding(4);
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = Color.FromArgb(45, 105, 190);
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        button.Click += clickHandler;
    }

    private static void ConfigurePictureBox(PictureBox pictureBox)
    {
        pictureBox.Dock = DockStyle.Fill;
        pictureBox.BackColor = Color.FromArgb(20, 24, 30);
        pictureBox.BorderStyle = BorderStyle.FixedSingle;
        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
    }
}
