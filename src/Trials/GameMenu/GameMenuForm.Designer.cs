namespace GameMenu
{
    partial class GameMenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameMenuForm));
            this.timerRandomColor = new System.Windows.Forms.Timer(this.components);
            this.btnRandomGame = new System.Windows.Forms.Button();
            this.btnGameOfChance = new System.Windows.Forms.Button();
            this.btnWatcherTrial = new System.Windows.Forms.Button();
            this.btnEscapeTrial = new System.Windows.Forms.Button();
            this.btnHelpersTrial = new System.Windows.Forms.Button();
            this.btnRunningTrial = new System.Windows.Forms.Button();
            this.btnDeerTrial = new System.Windows.Forms.Button();
            this.btnBearTrial = new System.Windows.Forms.Button();
            this.btnIslandTrial = new System.Windows.Forms.Button();
            this.btnBridgeTrial = new System.Windows.Forms.Button();
            this.btnHorseTrial = new System.Windows.Forms.Button();
            this.btnCastleTrial = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // timerRandomColor
            // 
            this.timerRandomColor.Enabled = true;
            this.timerRandomColor.Interval = 120;
            this.timerRandomColor.Tick += new System.EventHandler(this.timerRandomColor_Tick);
            // 
            // btnRandomGame
            // 
            this.btnRandomGame.BackColor = System.Drawing.Color.DimGray;
            this.btnRandomGame.BackgroundImage = global::GameMenu.Properties.Resources.Random;
            this.btnRandomGame.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRandomGame.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRandomGame.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnRandomGame.FlatAppearance.BorderSize = 2;
            this.btnRandomGame.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRandomGame.Font = new System.Drawing.Font("Jokerman", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRandomGame.ForeColor = System.Drawing.Color.White;
            this.btnRandomGame.Location = new System.Drawing.Point(1150, 562);
            this.btnRandomGame.Margin = new System.Windows.Forms.Padding(2);
            this.btnRandomGame.Name = "btnRandomGame";
            this.btnRandomGame.Size = new System.Drawing.Size(375, 272);
            this.btnRandomGame.TabIndex = 11;
            this.btnRandomGame.Text = "Random";
            this.btnRandomGame.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnRandomGame.UseVisualStyleBackColor = false;
            this.btnRandomGame.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnGameOfChance
            // 
            this.btnGameOfChance.BackgroundImage = global::GameMenu.Properties.Resources.BaldMan;
            this.btnGameOfChance.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGameOfChance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGameOfChance.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnGameOfChance.FlatAppearance.BorderSize = 2;
            this.btnGameOfChance.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGameOfChance.Font = new System.Drawing.Font("Jokerman", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGameOfChance.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.btnGameOfChance.Location = new System.Drawing.Point(771, 562);
            this.btnGameOfChance.Margin = new System.Windows.Forms.Padding(2);
            this.btnGameOfChance.Name = "btnGameOfChance";
            this.btnGameOfChance.Size = new System.Drawing.Size(375, 272);
            this.btnGameOfChance.TabIndex = 10;
            this.btnGameOfChance.Text = "Game of Chance";
            this.btnGameOfChance.UseVisualStyleBackColor = true;
            this.btnGameOfChance.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnWatcherTrial
            // 
            this.btnWatcherTrial.BackgroundImage = global::GameMenu.Properties.Resources.Watcher;
            this.btnWatcherTrial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnWatcherTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWatcherTrial.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnWatcherTrial.FlatAppearance.BorderSize = 2;
            this.btnWatcherTrial.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnWatcherTrial.Font = new System.Drawing.Font("Jokerman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWatcherTrial.ForeColor = System.Drawing.Color.Red;
            this.btnWatcherTrial.Location = new System.Drawing.Point(392, 562);
            this.btnWatcherTrial.Margin = new System.Windows.Forms.Padding(2);
            this.btnWatcherTrial.Name = "btnWatcherTrial";
            this.btnWatcherTrial.Size = new System.Drawing.Size(375, 272);
            this.btnWatcherTrial.TabIndex = 9;
            this.btnWatcherTrial.Text = "The Watcher Trial\r\n-Nature Knowledge Quiz-";
            this.btnWatcherTrial.UseVisualStyleBackColor = true;
            this.btnWatcherTrial.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnEscapeTrial
            // 
            this.btnEscapeTrial.BackgroundImage = global::GameMenu.Properties.Resources.BrassHouse;
            this.btnEscapeTrial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEscapeTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEscapeTrial.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnEscapeTrial.FlatAppearance.BorderSize = 2;
            this.btnEscapeTrial.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEscapeTrial.Font = new System.Drawing.Font("Jokerman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEscapeTrial.ForeColor = System.Drawing.Color.Red;
            this.btnEscapeTrial.Location = new System.Drawing.Point(13, 562);
            this.btnEscapeTrial.Margin = new System.Windows.Forms.Padding(2);
            this.btnEscapeTrial.Name = "btnEscapeTrial";
            this.btnEscapeTrial.Size = new System.Drawing.Size(375, 272);
            this.btnEscapeTrial.TabIndex = 8;
            this.btnEscapeTrial.Text = "The Escape Trial\r\n-The Maze Game-";
            this.btnEscapeTrial.UseVisualStyleBackColor = true;
            this.btnEscapeTrial.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnHelpersTrial
            // 
            this.btnHelpersTrial.BackgroundImage = global::GameMenu.Properties.Resources.Helpers;
            this.btnHelpersTrial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHelpersTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHelpersTrial.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnHelpersTrial.FlatAppearance.BorderSize = 2;
            this.btnHelpersTrial.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnHelpersTrial.Font = new System.Drawing.Font("Jokerman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHelpersTrial.ForeColor = System.Drawing.Color.Red;
            this.btnHelpersTrial.Location = new System.Drawing.Point(1150, 286);
            this.btnHelpersTrial.Margin = new System.Windows.Forms.Padding(2);
            this.btnHelpersTrial.Name = "btnHelpersTrial";
            this.btnHelpersTrial.Size = new System.Drawing.Size(375, 272);
            this.btnHelpersTrial.TabIndex = 7;
            this.btnHelpersTrial.Text = "The Helpers Trial\r\n-Who's Who-";
            this.btnHelpersTrial.UseVisualStyleBackColor = true;
            this.btnHelpersTrial.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnRunningTrial
            // 
            this.btnRunningTrial.BackgroundImage = global::GameMenu.Properties.Resources.Running;
            this.btnRunningTrial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRunningTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRunningTrial.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnRunningTrial.FlatAppearance.BorderSize = 2;
            this.btnRunningTrial.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRunningTrial.Font = new System.Drawing.Font("Jokerman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRunningTrial.ForeColor = System.Drawing.Color.Red;
            this.btnRunningTrial.Location = new System.Drawing.Point(771, 286);
            this.btnRunningTrial.Margin = new System.Windows.Forms.Padding(2);
            this.btnRunningTrial.Name = "btnRunningTrial";
            this.btnRunningTrial.Size = new System.Drawing.Size(375, 272);
            this.btnRunningTrial.TabIndex = 6;
            this.btnRunningTrial.Text = "The Running Trial\r\n-Word Challenge-";
            this.btnRunningTrial.UseVisualStyleBackColor = true;
            this.btnRunningTrial.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnDeerTrial
            // 
            this.btnDeerTrial.BackgroundImage = global::GameMenu.Properties.Resources.Deer;
            this.btnDeerTrial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDeerTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeerTrial.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnDeerTrial.FlatAppearance.BorderSize = 2;
            this.btnDeerTrial.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDeerTrial.Font = new System.Drawing.Font("Jokerman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeerTrial.ForeColor = System.Drawing.Color.Red;
            this.btnDeerTrial.Location = new System.Drawing.Point(392, 286);
            this.btnDeerTrial.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeerTrial.Name = "btnDeerTrial";
            this.btnDeerTrial.Size = new System.Drawing.Size(375, 272);
            this.btnDeerTrial.TabIndex = 5;
            this.btnDeerTrial.Text = "The Deer Trial\r\n-The Colors Game-";
            this.btnDeerTrial.UseVisualStyleBackColor = true;
            this.btnDeerTrial.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnBearTrial
            // 
            this.btnBearTrial.BackgroundImage = global::GameMenu.Properties.Resources.Bear;
            this.btnBearTrial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBearTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBearTrial.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnBearTrial.FlatAppearance.BorderSize = 2;
            this.btnBearTrial.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBearTrial.Font = new System.Drawing.Font("Jokerman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBearTrial.ForeColor = System.Drawing.Color.Red;
            this.btnBearTrial.Location = new System.Drawing.Point(13, 286);
            this.btnBearTrial.Margin = new System.Windows.Forms.Padding(2);
            this.btnBearTrial.Name = "btnBearTrial";
            this.btnBearTrial.Size = new System.Drawing.Size(375, 272);
            this.btnBearTrial.TabIndex = 4;
            this.btnBearTrial.Text = "The Bear Trial\r\n-The Math Game-";
            this.btnBearTrial.UseVisualStyleBackColor = true;
            this.btnBearTrial.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnIslandTrial
            // 
            this.btnIslandTrial.BackgroundImage = global::GameMenu.Properties.Resources.Island;
            this.btnIslandTrial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnIslandTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIslandTrial.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnIslandTrial.FlatAppearance.BorderSize = 2;
            this.btnIslandTrial.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnIslandTrial.Font = new System.Drawing.Font("Jokerman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIslandTrial.ForeColor = System.Drawing.Color.Red;
            this.btnIslandTrial.Location = new System.Drawing.Point(1150, 10);
            this.btnIslandTrial.Margin = new System.Windows.Forms.Padding(2);
            this.btnIslandTrial.Name = "btnIslandTrial";
            this.btnIslandTrial.Size = new System.Drawing.Size(375, 272);
            this.btnIslandTrial.TabIndex = 3;
            this.btnIslandTrial.Text = "The Island Trial\r\n-Dialogue Choices-";
            this.btnIslandTrial.UseVisualStyleBackColor = true;
            this.btnIslandTrial.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnBridgeTrial
            // 
            this.btnBridgeTrial.BackgroundImage = global::GameMenu.Properties.Resources.Bridge;
            this.btnBridgeTrial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBridgeTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBridgeTrial.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnBridgeTrial.FlatAppearance.BorderSize = 2;
            this.btnBridgeTrial.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBridgeTrial.Font = new System.Drawing.Font("Jokerman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBridgeTrial.ForeColor = System.Drawing.Color.Red;
            this.btnBridgeTrial.Location = new System.Drawing.Point(771, 10);
            this.btnBridgeTrial.Margin = new System.Windows.Forms.Padding(2);
            this.btnBridgeTrial.Name = "btnBridgeTrial";
            this.btnBridgeTrial.Size = new System.Drawing.Size(375, 272);
            this.btnBridgeTrial.TabIndex = 2;
            this.btnBridgeTrial.Text = "The Bridge Trial\r\n-The Puzzle Game-";
            this.btnBridgeTrial.UseVisualStyleBackColor = true;
            this.btnBridgeTrial.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnHorseTrial
            // 
            this.btnHorseTrial.BackgroundImage = global::GameMenu.Properties.Resources.Stable;
            this.btnHorseTrial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHorseTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHorseTrial.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnHorseTrial.FlatAppearance.BorderSize = 2;
            this.btnHorseTrial.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnHorseTrial.Font = new System.Drawing.Font("Jokerman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHorseTrial.ForeColor = System.Drawing.Color.Red;
            this.btnHorseTrial.Location = new System.Drawing.Point(392, 10);
            this.btnHorseTrial.Margin = new System.Windows.Forms.Padding(2);
            this.btnHorseTrial.Name = "btnHorseTrial";
            this.btnHorseTrial.Size = new System.Drawing.Size(375, 272);
            this.btnHorseTrial.TabIndex = 1;
            this.btnHorseTrial.Text = "The Horse Trial\r\n-Alphabetical Sorting-";
            this.btnHorseTrial.UseVisualStyleBackColor = true;
            this.btnHorseTrial.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // btnCastleTrial
            // 
            this.btnCastleTrial.BackgroundImage = global::GameMenu.Properties.Resources.Castle;
            this.btnCastleTrial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCastleTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCastleTrial.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnCastleTrial.FlatAppearance.BorderSize = 2;
            this.btnCastleTrial.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCastleTrial.Font = new System.Drawing.Font("Jokerman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCastleTrial.ForeColor = System.Drawing.Color.Red;
            this.btnCastleTrial.Location = new System.Drawing.Point(13, 10);
            this.btnCastleTrial.Margin = new System.Windows.Forms.Padding(2);
            this.btnCastleTrial.Name = "btnCastleTrial";
            this.btnCastleTrial.Size = new System.Drawing.Size(375, 272);
            this.btnCastleTrial.TabIndex = 0;
            this.btnCastleTrial.Text = "The Castle Trial\r\n-Spot the Differences-";
            this.btnCastleTrial.UseVisualStyleBackColor = true;
            this.btnCastleTrial.Click += new System.EventHandler(this.GameButton_Click);
            // 
            // GameMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1540, 845);
            this.Controls.Add(this.btnRandomGame);
            this.Controls.Add(this.btnGameOfChance);
            this.Controls.Add(this.btnWatcherTrial);
            this.Controls.Add(this.btnEscapeTrial);
            this.Controls.Add(this.btnHelpersTrial);
            this.Controls.Add(this.btnRunningTrial);
            this.Controls.Add(this.btnDeerTrial);
            this.Controls.Add(this.btnBearTrial);
            this.Controls.Add(this.btnIslandTrial);
            this.Controls.Add(this.btnBridgeTrial);
            this.Controls.Add(this.btnHorseTrial);
            this.Controls.Add(this.btnCastleTrial);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "GameMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Game Menu";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.GameMenuForm_Load);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnCastleTrial;
        private System.Windows.Forms.Button btnHorseTrial;
        private System.Windows.Forms.Button btnBridgeTrial;
        private System.Windows.Forms.Button btnIslandTrial;
        private System.Windows.Forms.Button btnHelpersTrial;
        private System.Windows.Forms.Button btnRunningTrial;
        private System.Windows.Forms.Button btnDeerTrial;
        private System.Windows.Forms.Button btnBearTrial;
        private System.Windows.Forms.Button btnRandomGame;
        private System.Windows.Forms.Button btnGameOfChance;
        private System.Windows.Forms.Button btnWatcherTrial;
        private System.Windows.Forms.Button btnEscapeTrial;
        private System.Windows.Forms.Timer timerRandomColor;
    }
}
