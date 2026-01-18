// =============================================================================
// Game Menu Form - Single Player Trial Selection
// =============================================================================
// This form displays all available single-player trials:
//   - Castle Trial: Spot the Differences
//   - Horse Trial: Alphabetical Sorting
//   - Bridge Trial: Sliding Puzzle
//   - Island Trial: Dialogue Choices
//   - Bear Trial: Math Quiz
//   - Deer Trial: Color Matching
//   - Running Trial: Word Challenge
//   - Helpers Trial: Character Identification
//   - Escape Trial: Maze Navigation
//   - Watcher Trial: Nature Knowledge Quiz
//   - Game of Chance: Luck-based game
//   - Random: Randomly selects one of the above
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CastleTrial;
using HorseTrial;
using BridgeTrial;
using IslandTrial;
using BearTrial;
using DeerTrial;
using RunningTrial;
using HelpersTrial;
using EscapeTrial;
using WatcherTrial;
using BaldManTrial;

namespace GameMenu
{
    /// <summary>
    /// Game menu form allowing players to select from various single-player trials.
    /// </summary>
    public partial class GameMenuForm : Form
    {
        #region Private Fields

        /// <summary>Maps each trial button to its corresponding game form type.</summary>
        private readonly Dictionary<Button, Type> _trialButtonMap;

        /// <summary>Random number generator for button color animation and random game selection.</summary>
        private readonly Random _random;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="GameMenuForm"/> class.
        /// Sets up the button-to-trial mapping.
        /// </summary>
        public GameMenuForm()
        {
            InitializeComponent();
            _random = new Random();

            // Map each button to its corresponding game form type
            _trialButtonMap = new Dictionary<Button, Type>
            {
                { btnCastleTrial, typeof(CastleTrialForm) },
                { btnHorseTrial, typeof(HorseTrialForm) },
                { btnBridgeTrial, typeof(BridgeTrialForm) },
                { btnIslandTrial, typeof(IslandTrialForm) },
                { btnBearTrial, typeof(BearTrialForm) },
                { btnDeerTrial, typeof(DeerTrialForm) },
                { btnRunningTrial, typeof(RunningTrialForm) },
                { btnHelpersTrial, typeof(HelpersTrialForm) },
                { btnEscapeTrial, typeof(EscapeTrialForm) },
                { btnWatcherTrial, typeof(WatcherTrialForm) },
                { btnGameOfChance, typeof(BaldManTrialForm) }
            };
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles the form Load event.
        /// Positions the form on screen.
        /// </summary>
        private void GameMenuForm_Load(object sender, EventArgs e)
        {
            // Position form to fill the screen
            this.Left = -11;
            this.Top = 0;
        }

        /// <summary>
        /// Timer tick event for animating the Random button's text color.
        /// </summary>
        private void timerRandomColor_Tick(object sender, EventArgs e)
        {
            // Animate the Random button with rainbow colors
            btnRandomGame.ForeColor = Color.FromArgb(
                _random.Next(256),
                _random.Next(256),
                _random.Next(256)
            );
        }

        /// <summary>
        /// Handles click events for all game buttons.
        /// Opens the corresponding game form or a random one.
        /// </summary>
        private void GameButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button clickedButton))
                return;

            Form gameForm;

            if (clickedButton == btnRandomGame)
            {
                // Select a random trial from the available games
                var gameTypes = _trialButtonMap.Values.ToList();
                var randomType = gameTypes[_random.Next(gameTypes.Count)];
                gameForm = (Form)Activator.CreateInstance(randomType);
            }
            else if (_trialButtonMap.TryGetValue(clickedButton, out Type formType))
            {
                gameForm = (Form)Activator.CreateInstance(formType);
            }
            else
            {
                return; // Unknown button
            }

            gameForm.Show();
        }

        #endregion
    }
}
