using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ChairCounter.Forms
{

    public partial class LoadingControl : UserControl
    {
        private System.Windows.Forms.Timer thinkingTimer;
        private int messageIndex = 0;

        private readonly string[] thinkingMessages =
        {
    "Analyzing the image...",
    "Detecting chair objects...",
    "Counting detected chairs...",
    "Almost done...",
    "Wait langg...",
    "Hulat!!...",
    "Wait lang ngani!!!...",
    "Indi kahulat?!...",
    "Ari na ohh...",




};
        public LoadingControl()
        {
            InitializeComponent();
            this.BackColor = Color.Transparent;

            thinkingTimer = new System.Windows.Forms.Timer();
            thinkingTimer.Interval = 3000;
            thinkingTimer.Tick += ThinkingTimer_Tick;
        }

        private void ThinkingTimer_Tick(object sender, EventArgs e)
        {
            messageIndex++;

            if (messageIndex >= thinkingMessages.Length)
                messageIndex = 0;

            lblLoadingDescription.Text = thinkingMessages[messageIndex];
        }
        public void StartThinking()
        {
            messageIndex = 0;

            lblLoadingDescription.Text = thinkingMessages[messageIndex];

            lblLoadingDescription.BringToFront();

            thinkingTimer.Start();
        }

        public void StopThinking()
        {
            thinkingTimer.Stop();
            lblLoadingDescription.Text = "Detection complete!";
        }

        public void ShowResult(int chairCount)
        {
            thinkingTimer.Stop();

            lblLoadingDescription.Text =
                $"{chairCount} Chairs Detected!";

            lblLoadingDescription.Visible = true;
            lblLoadingDescription.BringToFront();
        }
        private void LoadingControl_Load(object sender, EventArgs e)
        {
            // LoadingControl initialization
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
