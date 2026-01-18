// =============================================================================
// Multiplayer Menu Form - Two-Player Trial Selection
// =============================================================================
// This form displays all available multiplayer trials:
//   - Lightning Trial: Fast-paced reaction game
//   - Hangman Trial: Word guessing game
//   - Tic-Tac-Toe Trial: Classic X and O game
//   - Weapons Trial: Target shooting competition
// =============================================================================

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LightningTrial;
using HangmanTrial;
using TicTacToeTrial;
using WeaponsTrial;

namespace MultiplayerMenu
{
    /// <summary>
    /// Multiplayer menu form allowing players to select from various two-player trials.
    /// </summary>
    public partial class MultiplayerMenuForm : Form
    {
        #region Private Fields

        /// <summary>Maps each trial button to its corresponding game form type.</summary>
        private readonly Dictionary<Button, Type> _trialButtonMap;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiplayerMenuForm"/> class.
        /// Sets up the button-to-trial mapping.
        /// </summary>
        public MultiplayerMenuForm()
        {
            InitializeComponent();

            // Map each button to its corresponding game form type
            _trialButtonMap = new Dictionary<Button, Type>
            {
                { btnLightningTrial, typeof(LightningTrialForm) },
                { btnHangmanTrial, typeof(HangmanTrialForm) },
                { btnTicTacToeTrial, typeof(TicTacToeTrialForm) },
                { btnWeaponsTrial, typeof(WeaponsTrialForm) }
            };
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles the form Load event.
        /// Positions the form on screen.
        /// </summary>
        private void MultiplayerMenuForm_Load(object sender, EventArgs e)
        {
            // Position form to fill the screen
            this.Left = -11;
            this.Top = 0;
        }

        /// <summary>
        /// Handles click events for all game buttons.
        /// Opens the corresponding game form.
        /// </summary>
        private void GameButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button clickedButton))
                return;

            if (_trialButtonMap.TryGetValue(clickedButton, out Type formType))
            {
                var gameForm = (Form)Activator.CreateInstance(formType);
                gameForm.Show();
            }
        }

        #endregion
    }
}
