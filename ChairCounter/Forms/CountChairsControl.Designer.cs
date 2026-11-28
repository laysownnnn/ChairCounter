namespace ChairCounter.Forms
{
    partial class CountChairsControl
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges23 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges24 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges21 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges22 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            label1 = new Label();
            lblSubtitle = new Label();
            btnDetectChairs = new Guna.UI2.WinForms.Guna2Button();
            btnChooseImage = new Guna.UI2.WinForms.Guna2Button();
            lblUpload = new Label();
            lblCountDescription = new Label();
            lblChairCount = new Label();
            lblResultTitle = new Label();
            btnBack = new Guna.UI2.WinForms.Guna2Button();
            pnlResults = new Guna.UI2.WinForms.Guna2Panel();
            pictureBox5 = new PictureBox();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            picUploadedImage = new Guna.UI2.WinForms.Guna2PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pnlResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picUploadedImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(41, 32, 120);
            label1.Location = new Point(53, 61);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(314, 47);
            label1.TabIndex = 0;
            label1.Text = "Count Your Chairs";
            label1.Click += label1_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 12F);
            lblSubtitle.ForeColor = Color.FromArgb(119, 115, 181);
            lblSubtitle.Location = new Point(57, 109);
            lblSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(458, 21);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Upload an image and let the application count the chairs for you!";
            // 
            // btnDetectChairs
            // 
            btnDetectChairs.BackColor = Color.Transparent;
            btnDetectChairs.BorderRadius = 15;
            btnDetectChairs.Cursor = Cursors.Hand;
            btnDetectChairs.CustomizableEdges = customizableEdges13;
            btnDetectChairs.DisabledState.BorderColor = Color.DarkGray;
            btnDetectChairs.DisabledState.CustomBorderColor = Color.DarkGray;
            btnDetectChairs.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnDetectChairs.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnDetectChairs.FillColor = Color.FromArgb(41, 32, 120);
            btnDetectChairs.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDetectChairs.ForeColor = Color.White;
            btnDetectChairs.Location = new Point(343, 396);
            btnDetectChairs.Name = "btnDetectChairs";
            btnDetectChairs.ShadowDecoration.CustomizableEdges = customizableEdges14;
            btnDetectChairs.Size = new Size(200, 50);
            btnDetectChairs.TabIndex = 4;
            btnDetectChairs.Text = "Detect Chairs";
            btnDetectChairs.Click += btnDetectChairs_Click;
            // 
            // btnChooseImage
            // 
            btnChooseImage.BackColor = Color.Transparent;
            btnChooseImage.BorderRadius = 15;
            btnChooseImage.Cursor = Cursors.Hand;
            btnChooseImage.CustomizableEdges = customizableEdges15;
            btnChooseImage.DisabledState.BorderColor = Color.DarkGray;
            btnChooseImage.DisabledState.CustomBorderColor = Color.DarkGray;
            btnChooseImage.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnChooseImage.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnChooseImage.FillColor = Color.FromArgb(104, 72, 245);
            btnChooseImage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnChooseImage.ForeColor = Color.White;
            btnChooseImage.Location = new Point(105, 396);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.ShadowDecoration.CustomizableEdges = customizableEdges16;
            btnChooseImage.Size = new Size(200, 50);
            btnChooseImage.TabIndex = 3;
            btnChooseImage.Text = " Choose Image";
            btnChooseImage.Click += btnChooseImage_Click_1;
            // 
            // lblUpload
            // 
            lblUpload.AutoSize = true;
            lblUpload.BackColor = Color.Transparent;
            lblUpload.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUpload.ForeColor = Color.FromArgb(41, 32, 120);
            lblUpload.Location = new Point(15, 12);
            lblUpload.Margin = new Padding(4, 0, 4, 0);
            lblUpload.Name = "lblUpload";
            lblUpload.Size = new Size(234, 32);
            lblUpload.TabIndex = 0;
            lblUpload.Text = "Upload Your Image";
            // 
            // lblCountDescription
            // 
            lblCountDescription.BackColor = Color.Transparent;
            lblCountDescription.Font = new Font("Segoe UI Semibold", 16F);
            lblCountDescription.ForeColor = Color.FromArgb(124, 103, 247);
            lblCountDescription.Location = new Point(3, 237);
            lblCountDescription.Name = "lblCountDescription";
            lblCountDescription.Size = new Size(374, 39);
            lblCountDescription.TabIndex = 5;
            lblCountDescription.Text = "Total Chairs Detected";
            lblCountDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblChairCount
            // 
            lblChairCount.BackColor = Color.Transparent;
            lblChairCount.Font = new Font("Segoe UI Semibold", 99.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChairCount.ForeColor = Color.FromArgb(62, 43, 176);
            lblChairCount.Location = new Point(3, 67);
            lblChairCount.Name = "lblChairCount";
            lblChairCount.Size = new Size(374, 172);
            lblChairCount.TabIndex = 4;
            lblChairCount.Text = "0";
            lblChairCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblResultTitle
            // 
            lblResultTitle.BackColor = Color.Transparent;
            lblResultTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblResultTitle.ForeColor = Color.FromArgb(41, 32, 120);
            lblResultTitle.Location = new Point(3, 8);
            lblResultTitle.Name = "lblResultTitle";
            lblResultTitle.Size = new Size(374, 54);
            lblResultTitle.TabIndex = 3;
            lblResultTitle.Text = "Detection Result";
            lblResultTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Transparent;
            btnBack.BorderRadius = 15;
            btnBack.CustomizableEdges = customizableEdges17;
            btnBack.DefaultAutoSize = true;
            btnBack.DisabledState.BorderColor = Color.DarkGray;
            btnBack.DisabledState.CustomBorderColor = Color.DarkGray;
            btnBack.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnBack.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnBack.FillColor = Color.FromArgb(227, 233, 252);
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.FromArgb(41, 32, 120);
            btnBack.Location = new Point(61, 12);
            btnBack.Name = "btnBack";
            btnBack.ShadowDecoration.CustomizableEdges = customizableEdges18;
            btnBack.Size = new Size(86, 33);
            btnBack.TabIndex = 5;
            btnBack.Text = "← Back";
            btnBack.Click += btnBack_Click;
            // 
            // pnlResults
            // 
            pnlResults.BackColor = Color.Transparent;
            pnlResults.BorderColor = Color.FromArgb(199, 192, 253);
            pnlResults.BorderRadius = 15;
            pnlResults.BorderThickness = 2;
            pnlResults.Controls.Add(pictureBox5);
            pnlResults.Controls.Add(lblCountDescription);
            pnlResults.Controls.Add(lblResultTitle);
            pnlResults.Controls.Add(lblChairCount);
            pnlResults.CustomizableEdges = customizableEdges19;
            pnlResults.FillColor = Color.White;
            pnlResults.Location = new Point(739, 162);
            pnlResults.Name = "pnlResults";
            pnlResults.ShadowDecoration.CustomizableEdges = customizableEdges20;
            pnlResults.Size = new Size(380, 414);
            pnlResults.TabIndex = 6;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.dd4;
            pictureBox5.Location = new Point(3, 324);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(375, 87);
            pictureBox5.TabIndex = 6;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox5_Click;
            // 
            // guna2Panel1
            // 
            guna2Panel1.BackColor = Color.Transparent;
            guna2Panel1.BorderColor = Color.FromArgb(199, 192, 253);
            guna2Panel1.BorderRadius = 16;
            guna2Panel1.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            guna2Panel1.BorderThickness = 2;
            guna2Panel1.Controls.Add(picUploadedImage);
            guna2Panel1.Controls.Add(lblUpload);
            guna2Panel1.Controls.Add(btnDetectChairs);
            guna2Panel1.Controls.Add(btnChooseImage);
            guna2Panel1.CustomizableEdges = customizableEdges23;
            guna2Panel1.FillColor = Color.White;
            guna2Panel1.Location = new Point(56, 142);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges24;
            guna2Panel1.Size = new Size(650, 465);
            guna2Panel1.TabIndex = 7;
            // 
            // picUploadedImage
            // 
            picUploadedImage.BorderRadius = 24;
            picUploadedImage.CustomizableEdges = customizableEdges21;
            picUploadedImage.FillColor = Color.FromArgb(245, 243, 255);
            picUploadedImage.ImageRotate = 0F;
            picUploadedImage.Location = new Point(15, 48);
            picUploadedImage.Name = "picUploadedImage";
            picUploadedImage.ShadowDecoration.CustomizableEdges = customizableEdges22;
            picUploadedImage.Size = new Size(620, 334);
            picUploadedImage.SizeMode = PictureBoxSizeMode.Zoom;
            picUploadedImage.TabIndex = 6;
            picUploadedImage.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.new1;
            pictureBox1.Location = new Point(964, 48);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(162, 92);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.rr7;
            pictureBox2.Location = new Point(0, 613);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(271, 101);
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.rr8;
            pictureBox3.Location = new Point(446, 673);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(441, 56);
            pictureBox3.TabIndex = 10;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.rr9;
            pictureBox4.InitialImage = Properties.Resources.rr9;
            pictureBox4.Location = new Point(1108, 0);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(76, 186);
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            // 
            // CountChairsControl
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(pnlResults);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox3);
            Controls.Add(guna2Panel1);
            Controls.Add(lblSubtitle);
            Controls.Add(pictureBox4);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.WhiteSmoke;
            Margin = new Padding(4);
            Name = "CountChairsControl";
            Size = new Size(1203, 750);
            Load += CountChairsControl_Load;
            pnlResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            guna2Panel1.ResumeLayout(false);
            guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picUploadedImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblSubtitle;
        private Panel vv;
        private Label lblUpload;
        private Label lblResultTitle;
        private Label lblChairCount;
        private Label lblCountDescription;
        private Guna.UI2.WinForms.Guna2Button btnChooseImage;
        private Guna.UI2.WinForms.Guna2Button btnDetectChairs;
        private Guna.UI2.WinForms.Guna2Button btnBack;
        private Guna.UI2.WinForms.Guna2Panel pnlResults;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2PictureBox picUploadedImage;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
    }
}
