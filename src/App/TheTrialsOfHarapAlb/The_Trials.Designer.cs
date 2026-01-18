namespace TheTrialsOfHarapAlb
{
    partial class TheTrialsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TheTrialsForm));
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnWatchTrailer = new System.Windows.Forms.Button();
            this.btnMultiplayer = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnPlay
            // 
            this.btnPlay.BackColor = System.Drawing.Color.Gold;
            this.btnPlay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlay.FlatAppearance.BorderSize = 0;
            this.btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPlay.Font = new System.Drawing.Font("Snap ITC", 42F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlay.ForeColor = System.Drawing.Color.MediumAquamarine;
            this.btnPlay.Location = new System.Drawing.Point(598, 442);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(360, 120);
            this.btnPlay.TabIndex = 0;
            this.btnPlay.Text = "Play";
            this.btnPlay.UseVisualStyleBackColor = false;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnWatchTrailer
            // 
            this.btnWatchTrailer.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnWatchTrailer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWatchTrailer.FlatAppearance.BorderSize = 0;
            this.btnWatchTrailer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnWatchTrailer.Font = new System.Drawing.Font("Kristen ITC", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWatchTrailer.ForeColor = System.Drawing.Color.Red;
            this.btnWatchTrailer.Location = new System.Drawing.Point(628, 582);
            this.btnWatchTrailer.Name = "btnWatchTrailer";
            this.btnWatchTrailer.Size = new System.Drawing.Size(300, 100);
            this.btnWatchTrailer.TabIndex = 1;
            this.btnWatchTrailer.Text = "Watch Trailer";
            this.btnWatchTrailer.UseVisualStyleBackColor = false;
            this.btnWatchTrailer.Click += new System.EventHandler(this.btnWatchTrailer_Click);
            // 
            // btnMultiplayer
            // 
            this.btnMultiplayer.BackColor = System.Drawing.Color.MediumVioletRed;
            this.btnMultiplayer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMultiplayer.FlatAppearance.BorderSize = 0;
            this.btnMultiplayer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMultiplayer.Font = new System.Drawing.Font("Snap ITC", 42F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMultiplayer.ForeColor = System.Drawing.Color.MediumAquamarine;
            this.btnMultiplayer.Location = new System.Drawing.Point(512, 700);
            this.btnMultiplayer.Name = "btnMultiplayer";
            this.btnMultiplayer.Size = new System.Drawing.Size(539, 120);
            this.btnMultiplayer.TabIndex = 2;
            this.btnMultiplayer.Text = "Multiplayer";
            this.btnMultiplayer.UseVisualStyleBackColor = false;
            this.btnMultiplayer.Click += new System.EventHandler(this.btnMultiplayer_Click);
            // 
            // TheTrialsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = global::TheTrialsOfHarapAlb.Properties.Resources.Background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1540, 845);
            this.Controls.Add(this.btnMultiplayer);
            this.Controls.Add(this.btnWatchTrailer);
            this.Controls.Add(this.btnPlay);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "TheTrialsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "The Trials of Harap-Alb";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.TheTrialsForm_Load);
            this.SizeChanged += new System.EventHandler(this.TheTrialsForm_Load);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnWatchTrailer;
        private System.Windows.Forms.Button btnMultiplayer;
    }
}
