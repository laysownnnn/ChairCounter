using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Compunet.YoloSharp;
using Compunet.YoloSharp.Data;
using System.Text.Json;
using System.Diagnostics;

namespace ChairCounter.Forms
{
    public partial class CountChairsControl : UserControl
    {
        private string selectedImagePath = "";
        private LoadingControl loadingControl;

        public CountChairsControl()
        {
            InitializeComponent();

            loadingControl = new LoadingControl();

            loadingControl.Size = new Size(400, 300);
            loadingControl.Visible = false;

            this.Controls.Add(loadingControl);

            CenterLoadingCard();
            loadingControl.BringToFront();

            this.Resize += (s, e) => CenterLoadingCard();

        }

        private void CenterLoadingCard()
        {
            loadingControl.Location = new Point(
                (this.ClientSize.Width - loadingControl.Width) / 2,
                (this.ClientSize.Height - loadingControl.Height) / 2
            );
        }

        private void ShowLoading()
        {
            loadingControl.Visible = true;
            loadingControl.BringToFront();

            loadingControl.StartThinking();

            btnDetectChairs.Enabled = false;
        }

        private async void HideLoading()
        {
            loadingControl.StopThinking();

            await Task.Delay(1500); // Show Done for 1.5 seconds

            loadingControl.Visible = false;
            btnDetectChairs.Enabled = true;
        }

        private void CountChairsControl_Load(object sender, EventArgs e)
        {

        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {

        }

        private void btnChooseImage_Click_1(object sender, EventArgs e)
        {

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select an Image";
                openFileDialog.Filter =
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = openFileDialog.FileName;

                    using (Image selectedImage = Image.FromFile(openFileDialog.FileName))
                    {
                        picUploadedImage.Image = new Bitmap(selectedImage);
                    }

                    lblChairCount.Text = "0";
                }
            }
        }

        private async void btnDetectChairs_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedImagePath))
            {
                MessageBox.Show("Please choose an image first!");
                return;
            }

            try
            {
                ShowLoading();


                // Allow the loading screen to render
                await Task.Delay(100);

                // Local Python and RF-DETR paths
                string pythonExe =
                    @"C:\Users\sherizze ann layson\chair-env\Scripts\python.exe";

                string scriptPath =
                    @"C:\Users\sherizze ann layson\source\repos\ChairCounter\ChairCounter\Python\detect_chairs.py";

                // Start Python detection process
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = pythonExe,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                startInfo.ArgumentList.Add(scriptPath);
                startInfo.ArgumentList.Add(selectedImagePath);

                using Process process = new Process();
                process.StartInfo = startInfo;

                process.Start();

                // Read Python output
                Task<string> outputTask =
                    process.StandardOutput.ReadToEndAsync();

                Task<string> errorTask =
                    process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();

                string output = await outputTask;
                string error = await errorTask;

                if (process.ExitCode != 0)
                {
                    throw new Exception(
                        string.IsNullOrWhiteSpace(error) ? output : error
                    );
                }

                // Extract chair count
                string countLine = output
                    .Split(
                        new[] { '\r', '\n' },
                        StringSplitOptions.RemoveEmptyEntries
                    )
                    .FirstOrDefault(line => line.StartsWith("CHAIR_COUNT="));

                if (countLine == null)
                {
                    throw new Exception(
                        "Could not read chair count from Python."
                    );
                }

                int chairCount = int.Parse(
                    countLine.Substring("CHAIR_COUNT=".Length)
                );

                // Display result
                lblChairCount.Text = chairCount.ToString();
                lblCountDescription.Text = "Total Chairs Detected";

                // Stop the timer and display the result in the loading card
                loadingControl.ShowResult(chairCount);

                await Task.Delay(2000);
                loadingControl.Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Detection error: " + ex.Message,
                    "Error"
                );
            }
            finally


            {
                loadingControl.StopThinking();
                loadingControl.Visible = false;

                btnDetectChairs.Enabled = true;
                btnDetectChairs.Text = "Detect Chairs";
            }
        }



        private void btnBack_Click(object sender, EventArgs e)
        {

            DashboardControl dashboard = new DashboardControl();

            Form mainForm = this.FindForm();

            if (mainForm is MainForm form)
            {
                form.ShowDashboard();
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            
        }
    }
}

