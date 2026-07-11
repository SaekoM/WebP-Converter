using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WebP_Converter
{
    public partial class Form1 : Form
    {
        private string[] inputFilePaths;
        private int originalWidth;
        private int originalHeight;
        private double originalFps;
        private ProgressBar progressBar;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "WebP Converter";
            this.Size = new Size(500, 350);

            //Drop Zone
            Label dropLabel = new Label
            {
                Text = "Drag and drop a video files here",
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 100
            };
            dropLabel.AllowDrop = true;
            dropLabel.DragEnter += OnDragEnter;
            dropLabel.DragDrop += OnDragDrop;
            this.Controls.Add(dropLabel);

            // Type Label
            typeLabel = new Label() { Top = 100, Left = 30 };
            typeLabel.Text = "Type:";
            typeLabel.Size = new Size(100, 20);
            this.Controls.Add(typeLabel);

            // Quality Label
            qualityLabel = new Label() { Top = 100, Left = 250 };
            qualityLabel.Text = "Quality:";
            qualityLabel.Size = new Size(100, 20);
            this.Controls.Add(qualityLabel);


            // Resolution Label
            resolutionLabel = new Label() { Top = 150, Left = 30 };
            resolutionLabel.Text = "Resolution:";
            resolutionLabel.Size = new Size(100, 20);
            this.Controls.Add(resolutionLabel);

            // Frame Rate Label
            frameRateLabel = new Label() { Top = 150, Left = 250 }; ;
            frameRateLabel.Text = "Frame Rate:";
            frameRateLabel.Size = new Size(100, 20);
            this.Controls.Add(frameRateLabel);

            //Drop Downs
            typeComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Top = 120, Left = 30, Width = 200 };
            qualityComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Top = 120, Left = 250, Width = 200 };
            resolutionComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Top = 170, Left = 30, Width = 200 };
            frameRateComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Top = 170, Left = 250, Width = 200 };
            Button convertButton = new Button { Text = "Convert", Top = 210, Left = 30, Width = 100 };
            convertButton.Click += OnConvertClick;

            typeComboBox.SelectedValueChanged += OnTypeChange;
            ToggleQualityControl(false);

            //Progress Bar
            progressBar = new ProgressBar
            {
                Style = ProgressBarStyle.Continuous,
                Top = 250,
                Left = 30,
                Width = 420,
                Visible = false,
                Minimum = 0,
                Maximum = 100
            };
            this.Controls.Add(progressBar);

            this.Controls.Add(typeComboBox);
            this.Controls.Add(qualityComboBox);
            this.Controls.Add(resolutionComboBox);
            this.Controls.Add(frameRateComboBox);
            this.Controls.Add(convertButton);

            //Status Label
            statusLabel = new Label();
            statusLabel.Text = "Ready.";
            statusLabel.AutoSize = true;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.Location = new Point(10, this.ClientSize.Height - 30);
            statusLabel.Size = new Size(this.ClientSize.Width - 20, 20);
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(statusLabel);
        }

        private void OnTypeChange(object? sender, EventArgs e)
        {
            if (typeComboBox.SelectedItem.ToString() == "AV1")
            {
                ToggleQualityControl(true);
                qualityComboBox.SelectedIndex = 4;
            }
            else
            {
                ToggleQualityControl(false);
                qualityComboBox.SelectedIndex = 0;
            }
        }

        private void ToggleQualityControl(bool visible)
        {
            qualityLabel.Visible = visible;
            qualityComboBox.Visible = visible;
            qualityComboBox.Enabled = visible;
        }

        private void OnDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length >= 1 && Path.GetExtension(files[0]).ToLower() == ".mp4")
                    e.Effect = DragDropEffects.Copy;
            }
        }

        private void OnDragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            inputFilePaths = files;
            ExtractVideoInfo();
            PopulateDropdowns();
        }

        private void ExtractVideoInfo()
        {
            string args = $"-v error -select_streams v:0 -show_entries stream=width,height,r_frame_rate -of default=noprint_wrappers=1 \"{inputFilePaths[0]}\"";

            string ffprobePath = GetFFmpegPath("ffprobe.exe");
            ProcessStartInfo psi = new ProcessStartInfo(ffprobePath, args)
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            Process proc = Process.Start(psi);
            string output = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit();

            Match widthMatch = Regex.Match(output, "width=(\\d+)");
            Match heightMatch = Regex.Match(output, "height=(\\d+)");
            Match fpsMatch = Regex.Match(output, "r_frame_rate=(\\d+)/(\\d+)");

            if (widthMatch.Success && heightMatch.Success && fpsMatch.Success)
            {
                originalWidth = int.Parse(widthMatch.Groups[1].Value);
                originalHeight = int.Parse(heightMatch.Groups[1].Value);
                int num = int.Parse(fpsMatch.Groups[1].Value);
                int den = int.Parse(fpsMatch.Groups[2].Value);
                originalFps = (double)num / den;
            }
        }

        private void PopulateDropdowns()
        {
            typeComboBox.Items.Clear();
            qualityComboBox.Items.Clear();
            resolutionComboBox.Items.Clear();
            frameRateComboBox.Items.Clear();

            typeComboBox.Items.AddRange(["WEBP", "AV1"]);

            var resolutions = GetScaledResolutions(originalWidth, originalHeight);
            resolutionComboBox.Items.AddRange(resolutions.ToArray());
            resolutionComboBox.SelectedIndex = 0;

            // Add frame rate options
            List<int> frameRates = new() { 60, 50, 40, 30, 25, 20, 15, 10 };
            foreach (int fr in frameRates)
            {
                if (fr <= originalFps)
                    frameRateComboBox.Items.Add(fr.ToString());
            }

            List<string> numericQuality = new List<string>() { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13" };
            qualityComboBox.Items.AddRange(numericQuality.ToArray());
            qualityComboBox.Enabled = false;
            qualityComboBox.SelectedIndex = 0;

            // Select defaults
            if (typeComboBox.Items.Count > 0)
                typeComboBox.SelectedIndex = 0;
            if (resolutionComboBox.Items.Count > 0)
                resolutionComboBox.SelectedIndex = 0;
            if (frameRateComboBox.Items.Count > 0)
                frameRateComboBox.SelectedIndex = 0;
        }

        private async void OnConvertClick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(inputFilePaths[0])) 
                return;

            string resolution = resolutionComboBox.SelectedItem.ToString();
            string fps = frameRateComboBox.SelectedItem.ToString();
            string type = typeComboBox.SelectedItem.ToString();
            string quality = qualityComboBox.SelectedItem.ToString();

            string args = string.Empty;

            int countText = 0;
            foreach (string file in inputFilePaths)
            {
                if (type == "WEBP")
                {
                    string outputFilePath = Path.ChangeExtension(file, ".webp");
                    args = $"-i \"{file}\" -vcodec libwebp -filter:v fps={fps} -lossless 1 -loop 0 -preset default -an -vsync 0 -s {resolution} -y \"{outputFilePath}\"";
                }
                else if (type == "AV1")
                {
                    string outputFilePath = Path.ChangeExtension(file, ".mkv");
                    args = $"-i \"{file}\" -c:v libsvtav1 -crf 30 -b:v 0 -filter:v fps={fps} -preset {quality} -vsync 0 -s {resolution} -y \"{outputFilePath}\"";
                }

                int totalFrames = CalculateExpectedOutputFrames(file, double.Parse(fps));
                progressBar.Maximum = totalFrames;

                progressBar.Value = 0;
                progressBar.Visible = true;

                string ffmpegPath = GetFFmpegPath("ffmpeg.exe");
                ProcessStartInfo psi = new(ffmpegPath, args)
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true
                };

                var process = new Process { StartInfo = psi };
                process.Start();

                countText++;

                await Task.Run(() =>
                {
                    string line;
                    while ((line = process.StandardError.ReadLine()) != null)
                    {
                        Match match = Regex.Match(line, @"frame=\s*(\d+)");
                        if (match.Success)
                        {
                            int currentFrame = int.Parse(match.Groups[1].Value);

                            int cappedFrame = Math.Min(currentFrame, totalFrames);
                            Invoke(() => progressBar.Value = cappedFrame);
                            Invoke(() => statusLabel.Text = $"Processing video {countText} frame {currentFrame} of {totalFrames}...");
                        }
                    }
                });

                process.WaitForExit();

                Invoke(() =>
                {
                    progressBar.Visible = false;
                    progressBar.Value = 0;
                });
            }

            Invoke(() => statusLabel.Text = "Conversion completed successfully!");
        }

        private string GetFFmpegPath(string exeName)
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(appDir, "ffmpeg", exeName);
        }

        private int CalculateExpectedOutputFrames(string filePath, double selectedFps)
        {
            double duration = GetVideoDuration(filePath);
            return (int)(selectedFps * duration)+1;
        }

        private double GetVideoDuration(string filePath)
        {
            string args = $"-v error -select_streams v:0 -show_entries format=duration -of default=noprint_wrappers=1 \"{filePath}\"";

            string ffprobePath = GetFFmpegPath("ffprobe.exe");
            ProcessStartInfo psi = new ProcessStartInfo(ffprobePath, args)
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process proc = Process.Start(psi))
            {
                string output = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();

                if (double.TryParse(output.Replace("duration=", "").Trim(), out double duration))
                    return duration;
            }

            return 0;
        }

        private List<string> GetScaledResolutions(int originalWidth, int originalHeight)
        {
            List<int> targetHeights = new List<int> { 1080, 720, 480, 360, 180, 90 };
            List<string> resolutions = new List<string>();

            double aspectRatio = (double)originalWidth / originalHeight;

            foreach (var height in targetHeights)
            {
                int width = (int)Math.Round(height * aspectRatio);

                // Ensure even dimensions for better encoding compatibility
                if (width % 2 != 0) width--;
                int evenHeight = height % 2 == 0 ? height : height - 1;

                resolutions.Add($"{width}x{evenHeight}");
            }

            // Always include original resolution at the top
            int origW = originalWidth % 2 == 0 ? originalWidth : originalWidth - 1;
            int origH = originalHeight % 2 == 0 ? originalHeight : originalHeight - 1;
            resolutions.Insert(0, $"{origW}x{origH}");

            return resolutions.Distinct().ToList();
        }
    }
}
