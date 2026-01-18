// =============================================================================
// The Helpers Trial - Who's Who
// =============================================================================
// In this trial, players must identify the magical helpers from the Harap-Alb
// story by watching video clips and selecting the correct character name.
// The helpers are: Gerila, Flamanzila, Setila, Ochila, and Pasari-Lati-Lungila.
// =============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HelpersTrial
{
    /// <summary>
    /// Helpers Trial form - a character identification game.
    /// Players watch videos and identify which magical helper is shown.
    /// </summary>
    public partial class HelpersTrialForm : Form
    {
        #region Constants

        /// <summary>Total number of helper characters/rounds.</summary>
        private const int TotalHelpers = 5;

        /// <summary>Video pause delay (in timer ticks).</summary>
        private const int VideoPauseDelay = 3;

        #endregion

        #region Private Fields

        /// <summary>Current round number (0-4).</summary>
        private int _currentRound;

        /// <summary>Number of correct guesses.</summary>
        private int _correctCount;

        /// <summary>Timer counter for video pause.</summary>
        private int _timerCount;

        /// <summary>Index into shuffled helper list.</summary>
        private int _listIndex;

        /// <summary>Result of last guess (1 = correct, 0 = wrong).</summary>
        private int _lastResult;

        /// <summary>Shuffled order of helper indices (1-5).</summary>
        private int[] _helperOrder;

        /// <summary>Base path for video resources.</summary>
        private readonly string _videoPath;

        /// <summary>
        /// Maps helper index to video filename and button identifier.
        /// </summary>
        private readonly Dictionary<int, (string VideoFile, string ButtonId)> _helperInfo;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes the Helpers Trial form.
        /// </summary>
        public HelpersTrialForm()
        {
            InitializeComponent();

            _videoPath = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Resources\\Video\\";

            _helperInfo = new Dictionary<int, (string, string)>
            {
                { 1, ("Gerila.mp4", "Gerila") },
                { 2, ("Flamanzila.mp4", "Flamanzila") },
                { 3, ("Ochila.mp4", "Ochila") },
                { 4, ("PasariLatiLungila.mp4", "PasariLatiLungila") },
                { 5, ("Setila.mp4", "Setila") }
            };

            _helperOrder = new[] { 1, 2, 3, 4, 5 };
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles form load - initializes the game.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;
            timer1.Stop();

            // Disable helper buttons until game starts
            SetHelperButtonsEnabled(false);

            // Shuffle helper order
            ShuffleHelperOrder();
        }

        /// <summary>
        /// Timer tick - pauses video after delay.
        /// </summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            _timerCount++;
            if (_timerCount == VideoPauseDelay)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
            }
        }

        /// <summary>
        /// Handles Start button click - begins the game.
        /// </summary>
        private void btnStart_Click(object sender, EventArgs e)
        {
            _currentRound = 0;
            _correctCount = 0;
            _listIndex = 0;

            SetHelperButtonsEnabled(true);
            PlayNextVideo();
            _currentRound++;

            btnStart.Enabled = false;
            Corect.Visible = false;
            Gresit.Visible = false;
        }

        /// <summary>
        /// Handles Gerila button click.
        /// </summary>
        private void btnGerila_Click(object sender, EventArgs e)
        {
            ProcessGuess("Gerila");
        }

        /// <summary>
        /// Handles Flamanzila button click.
        /// </summary>
        private void btnFlamanzila_Click(object sender, EventArgs e)
        {
            ProcessGuess("Flamanzila");
        }

        /// <summary>
        /// Handles Setila button click.
        /// </summary>
        private void btnSetila_Click(object sender, EventArgs e)
        {
            ProcessGuess("Setila");
        }

        /// <summary>
        /// Handles Ochila button click.
        /// </summary>
        private void btnOchila_Click(object sender, EventArgs e)
        {
            ProcessGuess("Ochila");
        }

        /// <summary>
        /// Handles Pasari-Lati-Lungila button click.
        /// </summary>
        private void btnPasarila_Click(object sender, EventArgs e)
        {
            ProcessGuess("PasariLatiLungila");
        }

        /// <summary>
        /// Handles Play Again button click.
        /// </summary>
        private void btn102_Click(object sender, EventArgs e)
        {
            var newGame = new HelpersTrialForm();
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
        /// Shuffles the helper order using Fisher-Yates algorithm.
        /// </summary>
        private void ShuffleHelperOrder()
        {
            var random = new Random();
            for (int i = _helperOrder.Length; i > 1; i--)
            {
                int j = random.Next(i);
                int tmp = _helperOrder[j];
                _helperOrder[j] = _helperOrder[i - 1];
                _helperOrder[i - 1] = tmp;
            }
        }

        /// <summary>
        /// Fisher-Yates shuffle for generic arrays (kept for compatibility).
        /// </summary>
        public T[] Shuffle1<T>(T[] array)
        {
            var random = new Random();
            for (int i = array.Length; i > 0; i--)
            {
                int j = random.Next(i);
                T tmp = array[j];
                array[j] = array[i - 1];
                array[i - 1] = tmp;
            }
            return array;
        }

        /// <summary>
        /// Plays the next helper video in sequence.
        /// </summary>
        private void PlayNextVideo()
        {
            int helperIndex = _helperOrder[_listIndex];
            var info = _helperInfo[helperIndex];

            axWindowsMediaPlayer1.URL = _videoPath + info.VideoFile;
            _timerCount = 0;
            timer1.Start();
            axWindowsMediaPlayer1.Ctlcontrols.play();
            _listIndex++;
        }

        /// <summary>
        /// Processes a player's guess.
        /// </summary>
        private void ProcessGuess(string characterName)
        {
            // Check if guess is correct
            bool isCorrect = axWindowsMediaPlayer1.URL.Contains(characterName);

            if (_currentRound == 0)
            {
                // Game not started yet
                btnStart.Enabled = true;
                axWindowsMediaPlayer1.Ctlcontrols.stop();
                return;
            }

            // Update feedback
            if (isCorrect)
            {
                Corect.Visible = true;
                Gresit.Visible = false;
                _correctCount++;
            }
            else
            {
                Gresit.Visible = true;
                Corect.Visible = false;
            }

            axWindowsMediaPlayer1.Ctlcontrols.stop();

            // Check if game is complete
            if (_currentRound >= TotalHelpers)
            {
                ShowWinScreen();
            }
            else
            {
                PlayNextVideo();
                _currentRound++;
            }
        }

        /// <summary>
        /// Enables or disables all helper selection buttons.
        /// </summary>
        private void SetHelperButtonsEnabled(bool enabled)
        {
            btnGerila.Enabled = enabled;
            btnFlamanzila.Enabled = enabled;
            btnSetila.Enabled = enabled;
            btnOchila.Enabled = enabled;
            btnPasarila.Enabled = enabled;
        }

        /// <summary>
        /// Shows the win screen with final score.
        /// </summary>
        private void ShowWinScreen()
        {
            btn102.BringToFront();
            btn103.BringToFront();
            btn101.Visible = true;
            btn102.Visible = true;
            btn103.Visible = true;
            button1.Text = $"You guessed {_correctCount} out of {TotalHelpers}. Well done!";
        }

        #endregion
    }
}

