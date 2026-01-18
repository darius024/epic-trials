// =============================================================================
// The Escape Trial - Maze Game
// =============================================================================
// In this trial, players must navigate a maze by moving their cursor from
// the entrance to the exit without touching the walls. They have 2 minutes
// to complete the maze before the brass house catches fire.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EscapeTrial
{
    /// <summary>
    /// Escape Trial form - a timed maze navigation game.
    /// Players guide their cursor through a maze without touching walls.
    /// </summary>
    public partial class EscapeTrialForm : Form
    {
        #region Constants

        /// <summary>Starting minutes on the timer.</summary>
        private const int StartMinutes = 2;

        /// <summary>Delay after game end before showing results (in ticks).</summary>
        private const int ResultDelay = 4;

        #endregion

        #region Private Fields

        /// <summary>Remaining minutes on the countdown timer.</summary>
        private int _minutes;

        /// <summary>Remaining seconds on the countdown timer.</summary>
        private int _seconds;

        /// <summary>Counter for result screen animation.</summary>
        private int _resultTimer;

        /// <summary>Collection of all maze wall picture boxes.</summary>
        private List<PictureBox> _mazeWalls;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes the Escape Trial form.
        /// </summary>
        public EscapeTrialForm()
        {
            InitializeComponent();
            this.Left = -11;
            this.Top = 0;
            timer2.Stop();
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles form load - initializes the maze and starts the timer.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;

            // Initialize game state
            _minutes = StartMinutes;
            _seconds = 0;

            // Build list of all maze wall controls
            InitializeMazeWalls();

            // Hide start button and position cursor
            Start.Visible = false;
            MoveCursorToStart();

            // Start countdown
            timer1.Start();
        }

        /// <summary>
        /// Handles Start button click - restarts the maze.
        /// </summary>
        private void Start_Click(object sender, EventArgs e)
        {
            Start.Visible = false;
            MoveCursorToStart();
            timer1.Start();
        }

        /// <summary>
        /// Handles mouse entering a wall - resets cursor to start.
        /// </summary>
        private void pictureBox117_MouseEnter_1(object sender, EventArgs e)
        {
            btn2.Text = "Careful—don't touch the scorching walls!";
            MoveCursorToStart();
        }

        /// <summary>
        /// Handles mouse entering the exit - player wins!
        /// </summary>
        private void pictureBox117_MouseEnter(object sender, EventArgs e)
        {
            // Victory!
            btn2.BackColor = Color.GreenYellow;
            btn2.FlatAppearance.MouseDownBackColor = Color.GreenYellow;
            btn2.FlatAppearance.MouseOverBackColor = Color.GreenYellow;
            btn2.ForeColor = Color.OrangeRed;
            btn2.Text = "You made it! Freedom at last—well done!";

            pictureBox118.BackgroundImage = Properties.Resources.Casa_iesire;

            // Stop game timer, start result timer
            timer1.Stop();
            _resultTimer = 0;
            timer2.Start();

            // Disable all maze interactions
            DisableAllMazeWalls();
        }

        /// <summary>
        /// Countdown timer tick - updates the clock display.
        /// </summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            _seconds--;

            // Handle minute rollover
            if (_seconds < 0)
            {
                _minutes--;
                _seconds = 59;
            }

            // Check for timeout
            if (_minutes == 0 && _seconds == 0)
            {
                HandleTimeout();
            }

            // Update display
            UpdateTimerDisplay();
        }

        /// <summary>
        /// Result screen timer tick - shows win/lose screen after delay.
        /// </summary>
        private void timer2_Tick(object sender, EventArgs e)
        {
            _resultTimer++;

            if (_resultTimer == ResultDelay)
            {
                ShowResultScreen();
            }
        }

        /// <summary>
        /// Handles Play Again button click.
        /// </summary>
        private void btn102_Click(object sender, EventArgs e)
        {
            var newGame = new EscapeTrialForm();
            this.Close();
            newGame.Show();
        }

        /// <summary>
        /// Handles Exit button click.
        /// </summary>
        private void btn103_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Initializes the collection of maze wall picture boxes.
        /// </summary>
        private void InitializeMazeWalls()
        {
            _mazeWalls = this.Controls.OfType<PictureBox>()
                .Where(pb => pb.Name.StartsWith("pictureBox"))
                .ToList();
        }

        /// <summary>
        /// Moves the cursor to the maze starting position.
        /// </summary>
        private void MoveCursorToStart()
        {
            Point startingPoint = pictureBox116.Location;
            startingPoint.Offset(10, 15);
            Cursor.Position = PointToScreen(startingPoint);
        }

        /// <summary>
        /// Updates the timer display label.
        /// </summary>
        private void UpdateTimerDisplay()
        {
            string secDisplay = _seconds < 10 ? $"0{_seconds}" : _seconds.ToString();
            label1.Text = $"0{_minutes} : {secDisplay}";
        }

        /// <summary>
        /// Handles timeout - player loses.
        /// </summary>
        private void HandleTimeout()
        {
            timer1.Stop();
            DisableAllMazeWalls();

            // Show failure message
            btn2.BackColor = Color.Red;
            btn2.FlatAppearance.MouseDownBackColor = Color.Red;
            btn2.FlatAppearance.MouseOverBackColor = Color.Red;
            btn2.ForeColor = Color.Blue;
            btn2.Text = "You ran out of time! The brass house was swallowed by flames.";

            _resultTimer = 0;
            timer2.Start();
        }

        /// <summary>
        /// Disables all maze wall picture boxes.
        /// </summary>
        private void DisableAllMazeWalls()
        {
            foreach (var wall in _mazeWalls)
            {
                wall.Enabled = false;
            }
        }

        /// <summary>
        /// Sends all maze elements to back and shows result buttons.
        /// </summary>
        private void ShowResultScreen()
        {
            timer2.Stop();

            // Send maze elements to back
            btn101.SendToBack();
            foreach (var wall in _mazeWalls)
            {
                wall.SendToBack();
            }

            // Show result buttons
            btn102.BringToFront();
            btn103.BringToFront();
            btn101.Visible = true;
            btn102.Visible = true;
            btn103.Visible = true;
        }

        #endregion
    }
}
