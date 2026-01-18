
namespace IslandTrial
{
    partial class IslandTrialForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IslandTrialForm));
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.btn103 = new System.Windows.Forms.Button();
            this.btn102 = new System.Windows.Forms.Button();
            this.btn101 = new System.Windows.Forms.Button();
            this.btn_text = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn1
            // 
            this.btn1.BackColor = System.Drawing.Color.Wheat;
            this.btn1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn1.FlatAppearance.BorderSize = 2;
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Font = new System.Drawing.Font("Bookman Old Style", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn1.Location = new System.Drawing.Point(320, 12);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(600, 115);
            this.btn1.TabIndex = 2;
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.ButtonClicked);
            // 
            // btn2
            // 
            this.btn2.BackColor = System.Drawing.Color.Wheat;
            this.btn2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn2.FlatAppearance.BorderSize = 2;
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Font = new System.Drawing.Font("Bookman Old Style", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn2.Location = new System.Drawing.Point(320, 137);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(600, 115);
            this.btn2.TabIndex = 3;
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.ButtonClicked);
            // 
            // btn3
            // 
            this.btn3.BackColor = System.Drawing.Color.Wheat;
            this.btn3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn3.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn3.FlatAppearance.BorderSize = 2;
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3.Font = new System.Drawing.Font("Bookman Old Style", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn3.Location = new System.Drawing.Point(628, 12);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(600, 115);
            this.btn3.TabIndex = 4;
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.Click += new System.EventHandler(this.ButtonClicked);
            // 
            // btn4
            // 
            this.btn4.BackColor = System.Drawing.Color.Wheat;
            this.btn4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn4.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn4.FlatAppearance.BorderSize = 2;
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4.Font = new System.Drawing.Font("Bookman Old Style", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn4.Location = new System.Drawing.Point(628, 137);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(600, 115);
            this.btn4.TabIndex = 5;
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.Click += new System.EventHandler(this.ButtonClicked);
            // 
            // axWindowsMediaPlayer1
            // 
            this.axWindowsMediaPlayer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.axWindowsMediaPlayer1.Enabled = true;
            this.axWindowsMediaPlayer1.Location = new System.Drawing.Point(0, 0);
            this.axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            this.axWindowsMediaPlayer1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWindowsMediaPlayer1.OcxState")));
            this.axWindowsMediaPlayer1.Size = new System.Drawing.Size(1540, 845);
            this.axWindowsMediaPlayer1.TabIndex = 6;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Enabled = true;
            this.timer2.Interval = 1000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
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
            this.btn103.TabIndex = 36;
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
            this.btn102.TabIndex = 35;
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
            this.btn101.TabIndex = 34;
            this.btn101.Text = "Congratulations!\r\nYou passed this trial!";
            this.btn101.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn101.UseVisualStyleBackColor = false;
            this.btn101.Visible = false;
            // 
            // btn_text
            // 
            this.btn_text.BackColor = System.Drawing.Color.LawnGreen;
            this.btn_text.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_text.FlatAppearance.BorderSize = 0;
            this.btn_text.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LawnGreen;
            this.btn_text.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LawnGreen;
            this.btn_text.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_text.Font = new System.Drawing.Font("Constantia", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_text.ForeColor = System.Drawing.Color.DarkOrange;
            this.btn_text.Location = new System.Drawing.Point(38, 634);
            this.btn_text.Name = "btn_text";
            this.btn_text.Size = new System.Drawing.Size(430, 190);
            this.btn_text.TabIndex = 37;
            this.btn_text.Text = resources.GetString("btn_text.Text");
            this.btn_text.UseVisualStyleBackColor = false;
            this.btn_text.Click += new System.EventHandler(this.btn_text_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1540, 845);
            this.Controls.Add(this.btn_text);
            this.Controls.Add(this.btn103);
            this.Controls.Add(this.btn102);
            this.Controls.Add(this.btn101);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.axWindowsMediaPlayer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "The Island Trial";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Button btn103;
        private System.Windows.Forms.Button btn102;
        private System.Windows.Forms.Button btn101;
        private System.Windows.Forms.Button btn_text;
    }
}

