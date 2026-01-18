// =============================================================================
// The Trials of Harap-Alb - Main Launcher
// =============================================================================
// This is the main entry point for the game application.
// From here, players can access:
//   - Single-player game menu (Play)
//   - Game trailer (Watch Trailer)
//   - Multiplayer game menu (Multiplayer)
// =============================================================================

using System;
using System.Windows.Forms;
using GameMenu;
using Trailer;
using MultiplayerMenu;

namespace TheTrialsOfHarapAlb
{
    /// <summary>
    /// Main launcher form for "The Trials of Harap-Alb" game.
    /// Provides access to single-player trials, trailer, and multiplayer modes.
    /// </summary>
    public partial class TheTrialsForm : Form
    {
        #region Private Fields

        /// <summary>Form for the single-player game menu.</summary>
        private GameMenuForm _gameMenuForm;

        /// <summary>Form for viewing the game trailer.</summary>
        private TrailerForm _trailerForm;

        /// <summary>Form for the multiplayer game menu.</summary>
        private MultiplayerMenuForm _multiplayerMenuForm;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="TheTrialsForm"/> class.
        /// Creates instances of all sub-menu forms.
        /// </summary>
        public TheTrialsForm()
        {
            InitializeComponent();
            _gameMenuForm = new GameMenuForm();
            _trailerForm = new TrailerForm();
            _multiplayerMenuForm = new MultiplayerMenuForm();
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles the form Load event.
        /// Positions the form to cover the entire screen.
        /// </summary>
        private void TheTrialsForm_Load(object sender, EventArgs e)
        {
            // Position form to fill the screen (accounts for screen border offsets)
            this.Left = -11;
            this.Top = 0;
        }

        /// <summary>
        /// Handles the Play button click.
        /// Opens the single-player game menu.
        /// </summary>
        private void btnPlay_Click(object sender, EventArgs e)
        {
            _gameMenuForm.Show();
        }

        /// <summary>
        /// Handles the Watch Trailer button click.
        /// Opens the game trailer viewer.
        /// </summary>
        private void btnWatchTrailer_Click(object sender, EventArgs e)
        {
            _trailerForm.Show();
        }

        /// <summary>
        /// Handles the Multiplayer button click.
        /// Opens the multiplayer game menu.
        /// </summary>
        private void btnMultiplayer_Click(object sender, EventArgs e)
        {
            _multiplayerMenuForm.Show();
        }

        #endregion
    }
}
