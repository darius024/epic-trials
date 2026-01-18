// =============================================================================
// The Weapons Trial - Reaction Game
// =============================================================================
// A two-player reaction game where targets appear randomly on screen.
// Each player takes turns hitting as many targets as possible.
// Player 1 goes first (6 targets), then Player 2 (6 targets).
// The player with the most hits wins!
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WeaponsTrial
{
    /// <summary>
    /// Weapons Trial form - a two-player reaction/reflex game.
    /// Players take turns clicking on randomly appearing targets.
    /// </summary>
    public partial class WeaponsTrialForm : Form
    {
        #region Constants

        /// <summary>Number of targets per player.</summary>
        private const int TargetsPerPlayer = 6;

        /// <summary>Total targets in the game.</summary>
        private const int TotalTargets = 12;

        /// <summary>Initial countdown before game starts.</summary>
        private const int InitialCountdown = 5;

        /// <summary>Time each target is visible.</summary>
        private const int TargetVisibleTime = 4;

        /// <summary>Brief pause after hitting a target.</summary>
        private const int HitPauseTime = 1;

        /// <summary>Pause between players.</summary>
        private const int PlayerSwitchPause = 6;

        #endregion

        #region Private Fields

        /// <summary>Countdown timer value.</summary>
        private int _countdown;

        /// <summary>Number of targets that have appeared.</summary>
        private int _targetCount;

        /// <summary>Player 1's hit count.</summary>
        private int _player1Hits;

        /// <summary>Player 2's hit count.</summary>
        private int _player2Hits;

        /// <summary>Current player (0 = Player 1, 1 = Player 2).</summary>
        private int _currentPlayer;

        /// <summary>Random number generator.</summary>
        private readonly Random _random;

        /// <summary>Target buttons that can appear.</summary>
        private Button[] _targetButtons;

        /// <summary>Hit effect buttons shown when target is hit.</summary>
        private Button[] _hitEffectButtons;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes the Weapons Trial form.
        /// </summary>
        public WeaponsTrialForm()
        {
            InitializeComponent();
            _random = new Random();
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles form load - initializes the game.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeGame();
        }

        /// <summary>
        /// Main game timer - controls target visibility and game flow.
        /// </summary>
        private void timer_Tick(object sender, EventArgs e)
        {
            _countdown--;

            if (_countdown == 0)
            {
                HideAllTargets();

                // Special handling for player switch
                if (_targetCount == TargetsPerPlayer - 1)
                {
                    _countdown = PlayerSwitchPause;
                    timer.Start();
                }

                _countdown = TargetVisibleTime;
                timer1.Start();
            }

            // Check for game end
            if (_targetCount == TotalTargets)
            {
                EndGame();
            }
        }

        /// <summary>
        /// Secondary timer - handles delays and shows next target.
        /// </summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            _countdown--;

            if (_countdown == 0)
            {
                HideAllTargets();
                ShowRandomTarget();
            }
        }

        /// <summary>Target button 1 click handler.</summary>
        private void button10_Click(object sender, EventArgs e) => HandleTargetHit(0, button18);

        /// <summary>Target button 2 click handler.</summary>
        private void button11_Click(object sender, EventArgs e) => HandleTargetHit(1, button20);

        /// <summary>Target button 3 click handler.</summary>
        private void button12_Click(object sender, EventArgs e) => HandleTargetHit(2, button19);

        /// <summary>Target button 4 click handler.</summary>
        private void button13_Click(object sender, EventArgs e) => HandleTargetHit(3, button22);

        /// <summary>Target button 5 click handler.</summary>
        private void button14_Click(object sender, EventArgs e) => HandleTargetHit(4, button23);

        /// <summary>Target button 6 click handler.</summary>
        private void button15_Click(object sender, EventArgs e) => HandleTargetHit(5, button21);

        /// <summary>Target button 7 click handler.</summary>
        private void button16_Click(object sender, EventArgs e) => HandleTargetHit(6, button24);

        /// <summary>Target button 8 click handler.</summary>
        private void button17_Click(object sender, EventArgs e) => HandleTargetHit(7, button25);

        /// <summary>
        /// Handles Play Again button click.
        /// </summary>
        private void btn102_Click(object sender, EventArgs e)
        {
            var newGame = new WeaponsTrialForm();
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

        /// <summary>
        /// Win text button click (no action needed).
        /// </summary>
        private void btn101_Click(object sender, EventArgs e)
        {
            // No action needed
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Initializes the game state.
        /// </summary>
        private void InitializeGame()
        {
            _targetCount = 0;
            _player1Hits = 0;
            _player2Hits = 0;
            _currentPlayer = 0;

            // Initialize button arrays
            _targetButtons = new Button[]
            {
                button10, button11, button12, button13,
                button14, button15, button16, button17
            };

            _hitEffectButtons = new Button[]
            {
                button18, button19, button20, button21,
                button22, button23, button24, button25
            };

            // Hide all targets initially
            HideAllTargets();

            // Show initial message and start countdown
            button26.Text = "Player 1's turn. Get ready!";
            _countdown = InitialCountdown;
            timer.Start();
        }

        /// <summary>
        /// Shows a random target on screen.
        /// </summary>
        private void ShowRandomTarget()
        {
            // Check for player switch
            if (_targetCount == TargetsPerPlayer)
            {
                button26.Text = "Player 2's turn. Get ready!";
                _currentPlayer = 1;
            }

            // Show random target (1-8)
            int index = _random.Next(0, _targetButtons.Length);
            _targetButtons[index].Visible = true;

            _countdown = TargetVisibleTime;
            timer.Start();
            _targetCount++;
        }

        /// <summary>
        /// Handles a successful target hit.
        /// </summary>
        private void HandleTargetHit(int targetIndex, Button hitEffect)
        {
            // Award point to current player
            if (_currentPlayer == 0)
                _player1Hits++;
            else
                _player2Hits++;

            UpdateScoreDisplay();

            // Show hit effect
            hitEffect.Visible = true;

            _countdown = HitPauseTime;
            timer1.Start();
        }

        /// <summary>
        /// Updates the score display labels.
        /// </summary>
        private void UpdateScoreDisplay()
        {
            label1.Text = $"HITS (PLAYER 1): {_player1Hits}";
            label2.Text = $"HITS (PLAYER 2): {_player2Hits}";
        }

        /// <summary>
        /// Hides all target and hit effect buttons.
        /// </summary>
        private void HideAllTargets()
        {
            foreach (var button in _targetButtons)
            {
                button.Visible = false;
            }
            foreach (var button in _hitEffectButtons)
            {
                button.Visible = false;
            }
        }

        /// <summary>
        /// Ends the game and shows the winner.
        /// </summary>
        private void EndGame()
        {
            timer.Stop();
            timer1.Stop();

            // Disable all targets
            foreach (var button in _targetButtons)
            {
                button.Enabled = false;
                button.Visible = false;
            }
            HideAllTargets();

            // Determine winner
            string result;
            if (_player1Hits > _player2Hits)
            {
                result = "Congratulations! Player 1 wins!";
            }
            else if (_player2Hits > _player1Hits)
            {
                result = "Congratulations! Player 2 wins!";
            }
            else
            {
                result = "It's a draw!";
            }

            button26.Text = result;
            btn101.Text = result;
            btn101.Visible = true;
            btn102.Visible = true;
            btn103.Visible = true;
        }

        #endregion
    }
}
