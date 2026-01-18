
namespace BearTrial
{
    partial class BearTrialForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BearTrialForm));
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            this.Imagine = new System.Windows.Forms.PictureBox();
            this.Start1 = new System.Windows.Forms.Button();
            this.rasp2 = new System.Windows.Forms.Button();
            this.rasp3 = new System.Windows.Forms.Button();
            this.rasp1 = new System.Windows.Forms.Button();
            this.btn103 = new System.Windows.Forms.Button();
            this.btn102 = new System.Windows.Forms.Button();
            this.btn101 = new System.Windows.Forms.Button();
            this.btn_text = new System.Windows.Forms.Button();
            this.btnintrebare1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Imagine)).BeginInit();
            this.SuspendLayout();
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // axWindowsMediaPlayer1
            // 
            this.axWindowsMediaPlayer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.axWindowsMediaPlayer1.Enabled = true;
            this.axWindowsMediaPlayer1.Location = new System.Drawing.Point(31, 56);
            this.axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            this.axWindowsMediaPlayer1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWindowsMediaPlayer1.OcxState")));
            this.axWindowsMediaPlayer1.Size = new System.Drawing.Size(1181, 727);
            this.axWindowsMediaPlayer1.TabIndex = 12;
            // 
            // Imagine
            // 
            this.Imagine.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Imagine.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Imagine.BackgroundImage")));
            this.Imagine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Imagine.Location = new System.Drawing.Point(31, 103);
            this.Imagine.Name = "Imagine";
            this.Imagine.Size = new System.Drawing.Size(1181, 650);
            this.Imagine.TabIndex = 4;
            this.Imagine.TabStop = false;
            this.Imagine.Visible = false;
            // 
            // Start1
            // 
            this.Start1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.Start1.BackColor = System.Drawing.Color.Maroon;
            this.Start1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Start1.BackgroundImage")));
            this.Start1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Start1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Start1.FlatAppearance.BorderSize = 0;
            this.Start1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Start1.Location = new System.Drawing.Point(1231, 519);
            this.Start1.Name = "Start1";
            this.Start1.Size = new System.Drawing.Size(297, 71);
            this.Start1.TabIndex = 10;
            this.Start1.UseVisualStyleBackColor = false;
            this.Start1.Click += new System.EventHandler(this.Start1_Click);
            // 
            // rasp2
            // 
            this.rasp2.BackgroundImage = global::BearTrial.Properties.Resources.Salata_verde;
            this.rasp2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.rasp2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rasp2.FlatAppearance.BorderSize = 0;
            this.rasp2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rasp2.Font = new System.Drawing.Font("Kristen ITC", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rasp2.ForeColor = System.Drawing.Color.Plum;
            this.rasp2.Location = new System.Drawing.Point(157, 341);
            this.rasp2.Margin = new System.Windows.Forms.Padding(0);
            this.rasp2.Name = "rasp2";
            this.rasp2.Size = new System.Drawing.Size(146, 102);
            this.rasp2.TabIndex = 6;
            this.rasp2.UseVisualStyleBackColor = true;
            this.rasp2.Visible = false;
            this.rasp2.Click += new System.EventHandler(this.rasp2_Click);
            // 
            // rasp3
            // 
            this.rasp3.BackgroundImage = global::BearTrial.Properties.Resources.Salata_verde;
            this.rasp3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.rasp3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rasp3.FlatAppearance.BorderSize = 0;
            this.rasp3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rasp3.Font = new System.Drawing.Font("Kristen ITC", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rasp3.ForeColor = System.Drawing.Color.Plum;
            this.rasp3.Location = new System.Drawing.Point(426, 359);
            this.rasp3.Margin = new System.Windows.Forms.Padding(0);
            this.rasp3.Name = "rasp3";
            this.rasp3.Size = new System.Drawing.Size(146, 102);
            this.rasp3.TabIndex = 7;
            this.rasp3.UseVisualStyleBackColor = true;
            this.rasp3.Visible = false;
            this.rasp3.Click += new System.EventHandler(this.rasp3_Click);
            // 
            // rasp1
            // 
            this.rasp1.BackgroundImage = global::BearTrial.Properties.Resources.Salata_verde;
            this.rasp1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.rasp1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rasp1.FlatAppearance.BorderSize = 0;
            this.rasp1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rasp1.Font = new System.Drawing.Font("Kristen ITC", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rasp1.ForeColor = System.Drawing.Color.Plum;
            this.rasp1.Location = new System.Drawing.Point(266, 466);
            this.rasp1.Margin = new System.Windows.Forms.Padding(0);
            this.rasp1.Name = "rasp1";
            this.rasp1.Size = new System.Drawing.Size(146, 102);
            this.rasp1.TabIndex = 8;
            this.rasp1.UseVisualStyleBackColor = true;
            this.rasp1.Visible = false;
            this.rasp1.Click += new System.EventHandler(this.rasp1_Click);
            // 
            // btn103
            // 
            this.btn103.BackColor = System.Drawing.Color.Orange;
            this.btn103.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn103.FlatAppearance.BorderSize = 0;
            this.btn103.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn103.Font = new System.Drawing.Font("Tempus Sans ITC", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn103.ForeColor = System.Drawing.Color.Maroon;
            this.btn103.Location = new System.Drawing.Point(790, 440);
            this.btn103.Name = "btn103";
            this.btn103.Size = new System.Drawing.Size(220, 150);
            this.btn103.TabIndex = 33;
            this.btn103.Text = "Back to menu";
            this.btn103.UseVisualStyleBackColor = false;
            this.btn103.Visible = false;
            this.btn103.Click += new System.EventHandler(this.btn103_Click);
            // 
            // btn102
            // 
            this.btn102.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btn102.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn102.FlatAppearance.BorderSize = 0;
            this.btn102.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn102.Font = new System.Drawing.Font("Tempus Sans ITC", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn102.ForeColor = System.Drawing.Color.Purple;
            this.btn102.Location = new System.Drawing.Point(545, 440);
            this.btn102.Name = "btn102";
            this.btn102.Size = new System.Drawing.Size(220, 150);
            this.btn102.TabIndex = 32;
            this.btn102.Text = "Try again";
            this.btn102.UseVisualStyleBackColor = false;
            this.btn102.Visible = false;
            this.btn102.Click += new System.EventHandler(this.btn102_Click);
            // 
            // btn101
            // 
            this.btn101.BackColor = System.Drawing.Color.Gold;
            this.btn101.FlatAppearance.BorderSize = 0;
            this.btn101.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btn101.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.btn101.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn101.Font = new System.Drawing.Font("Courier New", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn101.ForeColor = System.Drawing.Color.Green;
            this.btn101.Location = new System.Drawing.Point(515, 266);
            this.btn101.Name = "btn101";
            this.btn101.Size = new System.Drawing.Size(526, 352);
            this.btn101.TabIndex = 31;
            this.btn101.Text = "Congratulations!\r\nYou passed this trial!";
            this.btn101.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn101.UseVisualStyleBackColor = false;
            this.btn101.Visible = false;
            // 
            // btn_text
            // 
            this.btn_text.BackColor = System.Drawing.Color.Moccasin;
            this.btn_text.FlatAppearance.BorderSize = 0;
            this.btn_text.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Moccasin;
            this.btn_text.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Moccasin;
            this.btn_text.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_text.Font = new System.Drawing.Font("Constantia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_text.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.btn_text.Location = new System.Drawing.Point(1231, 172);
            this.btn_text.Name = "btn_text";
            this.btn_text.Size = new System.Drawing.Size(297, 307);
            this.btn_text.TabIndex = 34;
            this.btn_text.Text = "Welcome to the Bear's Garden!\r\nHelp Harap-Alb gather as many lettuces as possible by answering all the math questions correctly.";
            this.btn_text.UseVisualStyleBackColor = false;
            // 
            // btnintrebare1
            // 
            this.btnintrebare1.BackColor = System.Drawing.Color.SandyBrown;
            this.btnintrebare1.Enabled = false;
            this.btnintrebare1.FlatAppearance.BorderColor = System.Drawing.Color.DarkGreen;
            this.btnintrebare1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SandyBrown;
            this.btnintrebare1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SandyBrown;
            this.btnintrebare1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnintrebare1.Font = new System.Drawing.Font("Courier New", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnintrebare1.Location = new System.Drawing.Point(157, 135);
            this.btnintrebare1.Name = "btnintrebare1";
            this.btnintrebare1.Size = new System.Drawing.Size(430, 125);
            this.btnintrebare1.TabIndex = 35;
            this.btnintrebare1.UseVisualStyleBackColor = false;
            this.btnintrebare1.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1540, 845);
            this.Controls.Add(this.btn103);
            this.Controls.Add(this.btn102);
            this.Controls.Add(this.btn101);
            this.Controls.Add(this.btnintrebare1);
            this.Controls.Add(this.btn_text);
            this.Controls.Add(this.Start1);
            this.Controls.Add(this.rasp3);
            this.Controls.Add(this.rasp2);
            this.Controls.Add(this.rasp1);
            this.Controls.Add(this.Imagine);
            this.Controls.Add(this.axWindowsMediaPlayer1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Maroon;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "The Bear Trial";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.SizeChanged += new System.EventHandler(this.Form1_SizeChanged);
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Imagine)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private System.Windows.Forms.PictureBox Imagine;
        private System.Windows.Forms.Button Start1;
        private System.Windows.Forms.Button rasp2;
        private System.Windows.Forms.Button rasp3;
        private System.Windows.Forms.Button rasp1;
        private System.Windows.Forms.Button btn103;
        private System.Windows.Forms.Button btn102;
        private System.Windows.Forms.Button btn101;
        private System.Windows.Forms.Button btn_text;
        private System.Windows.Forms.Button btnintrebare1;
    }
}

