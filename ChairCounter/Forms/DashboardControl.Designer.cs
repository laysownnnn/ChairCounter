namespace ChairCounter.Forms
{
    partial class DashboardControl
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            label1 = new Label();
            lblSubtitle = new Label();
            picMascot = new PictureBox();
            picChair = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            btnCountChairs = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)picMascot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picChair).BeginInit();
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
            label1.Font = new Font("Segoe UI", 38.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(41, 36, 119);
            label1.Location = new Point(318, 231);
            label1.Name = "label1";
            label1.Size = new Size(307, 68);
            label1.TabIndex = 0;
            label1.Text = "Hello, User!";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(119, 116, 181);
            lblSubtitle.Location = new Point(327, 306);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(294, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Let's count some chairs today!";
            // 
            // picMascot
            // 
            picMascot.BackColor = Color.Transparent;
            picMascot.BackgroundImage = Properties.Resources._118;
            picMascot.Location = new Point(200, 225);
            picMascot.Name = "picMascot";
            picMascot.Size = new Size(111, 106);
            picMascot.SizeMode = PictureBoxSizeMode.Zoom;
            picMascot.TabIndex = 2;
            picMascot.TabStop = false;
            // 
            // picChair
            // 
            picChair.BackColor = Color.Transparent;
            picChair.BackgroundImage = Properties.Resources._1110;
            picChair.Location = new Point(683, 198);
            picChair.Name = "picChair";
            picChair.Size = new Size(367, 350);
            picChair.SizeMode = PictureBoxSizeMode.Zoom;
            picChair.TabIndex = 3;
            picChair.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources._113;
            pictureBox1.Location = new Point(809, -12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(391, 146);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources._112;
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(312, 88);
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.BackgroundImage = Properties.Resources._116;
            pictureBox3.Location = new Point(3, 470);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(364, 236);
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.BackgroundImage = Properties.Resources._117;
            pictureBox4.Location = new Point(362, 565);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(838, 141);
            pictureBox4.TabIndex = 9;
            pictureBox4.TabStop = false;
            // 
            // btnCountChairs
            // 
            btnCountChairs.Animated = true;
            btnCountChairs.BorderRadius = 30;
            btnCountChairs.Cursor = Cursors.Hand;
            btnCountChairs.CustomizableEdges = customizableEdges1;
            btnCountChairs.DisabledState.BorderColor = Color.DarkGray;
            btnCountChairs.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCountChairs.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCountChairs.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCountChairs.FillColor = Color.FromArgb(104, 72, 245);
            btnCountChairs.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCountChairs.ForeColor = Color.WhiteSmoke;
            btnCountChairs.Location = new Point(321, 362);
            btnCountChairs.Name = "btnCountChairs";
            btnCountChairs.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnCountChairs.Size = new Size(293, 70);
            btnCountChairs.TabIndex = 10;
            btnCountChairs.Text = "Count Chairs →";
            btnCountChairs.Click += btnCountChairs_Click;
            // 
            // DashboardControl
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoSize = true;
            BackColor = Color.FromArgb(245, 243, 255);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox4);
            Controls.Add(btnCountChairs);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(picChair);
            Controls.Add(picMascot);
            Controls.Add(lblSubtitle);
            Controls.Add(label1);
            Name = "DashboardControl";
            Size = new Size(1203, 750);
            Load += DashboardControl_Load;
            ((System.ComponentModel.ISupportInitialize)picMascot).EndInit();
            ((System.ComponentModel.ISupportInitialize)picChair).EndInit();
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
        private PictureBox picMascot;
        private PictureBox picChair;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Guna.UI2.WinForms.Guna2Button btnCountChairs;
    }
}
