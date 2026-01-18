// =============================================================================
// The Castle Trial - Spot the Differences
// =============================================================================
// In this trial, players must find the differences between two images.
// Each difference is represented by a pair of buttons that become highlighted
// when clicked. The player wins after finding all 11 differences.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CastleTrial
{
    /// <summary>
    /// Castle Trial form - a spot-the-differences game.
    /// Players click on areas where two images differ to score points.
    /// </summary>
    public partial class CastleTrialForm : Form
    {
        #region Constants

        /// <summary>Total number of differences to find.</summary>
        private const int TotalDifferences = 11;

        /// <summary>Border size to show when a difference is found.</summary>
        private const int FoundBorderSize = 4;

        #endregion

        #region Private Fields

        /// <summary>Current score - number of differences found.</summary>
        private int _differencesFound;

        /// <summary>
        /// Maps each difference button to its paired button on the other image.
        /// When either button is clicked, both are marked as found.
        /// </summary>
        private Dictionary<Button, Button> _buttonPairs;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes the Castle Trial form.
        /// </summary>
        public CastleTrialForm()
        {
            InitializeComponent();
            InitializeButtonPairs();
        }

        #endregion

        #region Initialization

        /// <summary>
        /// Creates the mapping between paired difference buttons.
        /// Each difference appears in both images, so buttons come in pairs.
        /// </summary>
        private void InitializeButtonPairs()
        {
            _buttonPairs = new Dictionary<Button, Button>
            {
                { btn1, btn12 }, { btn12, btn1 },
                { btn2, btn13 }, { btn13, btn2 },
                { btn3, btn14 }, { btn14, btn3 },
                { btn4, btn15 }, { btn15, btn4 },
                { btn5, btn16 }, { btn16, btn5 },
                { btn6, btn17 }, { btn17, btn6 },
                { btn7, btn18 }, { btn18, btn7 },
                { btn8, btn19 }, { btn19, btn8 },
                { btn9, btn20 }, { btn20, btn9 },
                { btn10, btn21 }, { btn21, btn10 },
                { btn11, btn22 }, { btn22, btn11 }
            };
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles form load - positions form and initializes UI.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;

            // Reset game state
            _differencesFound = 0;
            UpdateScoreDisplay();

            // Make all difference buttons visible
            foreach (var button in _buttonPairs.Keys)
            {
                button.Visible = true;
                button.Enabled = true;
                button.FlatAppearance.BorderSize = 0;
            }

            // Hide win panel
            btn101.Visible = false;
            btn102.Visible = false;
            btn103.Visible = false;
        }

        /// <summary>
        /// Handles click on any difference button.
        /// Marks the button pair as found and updates the score.
        /// </summary>
        private void ButtonClicked(object sender, EventArgs e)
        {
            var clickedButton = (Button)sender;

            // Check if this button has a pair (is a difference button)
            if (!_buttonPairs.TryGetValue(clickedButton, out Button pairedButton))
                return;

            // Check if already found
            if (!clickedButton.Enabled)
                return;

            // Mark both buttons as found
            MarkDifferenceFound(clickedButton);
            MarkDifferenceFound(pairedButton);

            // Update score
            _differencesFound++;
            UpdateScoreDisplay();

            // Check for win
            if (_differencesFound == TotalDifferences)
            {
                ShowWinScreen();
            }
        }

        /// <summary>
        /// Handles Play Again button click - restarts the game.
        /// </summary>
        private void btn102_Click(object sender, EventArgs e)
        {
            var newGame = new CastleTrialForm();
            this.Close();
            newGame.Show();
        }

        /// <summary>
        /// Handles Exit button click - closes the form.
        /// </summary>
        private void btn103_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Marks a single button as found by disabling it and showing a border.
        /// </summary>
        private void MarkDifferenceFound(Button button)
        {
            button.Enabled = false;
            button.FlatAppearance.BorderSize = FoundBorderSize;
        }

        /// <summary>
        /// Updates the score label with the current count.
        /// </summary>
        private void UpdateScoreDisplay()
        {
            lblScore.Text = $"{_differencesFound} / {TotalDifferences}";
            lblScore.Visible = true;
        }

        /// <summary>
        /// Shows the win screen with Play Again and Exit options.
        /// </summary>
        private void ShowWinScreen()
        {
            btn102.BringToFront();
            btn103.BringToFront();
            btn101.Visible = true;
            btn102.Visible = true;
            btn103.Visible = true;
        }

        #endregion
    }
}
