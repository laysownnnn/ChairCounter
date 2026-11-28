namespace ChairCounter.Forms
{
    partial class LoadingControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            guna2ProgressBar1 = new Guna.UI2.WinForms.Guna2ProgressBar();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            lblLoadingDescription = new Label();
            guna2Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // guna2Panel2
            // 
            guna2Panel2.Controls.Add(guna2ProgressBar1);
            guna2Panel2.Controls.Add(pictureBox3);
            guna2Panel2.Controls.Add(pictureBox2);
            guna2Panel2.Controls.Add(pictureBox1);
            guna2Panel2.Controls.Add(lblLoadingDescription);
            guna2Panel2.CustomizableEdges = customizableEdges3;
            guna2Panel2.Dock = DockStyle.Fill;
            guna2Panel2.FillColor = Color.FromArgb(245, 243, 255);
            guna2Panel2.Location = new Point(0, 0);
            guna2Panel2.Name = "guna2Panel2";
            guna2Panel2.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2Panel2.Size = new Size(400, 300);
            guna2Panel2.TabIndex = 0;
            guna2Panel2.Paint += guna2Panel2_Paint;
            // 
            // guna2ProgressBar1
            // 
            guna2ProgressBar1.BorderRadius = 4;
            guna2ProgressBar1.CustomizableEdges = customizableEdges1;
            guna2ProgressBar1.Location = new Point(22, 227);
            guna2ProgressBar1.Name = "guna2ProgressBar1";
            guna2ProgressBar1.ProgressColor = Color.FromArgb(48, 32, 128);
            guna2ProgressBar1.ProgressColor2 = Color.FromArgb(254, 195, 89);
            guna2ProgressBar1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2ProgressBar1.Size = new Size(354, 12);
            guna2ProgressBar1.Style = ProgressBarStyle.Marquee;
            guna2ProgressBar1.TabIndex = 2;
            guna2ProgressBar1.Text = "guna2ProgressBar1";
            guna2ProgressBar1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.tt;
            pictureBox3.Location = new Point(0, 240);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(100, 60);
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.yy;
            pictureBox2.Location = new Point(300, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(100, 140);
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ff;
            pictureBox1.Location = new Point(91, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(207, 169);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // lblLoadingDescription
            // 
            lblLoadingDescription.AutoSize = true;
            lblLoadingDescription.Font = new Font("Segoe UI Symbol", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoadingDescription.ForeColor = Color.FromArgb(48, 32, 128);
            lblLoadingDescription.Location = new Point(19, 195);
            lblLoadingDescription.Name = "lblLoadingDescription";
            lblLoadingDescription.Size = new Size(250, 30);
            lblLoadingDescription.TabIndex = 0;
            lblLoadingDescription.Text = "Preparing your image...";
            // 
            // LoadingControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(guna2Panel2);
            Name = "LoadingControl";
            Size = new Size(400, 300);
            Load += LoadingControl_Load;
            guna2Panel2.ResumeLayout(false);
            guna2Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Label lblLoadingDescription;
        private PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2ProgressBar guna2ProgressBar1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
    }
}
