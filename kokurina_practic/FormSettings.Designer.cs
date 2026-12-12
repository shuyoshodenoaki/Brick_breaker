namespace kokurina_practic
{
    partial class FormSettings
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSettings));
            this.trackBarSpeed = new System.Windows.Forms.TrackBar();
            this.trackBarWidth = new System.Windows.Forms.TrackBar();
            this.btnPlay = new System.Windows.Forms.Button();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.lblWidth = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // trackBarSpeed
            // 
            this.trackBarSpeed.BackColor = System.Drawing.Color.MediumOrchid;
            this.trackBarSpeed.Location = new System.Drawing.Point(12, 127);
            this.trackBarSpeed.Maximum = 15;
            this.trackBarSpeed.Minimum = 3;
            this.trackBarSpeed.Name = "trackBarSpeed";
            this.trackBarSpeed.Size = new System.Drawing.Size(398, 45);
            this.trackBarSpeed.TabIndex = 2;
            this.trackBarSpeed.Value = 3;
            // 
            // trackBarWidth
            // 
            this.trackBarWidth.BackColor = System.Drawing.Color.MediumOrchid;
            this.trackBarWidth.Location = new System.Drawing.Point(12, 256);
            this.trackBarWidth.Maximum = 200;
            this.trackBarWidth.Minimum = 50;
            this.trackBarWidth.Name = "trackBarWidth";
            this.trackBarWidth.Size = new System.Drawing.Size(398, 45);
            this.trackBarWidth.TabIndex = 3;
            this.trackBarWidth.Value = 50;
            // 
            // btnPlay
            // 
            this.btnPlay.BackColor = System.Drawing.Color.MediumOrchid;
            this.btnPlay.Font = new System.Drawing.Font("Impact", 25F);
            this.btnPlay.ForeColor = System.Drawing.Color.Indigo;
            this.btnPlay.Location = new System.Drawing.Point(12, 373);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(129, 51);
            this.btnPlay.TabIndex = 4;
            this.btnPlay.Text = "Играть";
            this.btnPlay.UseVisualStyleBackColor = false;
            // 
            // lblSpeed
            // 
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.BackColor = System.Drawing.Color.MediumOrchid;
            this.lblSpeed.Font = new System.Drawing.Font("Impact", 25F);
            this.lblSpeed.ForeColor = System.Drawing.Color.Indigo;
            this.lblSpeed.Location = new System.Drawing.Point(416, 130);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(189, 42);
            this.lblSpeed.TabIndex = 5;
            this.lblSpeed.Text = "Платформа";
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.BackColor = System.Drawing.Color.MediumOrchid;
            this.lblWidth.Font = new System.Drawing.Font("Impact", 25F);
            this.lblWidth.ForeColor = System.Drawing.Color.Indigo;
            this.lblWidth.Location = new System.Drawing.Point(416, 256);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(156, 42);
            this.lblWidth.TabIndex = 6;
            this.lblWidth.Text = "Скорость";
            this.lblWidth.Click += new System.EventHandler(this.lblWidth_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Indigo;
            this.btnBack.Font = new System.Drawing.Font("Impact", 25F);
            this.btnBack.ForeColor = System.Drawing.Color.MediumOrchid;
            this.btnBack.Location = new System.Drawing.Point(12, 455);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(273, 51);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Назад в меню";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.MediumOrchid;
            this.label1.Font = new System.Drawing.Font("Impact", 25F);
            this.label1.ForeColor = System.Drawing.Color.Indigo;
            this.label1.Location = new System.Drawing.Point(12, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 42);
            this.label1.TabIndex = 8;
            this.label1.Text = "Настройки";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-30, -15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(675, 635);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // FormSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(614, 605);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblWidth);
            this.Controls.Add(this.lblSpeed);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.trackBarWidth);
            this.Controls.Add(this.trackBarSpeed);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Настройки";
            this.Load += new System.EventHandler(this.FormSettings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TrackBar trackBarSpeed;
        private System.Windows.Forms.TrackBar trackBarWidth;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label label1;
    }
}