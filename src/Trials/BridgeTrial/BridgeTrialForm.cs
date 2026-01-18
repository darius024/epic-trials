// =============================================================================
// The Bridge Trial - Sliding Puzzle Game
// =============================================================================
// In this trial, players must solve a 5x5 sliding puzzle by moving pieces
// into the empty space. The goal is to arrange all pieces in order.
// The puzzle shows an image of a bridge when completed correctly.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BridgeTrial
{
    /// <summary>
    /// Bridge Trial form - a sliding puzzle game.
    /// Players slide puzzle pieces to arrange them in the correct order.
    /// </summary>
    public partial class BridgeTrialForm : Form
    {
        #region Constants

        /// <summary>Grid dimensions (5x5 = 25 tiles).</summary>
        private const int GridSize = 5;
        private const int TotalTiles = 25;

        /// <summary>Index of the empty/null tile in the image list.</summary>
        private const int EmptyTileIndex = 25;

        /// <summary>Index of the final solved image.</summary>
        private const int SolvedImageIndex = 24;

        #endregion

        #region Private Fields

        /// <summary>Number of moves made by the player.</summary>
        private int _moveCount;

        /// <summary>Timer counter for win animation.</summary>
        private int _animationTimer;

        /// <summary>List of puzzle tile images.</summary>
        private readonly List<Bitmap> _tileImages;

        /// <summary>Array of puzzle buttons in order (index = position).</summary>
        private Button[] _puzzleButtons;

        /// <summary>
        /// Adjacency map: for each button, lists its neighboring buttons.
        /// A move is valid if the clicked button is adjacent to the empty space.
        /// </summary>
        private Dictionary<Button, Button[]> _adjacencyMap;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes the Bridge Trial form and loads puzzle images.
        /// </summary>
        public BridgeTrialForm()
        {
            InitializeComponent();

            // Load all tile images from resources
            _tileImages = new List<Bitmap>
            {
                Properties.Resources._1, Properties.Resources._2, Properties.Resources._3,
                Properties.Resources._4, Properties.Resources._5, Properties.Resources._6,
                Properties.Resources._7, Properties.Resources._8, Properties.Resources._9,
                Properties.Resources._10, Properties.Resources._11, Properties.Resources._12,
                Properties.Resources._13, Properties.Resources._14, Properties.Resources._15,
                Properties.Resources._16, Properties.Resources._17, Properties.Resources._18,
                Properties.Resources._19, Properties.Resources._20, Properties.Resources._21,
                Properties.Resources._22, Properties.Resources._23, Properties.Resources._24,
                Properties.Resources._25, Properties.Resources._null
            };
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles form load - initializes the puzzle.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;

            InitializePuzzleButtons();
            BuildAdjacencyMap();
            ShufflePuzzle();
            timer1.Stop();
            btn_Win.Visible = false;
            _moveCount = 0;
            UpdateMoveDisplay();
        }

        /// <summary>
        /// Handles click on any puzzle tile.
        /// Swaps with empty space if adjacent.
        /// </summary>
        private void ButtonClicked(object sender, EventArgs e)
        {
            var clickedButton = (Button)sender;
            TryMoveTile(clickedButton);
        }

        /// <summary>
        /// Handles shuffle button click - reshuffles the puzzle.
        /// </summary>
        private void btn_Shuffle_Click(object sender, EventArgs e)
        {
            // Only allow shuffle if puzzle isn't already solved
            if (btn25.BackgroundImage != _tileImages[SolvedImageIndex])
            {
                ShufflePuzzle();
                _moveCount = 0;
                UpdateMoveDisplay();
            }
        }

        /// <summary>
        /// Timer tick for win animation.
        /// </summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            _animationTimer++;

            // Blink the win message
            if (_animationTimer < 9)
            {
                btn_Win.Visible = (_animationTimer % 2 == 1);
            }
            else if (_animationTimer == 11)
            {
                timer1.Stop();
                ShowWinScreen();
            }
        }

        /// <summary>
        /// Handles Play Again button click.
        /// </summary>
        private void btn102_Click(object sender, EventArgs e)
        {
            var newGame = new BridgeTrialForm();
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
        /// Initializes the array of puzzle buttons.
        /// </summary>
        private void InitializePuzzleButtons()
        {
            _puzzleButtons = new Button[]
            {
                btn1, btn2, btn3, btn4, btn5,
                btn6, btn7, btn8, btn9, btn10,
                btn11, btn12, btn13, btn14, btn15,
                btn16, btn17, btn18, btn19, btn20,
                btn21, btn22, btn23, btn24, btn25
            };
        }

        /// <summary>
        /// Builds the adjacency map defining which buttons are neighbors.
        /// For a 5x5 grid, each button can have 2-4 neighbors.
        /// </summary>
        private void BuildAdjacencyMap()
        {
            _adjacencyMap = new Dictionary<Button, Button[]>
            {
                // Row 1
                { btn1, new[] { btn2, btn6 } },
                { btn2, new[] { btn1, btn3, btn7 } },
                { btn3, new[] { btn2, btn4, btn8 } },
                { btn4, new[] { btn3, btn5, btn9 } },
                { btn5, new[] { btn4, btn10 } },

                // Row 2
                { btn6, new[] { btn1, btn7, btn11 } },
                { btn7, new[] { btn2, btn6, btn8, btn12 } },
                { btn8, new[] { btn3, btn7, btn9, btn13 } },
                { btn9, new[] { btn4, btn8, btn10, btn14 } },
                { btn10, new[] { btn5, btn9, btn15 } },

                // Row 3
                { btn11, new[] { btn6, btn12, btn16 } },
                { btn12, new[] { btn7, btn11, btn13, btn17 } },
                { btn13, new[] { btn8, btn12, btn14, btn18 } },
                { btn14, new[] { btn9, btn13, btn15, btn19 } },
                { btn15, new[] { btn10, btn14, btn20 } },

                // Row 4
                { btn16, new[] { btn11, btn17, btn21 } },
                { btn17, new[] { btn12, btn16, btn18, btn22 } },
                { btn18, new[] { btn13, btn17, btn19, btn23 } },
                { btn19, new[] { btn14, btn18, btn20, btn24 } },
                { btn20, new[] { btn15, btn19, btn25 } },

                // Row 5
                { btn21, new[] { btn16, btn22 } },
                { btn22, new[] { btn17, btn21, btn23 } },
                { btn23, new[] { btn18, btn22, btn24 } },
                { btn24, new[] { btn19, btn23, btn25 } },
                { btn25, new[] { btn20, btn24 } }
            };
        }

        /// <summary>
        /// Attempts to move a tile into the empty space.
        /// </summary>
        private void TryMoveTile(Button clickedButton)
        {
            // Find if any neighbor is the empty tile
            if (!_adjacencyMap.TryGetValue(clickedButton, out Button[] neighbors))
                return;

            foreach (var neighbor in neighbors)
            {
                if (neighbor.BackgroundImage == _tileImages[EmptyTileIndex])
                {
                    // Swap images
                    neighbor.BackgroundImage = clickedButton.BackgroundImage;
                    clickedButton.BackgroundImage = _tileImages[EmptyTileIndex];

                    // Update move count
                    _moveCount++;
                    UpdateMoveDisplay();

                    // Check for win
                    if (CheckWin())
                    {
                        btn25.BackgroundImage = _tileImages[SolvedImageIndex];
                        _animationTimer = 0;
                        timer1.Start();
                    }

                    break;
                }
            }
        }

        /// <summary>
        /// Shuffles the puzzle tiles randomly.
        /// Ensures the shuffled state is not already solved.
        /// </summary>
        private void ShufflePuzzle()
        {
            var random = new Random();

            do
            {
                // Create shuffled list of tile indices (0-23 + empty tile)
                var indices = Enumerable.Range(0, 24).Concat(new[] { EmptyTileIndex }).ToList();
                var shuffled = indices.OrderBy(x => random.Next()).ToList();

                // Assign images to buttons
                for (int i = 0; i < TotalTiles; i++)
                {
                    _puzzleButtons[i].BackgroundImage = _tileImages[shuffled[i]];
                }
            }
            while (CheckWin()); // Reshuffle if accidentally solved
        }

        /// <summary>
        /// Checks if the puzzle is in the solved state.
        /// </summary>
        private bool CheckWin()
        {
            // Check if all tiles are in correct order (0-24)
            for (int i = 0; i < 24; i++)
            {
                if (_puzzleButtons[i].BackgroundImage != _tileImages[i])
                return false;
            }
            // Last tile should be empty
            return _puzzleButtons[24].BackgroundImage == _tileImages[EmptyTileIndex];
        }

        /// <summary>
        /// Updates the move counter display.
        /// </summary>
        private void UpdateMoveDisplay()
        {
            lbl_Moves.Text = $"Moves: {_moveCount}";
        }

        /// <summary>
        /// Shows the win screen with play again and exit options.
        /// </summary>
        private void ShowWinScreen()
        {
            // Send puzzle elements to back
            btn101.SendToBack();
            foreach (var button in _puzzleButtons)
            {
                button.SendToBack();
            }
                    btn_Pod.SendToBack();
                    btn_Shuffle.SendToBack();
                    btn_Win.SendToBack();

            // Bring win buttons to front
                    btn102.BringToFront();
                    btn103.BringToFront();

                    btn101.Visible = true;
                    btn102.Visible = true;
                    btn103.Visible = true;
        }

        #endregion
    }
}
