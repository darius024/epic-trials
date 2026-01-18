// =============================================================================
// The Tic-Tac-Toe Trial - Classic Two-Player Game
// =============================================================================
// A classic Tic-Tac-Toe game where two players take turns.
// Player 1 (Harap-Alb) uses X marks, Player 2 (Bald Man) uses O marks.
// First player to get three in a row wins!
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TicTacToeTrial
{
    /// <summary>
    /// Tic-Tac-Toe Trial form - a two-player game where players take turns.
    /// </summary>
    public partial class TicTacToeTrialForm : Form
    {
        #region Constants

        /// <summary>Player 1 marker value.</summary>
        private const int Player1Mark = 0;

        /// <summary>Player 2 marker value.</summary>
        private const int Player2Mark = 1;

        /// <summary>Empty cell value.</summary>
        private const int EmptyCell = 2;

        /// <summary>Total cells on the board.</summary>
        private const int TotalCells = 9;

        /// <summary>Winning line combinations (indices into the board).</summary>
        private static readonly int[][] WinningLines = new int[][]
        {
            new[] { 0, 1, 2 }, // Top row
            new[] { 3, 4, 5 }, // Middle row
            new[] { 6, 7, 8 }, // Bottom row
            new[] { 0, 3, 6 }, // Left column
            new[] { 1, 4, 7 }, // Center column
            new[] { 2, 5, 8 }, // Right column
            new[] { 0, 4, 8 }, // Diagonal top-left to bottom-right
            new[] { 2, 4, 6 }  // Diagonal top-right to bottom-left
        };

        #endregion

        #region Private Fields

        /// <summary>Current player (0 = Player 1, 1 = Player 2).</summary>
        private int _currentPlayer;

        /// <summary>Number of moves made.</summary>
        private int _moveCount;

        /// <summary>Game board state (0 = Player 1, 1 = Player 2, 2 = Empty).</summary>
        private readonly int[] _board;

        /// <summary>Array of cell buttons for easy access.</summary>
        private Button[] _cellButtons;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes the Tic-Tac-Toe Trial form.
        /// </summary>
        public TicTacToeTrialForm()
        {
            InitializeComponent();
            _board = new int[TotalCells];
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles form load - initializes the game.
        /// </summary>
        private void TicTacToeTrialForm_Load(object sender, EventArgs e)
        {
            InitializeGame();
        }

        /// <summary>
        /// Handles cell button clicks - places the current player's mark.
        /// </summary>
        private void CellButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button clickedButton))
                return;

            // Get cell index from button's Tag property
            int cellIndex = int.Parse(clickedButton.Tag.ToString());

            // Only allow moves on empty cells
            if (_board[cellIndex] != EmptyCell)
                return;

            // Place the current player's mark
            _board[cellIndex] = _currentPlayer;
            _moveCount++;

            // Update button appearance
            if (_currentPlayer == Player1Mark)
            {
                clickedButton.BackgroundImage = Properties.Resources.HAr_cap;
            }
            else
            {
                clickedButton.BackgroundImage = Properties.Resources.Cap_spân;
            }
            clickedButton.Enabled = false;

            // Check for winner
            int winner = CheckWinner();
            if (winner != -1)
            {
                string winnerName = (winner == Player1Mark) ? "Harap-Alb" : "Bald Man";
                ShowGameOver($"Well done, {winnerName}!\nYou win!");
                return;
            }

            // Check for draw
            if (_moveCount >= TotalCells)
            {
                ShowGameOver("It's a draw!\nBoth players did well!");
                return;
            }

            // Switch to next player
            _currentPlayer = (_currentPlayer == Player1Mark) ? Player2Mark : Player1Mark;
        }

        /// <summary>
        /// Handles Play Again button click.
        /// </summary>
        private void btnPlayAgain_Click(object sender, EventArgs e)
        {
            var newGame = new TicTacToeTrialForm();
            this.Close();
            newGame.Show();
        }

        /// <summary>
        /// Handles Back to Menu button click.
        /// </summary>
        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Initializes the game state.
        /// </summary>
        private void InitializeGame()
        {
            _currentPlayer = Player1Mark;
            _moveCount = 0;

            // Initialize board to all empty
            for (int i = 0; i < TotalCells; i++)
            {
                _board[i] = EmptyCell;
            }

            // Create array of cell buttons for easy iteration
            _cellButtons = new Button[]
            {
                btnCell1, btnCell2, btnCell3,
                btnCell4, btnCell5, btnCell6,
                btnCell7, btnCell8, btnCell9
            };

            // Reset all cell buttons
            foreach (var button in _cellButtons)
            {
                button.BackgroundImage = null;
                button.Enabled = true;
                button.Visible = true;
            }

            // Hide end game elements
            btnWinMessage.Visible = false;
            btnPlayAgain.Visible = false;
            btnBackToMenu.Visible = false;
        }

        /// <summary>
        /// Checks if there is a winner.
        /// </summary>
        /// <returns>The winning player (0 or 1), or -1 if no winner yet.</returns>
        private int CheckWinner()
        {
            foreach (var line in WinningLines)
            {
                int a = _board[line[0]];
                int b = _board[line[1]];
                int c = _board[line[2]];

                if (a != EmptyCell && a == b && b == c)
                {
                    return a;
                }
            }
            return -1;
        }

        /// <summary>
        /// Shows the game over screen with the specified message.
        /// </summary>
        private void ShowGameOver(string message)
        {
            // Disable all cells
            foreach (var button in _cellButtons)
            {
                button.Enabled = false;
            }

            // Show end game elements
            btnWinMessage.Text = message;
            btnWinMessage.Visible = true;
            btnPlayAgain.Visible = true;
            btnBackToMenu.Visible = true;

            btnWinMessage.BringToFront();
            btnPlayAgain.BringToFront();
            btnBackToMenu.BringToFront();
        }

        #endregion
    }
}
