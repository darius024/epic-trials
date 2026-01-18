
namespace WatcherTrial
{
    partial class WatcherTrialForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WatcherTrialForm));
            this.axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            this.START = new System.Windows.Forms.Button();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.btnintrebare1 = new System.Windows.Forms.Button();
            this.rasp3 = new System.Windows.Forms.Button();
            this.rasp2 = new System.Windows.Forms.Button();
            this.rasp1 = new System.Windows.Forms.Button();
            this.timertimp = new System.Windows.Forms.Timer(this.components);
            this.Inima3 = new System.Windows.Forms.PictureBox();
            this.Inima2 = new System.Windows.Forms.PictureBox();
            this.Inima1 = new System.Windows.Forms.PictureBox();
            this.Stelute = new System.Windows.Forms.PictureBox();
            this.pasaricaEscaped = new System.Windows.Forms.PictureBox();
            this.btn103 = new System.Windows.Forms.Button();
            this.btn102 = new System.Windows.Forms.Button();
            this.btn101 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Inima3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Inima2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Inima1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Stelute)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pasaricaEscaped)).BeginInit();
            this.SuspendLayout();
            // 
            // axWindowsMediaPlayer1
            // 
            this.axWindowsMediaPlayer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.axWindowsMediaPlayer1.Enabled = true;
            this.axWindowsMediaPlayer1.Location = new System.Drawing.Point(0, 0);
            this.axWindowsMediaPlayer1.Margin = new System.Windows.Forms.Padding(2);
            this.axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            this.axWindowsMediaPlayer1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWindowsMediaPlayer1.OcxState")));
            this.axWindowsMediaPlayer1.Size = new System.Drawing.Size(1540, 845);
            this.axWindowsMediaPlayer1.TabIndex = 0;
            // 
            // START
            // 
            this.START.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.START.BackColor = System.Drawing.Color.Yellow;
            this.START.Font = new System.Drawing.Font("Showcard Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.START.ForeColor = System.Drawing.Color.Red;
            this.START.Location = new System.Drawing.Point(1350, 637);
            this.START.Name = "START";
            this.START.Size = new System.Drawing.Size(150, 53);
            this.START.TabIndex = 1;
            this.START.Text = "START";
            this.START.UseVisualStyleBackColor = false;
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // btnintrebare1
            // 
            this.btnintrebare1.BackColor = System.Drawing.Color.Sienna;
            this.btnintrebare1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnintrebare1.Font = new System.Drawing.Font("Consolas", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnintrebare1.ForeColor = System.Drawing.Color.White;
            this.btnintrebare1.Location = new System.Drawing.Point(57, 25);
            this.btnintrebare1.Name = "btnintrebare1";
            this.btnintrebare1.Size = new System.Drawing.Size(427, 169);
            this.btnintrebare1.TabIndex = 2;
            this.btnintrebare1.TabStop = false;
            this.btnintrebare1.UseVisualStyleBackColor = false;
            this.btnintrebare1.Visible = false;
            // 
            // rasp3
            // 
            this.rasp3.BackColor = System.Drawing.Color.Yellow;
            this.rasp3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rasp3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.rasp3.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rasp3.ForeColor = System.Drawing.Color.Lime;
            this.rasp3.Location = new System.Drawing.Point(207, 227);
            this.rasp3.Name = "rasp3";
            this.rasp3.Size = new System.Drawing.Size(130, 75);
            this.rasp3.TabIndex = 3;
            this.rasp3.UseVisualStyleBackColor = false;
            this.rasp3.Visible = false;
            this.rasp3.Click += new System.EventHandler(this.rasp3_Click);
            // 
            // rasp2
            // 
            this.rasp2.BackColor = System.Drawing.Color.Yellow;
            this.rasp2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rasp2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.rasp2.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rasp2.ForeColor = System.Drawing.Color.Lime;
            this.rasp2.Location = new System.Drawing.Point(354, 227);
            this.rasp2.Name = "rasp2";
            this.rasp2.Size = new System.Drawing.Size(130, 75);
            this.rasp2.TabIndex = 4;
            this.rasp2.UseVisualStyleBackColor = false;
            this.rasp2.Visible = false;
            this.rasp2.Click += new System.EventHandler(this.rasp2_Click);
            // 
            // rasp1
            // 
            this.rasp1.BackColor = System.Drawing.Color.Yellow;
            this.rasp1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rasp1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.rasp1.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rasp1.ForeColor = System.Drawing.Color.Lime;
            this.rasp1.Location = new System.Drawing.Point(57, 227);
            this.rasp1.Name = "rasp1";
            this.rasp1.Size = new System.Drawing.Size(130, 75);
            this.rasp1.TabIndex = 5;
            this.rasp1.UseVisualStyleBackColor = false;
            this.rasp1.Visible = false;
            this.rasp1.Click += new System.EventHandler(this.rasp1_Click);
            // 
            // timertimp
            // 
            this.timertimp.Interval = 1000;
            // 
            // Inima3
            // 
            this.Inima3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Inima3.BackgroundImage = global::WatcherTrial.Properties.Resources.Inima;
            this.Inima3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Inima3.Location = new System.Drawing.Point(1453, 25);
            this.Inima3.Margin = new System.Windows.Forms.Padding(2);
            this.Inima3.Name = "Inima3";
            this.Inima3.Size = new System.Drawing.Size(58, 52);
            this.Inima3.TabIndex = 10;
            this.Inima3.TabStop = false;
            this.Inima3.Visible = false;
            // 
            // Inima2
            // 
            this.Inima2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Inima2.BackgroundImage = global::WatcherTrial.Properties.Resources.Inima;
            this.Inima2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Inima2.Location = new System.Drawing.Point(1391, 25);
            this.Inima2.Margin = new System.Windows.Forms.Padding(2);
            this.Inima2.Name = "Inima2";
            this.Inima2.Size = new System.Drawing.Size(58, 52);
            this.Inima2.TabIndex = 9;
            this.Inima2.TabStop = false;
            this.Inima2.Visible = false;
            // 
            // Inima1
            // 
            this.Inima1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Inima1.BackColor = System.Drawing.SystemColors.Control;
            this.Inima1.BackgroundImage = global::WatcherTrial.Properties.Resources.Inima;
            this.Inima1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Inima1.Location = new System.Drawing.Point(1329, 25);
            this.Inima1.Margin = new System.Windows.Forms.Padding(2);
            this.Inima1.Name = "Inima1";
            this.Inima1.Size = new System.Drawing.Size(58, 52);
            this.Inima1.TabIndex = 8;
            this.Inima1.TabStop = false;
            this.Inima1.Visible = false;
            // 
            // Stelute
            // 
            this.Stelute.BackColor = System.Drawing.Color.Transparent;
            this.Stelute.BackgroundImage = global::WatcherTrial.Properties.Resources.Stelute;
            this.Stelute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Stelute.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Stelute.Location = new System.Drawing.Point(636, 264);
            this.Stelute.Margin = new System.Windows.Forms.Padding(2);
            this.Stelute.Name = "Stelute";
            this.Stelute.Size = new System.Drawing.Size(103, 49);
            this.Stelute.TabIndex = 6;
            this.Stelute.TabStop = false;
            this.Stelute.Visible = false;
            // 
            // pasaricaEscaped
            // 
            this.pasaricaEscaped.BackgroundImage = global::WatcherTrial.Properties.Resources.Pasarica_evadata;
            this.pasaricaEscaped.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pasaricaEscaped.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pasaricaEscaped.Location = new System.Drawing.Point(0, 0);
            this.pasaricaEscaped.Margin = new System.Windows.Forms.Padding(2);
            this.pasaricaEscaped.Name = "pasaricaEscaped";
            this.pasaricaEscaped.Size = new System.Drawing.Size(1540, 845);
            this.pasaricaEscaped.TabIndex = 7;
            this.pasaricaEscaped.TabStop = false;
            this.pasaricaEscaped.Visible = false;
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
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1540, 845);
            this.Controls.Add(this.btn103);
            this.Controls.Add(this.btn102);
            this.Controls.Add(this.btn101);
            this.Controls.Add(this.Inima3);
            this.Controls.Add(this.Inima2);
            this.Controls.Add(this.Inima1);
            this.Controls.Add(this.Stelute);
            this.Controls.Add(this.rasp1);
            this.Controls.Add(this.rasp2);
            this.Controls.Add(this.rasp3);
            this.Controls.Add(this.btnintrebare1);
            this.Controls.Add(this.START);
            this.Controls.Add(this.axWindowsMediaPlayer1);
            this.Controls.Add(this.pasaricaEscaped);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "The Watcher Trial";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Inima3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Inima2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Inima1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Stelute)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pasaricaEscaped)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private System.Windows.Forms.Button START;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.Button btnintrebare1;
        private System.Windows.Forms.Button rasp3;
        private System.Windows.Forms.Button rasp2;
        private System.Windows.Forms.Button rasp1;
        private System.Windows.Forms.PictureBox Stelute;
        private System.Windows.Forms.PictureBox pasaricaEscaped;
        private System.Windows.Forms.Timer timertimp;
        private System.Windows.Forms.PictureBox Inima1;
        private System.Windows.Forms.PictureBox Inima2;
        private System.Windows.Forms.PictureBox Inima3;
        private System.Windows.Forms.Button btn103;
        private System.Windows.Forms.Button btn102;
        private System.Windows.Forms.Button btn101;
        private System.Windows.Forms.Timer timer1;
    }
}

