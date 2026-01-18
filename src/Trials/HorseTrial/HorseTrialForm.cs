// =============================================================================
// The Horse Trial - Alphabetical Sorting
// =============================================================================
// In this trial, players must click on 10 horses in alphabetical order
// based on their names. The horses are shuffled randomly at the start.
// Players must select horses from A to Z without making mistakes.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HorseTrial
{
    /// <summary>
    /// Horse Trial form - an alphabetical sorting game.
    /// Players click horses in alphabetical order by name.
    /// </summary>
    public partial class HorseTrialForm : Form
    {
        #region Constants

        /// <summary>Total number of horses to sort.</summary>
        private const int TotalHorses = 10;

        /// <summary>All possible horse names (sorted alphabetically).</summary>
        private static readonly string[] AllHorseNames = 
        {
            "Amadeus", "Barbie", "Calipso", "Daniel", "Ernesto",
            "Fernando", "Goliath", "Mia", "Noah", "Olaf",
            "Piccolo", "Raven", "Rocky", "Sabrina", "Spirit",
            "Thunder", "Uma", "Venus", "Winnie", "Zombie"
        };

        #endregion

        #region Private Fields

        /// <summary>Current horse index the player needs to click (1-based).</summary>
        private int _currentTarget;

        /// <summary>Random number generator for shuffling.</summary>
        private readonly Random _random;

        /// <summary>Array of horse buttons for easy iteration.</summary>
        private Button[] _horseButtons;

        /// <summary>Maps horse buttons to their expected click order (1-10).</summary>
        private Dictionary<Button, int> _horseOrder;

        /// <summary>Names assigned to each horse for this game.</summary>
        private string[] _assignedNames;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes the Horse Trial form.
        /// </summary>
        public HorseTrialForm()
        {
            InitializeComponent();
            _random = new Random();
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles form load - positions horses and starts the game.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;

            InitializeHorseButtons();
            SetupNewGame();
        }

        /// <summary>
        /// Handles click on horse 1 (first in alphabetical order).
        /// </summary>
        private void cal1_Click(object sender, EventArgs e) => HandleHorseClick(cal1, 1);

        /// <summary>
        /// Handles click on horse 2 (second in alphabetical order).
        /// </summary>
        private void cal2_Click(object sender, EventArgs e) => HandleHorseClick(cal2, 2);

        /// <summary>
        /// Handles click on horse 3.
        /// </summary>
        private void cal3_Click(object sender, EventArgs e) => HandleHorseClick(cal3, 3);

        /// <summary>
        /// Handles click on horse 4.
        /// </summary>
        private void cal4_Click(object sender, EventArgs e) => HandleHorseClick(cal4, 4);

        /// <summary>
        /// Handles click on horse 5.
        /// </summary>
        private void cal5_Click(object sender, EventArgs e) => HandleHorseClick(cal5, 5);

        /// <summary>
        /// Handles click on horse 6.
        /// </summary>
        private void cal6_Click(object sender, EventArgs e) => HandleHorseClick(cal6, 6);

        /// <summary>
        /// Handles click on horse 7.
        /// </summary>
        private void cal7_Click(object sender, EventArgs e) => HandleHorseClick(cal7, 7);

        /// <summary>
        /// Handles click on horse 8.
        /// </summary>
        private void cal8_Click(object sender, EventArgs e) => HandleHorseClick(cal8, 8);

        /// <summary>
        /// Handles click on horse 9.
        /// </summary>
        private void cal9_Click(object sender, EventArgs e) => HandleHorseClick(cal9, 9);

        /// <summary>
        /// Handles click on horse 10 (last in alphabetical order).
        /// </summary>
        private void cal10_Click(object sender, EventArgs e) => HandleHorseClick(cal10, 10);

        /// <summary>
        /// Handles Resume button click - continues from current state.
        /// </summary>
        private void Reluare_Click(object sender, EventArgs e)
        {
            EnableAllHorses();
            HideFeedback();
        }

        /// <summary>
        /// Handles Reset button click - restarts the game.
        /// </summary>
        private void Resetare_Click(object sender, EventArgs e)
        {
            _currentTarget = 1;
            EnableAllHorses();
            ShowAllHorses();
            HideFeedback();
        }

        /// <summary>
        /// Handles Play Again button click - starts a new game.
        /// </summary>
        private void btn102_Click(object sender, EventArgs e)
        {
            var newGame = new HorseTrialForm();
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
        /// Initializes the array of horse buttons for easy iteration.
        /// </summary>
        private void InitializeHorseButtons()
        {
            _horseButtons = new Button[] 
            { 
                cal1, cal2, cal3, cal4, cal5, 
                cal6, cal7, cal8, cal9, cal10 
            };
        }

        /// <summary>
        /// Sets up a new game with shuffled horse positions and names.
        /// </summary>
        private void SetupNewGame()
        {
            _currentTarget = 1;

            // Select 10 random names from the pool
            var selectedIndices = Enumerable.Range(0, AllHorseNames.Length)
                .OrderBy(x => _random.Next())
                .Take(TotalHorses)
                .ToArray();

            // Sort the selected names alphabetically
            _assignedNames = selectedIndices
                .Select(i => AllHorseNames[i])
                .OrderBy(name => name)
                .ToArray();

            // Assign names to buttons (button index = alphabetical order)
            for (int i = 0; i < TotalHorses; i++)
            {
                _horseButtons[i].Text = _assignedNames[i];
            }

            // Shuffle visual positions
            ShuffleHorsePositions();

            // Show all horses
            ShowAllHorses();
            EnableAllHorses();
            HideFeedback();
            HideWinScreen();
        }

        /// <summary>
        /// Shuffles the visual positions of horses on the screen.
        /// </summary>
        private void ShuffleHorsePositions()
        {
            int width = cai_fundal.Width;
            int height = cai_fundal.Height;
            int left = cai_fundal.Left;
            int top = cai_fundal.Top;

            // Calculate horizontal positions for horses
            var positions = Enumerable.Range(0, TotalHorses)
                .Select(i => (2 * i + 1) * width / (2 * TotalHorses) + left)
                .ToArray();

            // Shuffle position order
            var shuffledIndices = Enumerable.Range(0, TotalHorses)
                .OrderBy(x => _random.Next())
                .ToArray();

            // Assign positions to horses
            int y = height / 8 + top;
            for (int i = 0; i < TotalHorses; i++)
            {
                _horseButtons[i].Location = new Point(positions[shuffledIndices[i]], y);
            }
        }

        /// <summary>
        /// Handles a horse button click and checks if it's the correct choice.
        /// </summary>
        /// <param name="button">The clicked horse button.</param>
        /// <param name="expectedOrder">The alphabetical order this button represents (1-10).</param>
        private void HandleHorseClick(Button button, int expectedOrder)
        {
            if (expectedOrder == _currentTarget)
            {
                // Correct choice
                _currentTarget++;
                button.Visible = false;
                ShowCorrectFeedback();

                // Check for win
                if (_currentTarget > TotalHorses)
                {
                    ShowWinScreen();
                }
            }
            else
            {
                // Wrong choice
                DisableAllHorses();
                ShowWrongFeedback();
            }
        }

        /// <summary>
        /// Shows feedback for a correct answer.
        /// </summary>
        private void ShowCorrectFeedback()
            {
                Gresit.Visible = false;
                Corect.Visible = true;
                Reluare.Visible = false;
                Resetare.Visible = false;
            }

        /// <summary>
        /// Shows feedback for a wrong answer with retry options.
        /// </summary>
        private void ShowWrongFeedback()
        {
                Gresit.Visible = true;
                Corect.Visible = false;
                Reluare.Visible = true;
                Resetare.Visible = true;
        }

        /// <summary>
        /// Hides all feedback labels and buttons.
        /// </summary>
        private void HideFeedback()
            {
                Gresit.Visible = false;
            Corect.Visible = false;
                Reluare.Visible = false;
                Resetare.Visible = false;
            }

        /// <summary>
        /// Disables all horse buttons.
        /// </summary>
        private void DisableAllHorses()
        {
            foreach (var button in _horseButtons)
            {
                button.Enabled = false;
            }
        }

        /// <summary>
        /// Enables all horse buttons.
        /// </summary>
        private void EnableAllHorses()
        {
            foreach (var button in _horseButtons)
            {
                button.Enabled = true;
            }
        }

        /// <summary>
        /// Shows all horse buttons.
        /// </summary>
        private void ShowAllHorses()
        {
            foreach (var button in _horseButtons)
            {
                button.Visible = true;
            }
            cai_fundal.Visible = true;
            START.Visible = false;
        }

        /// <summary>
        /// Shows the win screen.
        /// </summary>
        private void ShowWinScreen()
        {
                btn101.Visible = true;
                btn102.Visible = true;
                btn103.Visible = true;
        }

        /// <summary>
        /// Hides the win screen.
        /// </summary>
        private void HideWinScreen()
        {
            btn101.Visible = false;
            btn102.Visible = false;
            btn103.Visible = false;
        }

        /// <summary>
        /// Fisher-Yates shuffle algorithm for arrays.
        /// </summary>
        public T[] Shuffle1<T>(T[] array)
        {
            for (int i = array.Length; i > 1; i--)
            {
                int j = _random.Next(i);
                T tmp = array[j];
                array[j] = array[i - 1];
                array[i - 1] = tmp;
            }
            return array;
        }

        #endregion
    }
}
