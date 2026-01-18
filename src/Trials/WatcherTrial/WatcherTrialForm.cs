// =============================================================================
// The Watcher Trial - Nature Knowledge Quiz
// =============================================================================
// In this trial, players answer nature trivia questions while guiding an
// enchanted bird. Wrong answers cost lives (hearts). Three wrong answers
// and the game restarts. Answer all questions correctly to win!
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace WatcherTrial
{
    /// <summary>
    /// Watcher Trial form - a nature knowledge quiz game.
    /// Players answer questions to guide the enchanted bird to safety.
    /// </summary>
    public partial class WatcherTrialForm : Form
    {
        #region Constants

        /// <summary>Total number of questions.</summary>
        private const int TotalQuestions = 6;

        /// <summary>Maximum lives (hearts).</summary>
        private const int MaxLives = 3;

        /// <summary>Timer delay after correct answer (in ticks).</summary>
        private const int CorrectAnswerDelay = 4;

        /// <summary>Timer delay after restart (in ticks).</summary>
        private const int RestartDelay = 12;

        /// <summary>Initial timer delay (in ticks).</summary>
        private const int InitialDelay = 8;

        #endregion

        #region Private Fields

        /// <summary>Timer countdown value.</summary>
        private int _timerCount;

        /// <summary>Current question index (1-6).</summary>
        private int _questionIndex;

        /// <summary>Index into shuffled question list.</summary>
        private int _listIndex;

        /// <summary>Number of wrong answers (lives lost).</summary>
        private int _mistakeCount;

        /// <summary>Flag indicating if game is restarting.</summary>
        private bool _isRestarting;

        /// <summary>Counter for win screen animation.</summary>
        private int _winTimer;

        /// <summary>Shuffled order of question indices (1-6).</summary>
        private int[] _questionOrder;

        /// <summary>Set of correct answers for quick lookup.</summary>
        private readonly HashSet<string> _correctAnswers;

        /// <summary>Base path for video resources.</summary>
        private readonly string _resourcePath;

        /// <summary>
        /// Question data: (question text, answer1, answer2, answer3).
        /// </summary>
        private readonly (string Question, string Ans1, string Ans2, string Ans3)[] _questions;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes the Watcher Trial form.
        /// </summary>
        public WatcherTrialForm()
        {
            InitializeComponent();

            _resourcePath = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Resources\\";

            _questions = new[]
            {
                ("What is a bear's winter sleep called?", "Beauty sleep", "Hibernation", "Rest"),
                ("Where do bees live?", "Honeycomb", "Flower", "Hive"),
                ("Where do deer live?", "Forests", "Savanna", "Jungle"),
                ("How many times its own weight can an ant lift?", "10 times", "15 times", "More than 20 times"),
                ("What is a baby horse called?", "Foal", "Calf", "Kid"),
                ("Which of the following birds cannot fly?", "Pigeon", "Duck", "The Ostrich")
            };

            _correctAnswers = new HashSet<string>
            {
                "Hibernation", "Hive", "Forests", "More than 20 times", "Foal", "The Ostrich"
            };

            _questionOrder = new[] { 1, 2, 3, 4, 5, 6 };
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles form load - starts the game.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;

            InitializeGame();
        }

        /// <summary>
        /// Main game timer tick - handles question timing.
        /// </summary>
        private void timer_Tick(object sender, EventArgs e)
        {
            _timerCount--;

            if (_timerCount == 0)
            {
                if (_questionIndex == TotalQuestions)
                {
                    ShowVictoryScreen();
                }
                else
                {
                    timer.Stop();
                    axWindowsMediaPlayer1.Ctlcontrols.pause();
                    ShowNextQuestion();
                }

                _questionIndex++;
                _listIndex++;
            }
        }

        /// <summary>
        /// Win screen timer tick.
        /// </summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            _winTimer++;
            if (_winTimer == 3)
            {
                btn101.Visible = true;
                btn102.Visible = true;
                btn103.Visible = true;
            }
        }

        /// <summary>
        /// Handles answer button 1 click.
        /// </summary>
        private void rasp1_Click(object sender, EventArgs e)
        {
            ProcessAnswer(rasp1);
        }

        /// <summary>
        /// Handles answer button 2 click.
        /// </summary>
        private void rasp2_Click(object sender, EventArgs e)
        {
            ProcessAnswer(rasp2);
        }

        /// <summary>
        /// Handles answer button 3 click.
        /// </summary>
        private void rasp3_Click(object sender, EventArgs e)
        {
            ProcessAnswer(rasp3);
        }

        /// <summary>
        /// Handles Play Again button click.
        /// </summary>
        private void btn102_Click(object sender, EventArgs e)
        {
            var newGame = new WatcherTrialForm();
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
        /// Initializes the game state.
        /// </summary>
        private void InitializeGame()
        {
            // Reset state
            _timerCount = InitialDelay;
            _questionIndex = 0;
            _listIndex = 0;
            _mistakeCount = 0;
            _isRestarting = false;
            _winTimer = 0;

            // Show all hearts
            Inima1.Visible = true;
            Inima2.Visible = true;
            Inima3.Visible = true;

            // Hide win buttons
            btn101.Visible = false;
            btn102.Visible = false;
            btn103.Visible = false;
            START.Visible = false;

            // Shuffle questions
            ShuffleQuestionOrder();

            // Position stars
            int width = axWindowsMediaPlayer1.Width;
            int height = axWindowsMediaPlayer1.Height;
            Stelute.Location = new Point(2 * width / 5, height / 2 - 120);

            // Start video and timer
            string videoPath = _resourcePath + "pasarica2.mp4";
            axWindowsMediaPlayer1.URL = videoPath;
            axWindowsMediaPlayer1.Ctlcontrols.play();
            timer.Start();
            timer1.Stop();
        }

        /// <summary>
        /// Shuffles the question order using Fisher-Yates algorithm.
        /// </summary>
        private void ShuffleQuestionOrder()
        {
            var random = new Random();
            for (int i = _questionOrder.Length; i > 1; i--)
            {
                int j = random.Next(i);
                int tmp = _questionOrder[j];
                _questionOrder[j] = _questionOrder[i - 1];
                _questionOrder[i - 1] = tmp;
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
        /// Shows the next question.
        /// </summary>
        private void ShowNextQuestion()
        {
            int qIndex = _questionOrder[_listIndex] - 1; // Convert 1-based to 0-based
            var q = _questions[qIndex];

            btnintrebare1.Text = q.Question;
            rasp1.Text = q.Ans1;
            rasp2.Text = q.Ans2;
            rasp3.Text = q.Ans3;

            Stelute.Visible = false;
            btnintrebare1.Visible = true;
            rasp1.Visible = true;
            rasp2.Visible = true;
            rasp3.Visible = true;
        }

        /// <summary>
        /// Processes an answer selection.
        /// </summary>
        private void ProcessAnswer(Button answerButton)
        {
            bool isCorrect = _correctAnswers.Contains(answerButton.Text);

            if (isCorrect)
            {
                answerButton.BackColor = Color.Green;
            }
            else
            {
                answerButton.BackColor = Color.Red;
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                Stelute.Visible = true;
                HandleWrongAnswer();
            }

            ContinueAfterAnswer();
        }

        /// <summary>
        /// Continues the game after an answer is given.
        /// </summary>
        private void ContinueAfterAnswer()
        {
            _timerCount = CorrectAnswerDelay;
            if (_isRestarting)
            {
                _timerCount = RestartDelay - 3;
                _isRestarting = false;
            }

            timer.Start();
            axWindowsMediaPlayer1.Ctlcontrols.play();
            Thread.Sleep(1000);

            HideQuestionUI();
        }

        /// <summary>
        /// Hides the question UI elements.
        /// </summary>
        private void HideQuestionUI()
        {
            btnintrebare1.Visible = false;
            rasp1.Visible = false;
            rasp2.Visible = false;
            rasp3.Visible = false;
            rasp1.BackColor = Color.Yellow;
            rasp2.BackColor = Color.Yellow;
            rasp3.BackColor = Color.Yellow;
            Stelute.Visible = false;
        }

        /// <summary>
        /// Handles a wrong answer - removes a life.
        /// </summary>
        private void HandleWrongAnswer()
        {
            _mistakeCount++;

            switch (_mistakeCount)
            {
                case 1:
                    Inima3.Visible = false;
                    break;
                case 2:
                    Inima2.Visible = false;
                    break;
                case 3:
                    Inima1.Visible = false;
                    Stelute.Visible = false;
                    RestartGame();
                    break;
            }
        }

        /// <summary>
        /// Restarts the game after losing all lives.
        /// </summary>
        private void RestartGame()
        {
            _timerCount = RestartDelay;
            _questionIndex = 0;
            _listIndex = 0;
            _mistakeCount = 0;
            _isRestarting = true;

            // Restore hearts
            Inima1.Visible = true;
            Inima2.Visible = true;
            Inima3.Visible = true;

            // Reshuffle and restart
            ShuffleQuestionOrder();

            string videoPath = _resourcePath + "pasarica2.mp4";
            axWindowsMediaPlayer1.URL = videoPath;
            axWindowsMediaPlayer1.Ctlcontrols.play();
            timer.Start();
        }

        /// <summary>
        /// Shows the victory screen.
        /// </summary>
        private void ShowVictoryScreen()
        {
            axWindowsMediaPlayer1.Ctlcontrols.stop();
            axWindowsMediaPlayer1.Visible = false;
            Inima1.Visible = false;
            Inima2.Visible = false;
            Inima3.Visible = false;
            Stelute.Visible = false;
            pasaricaEscaped.Visible = true;

            btnintrebare1.BackColor = Color.Lime;
            btnintrebare1.Visible = true;
            btnintrebare1.Text = "Congratulations! You led the enchanted bird straight into the hands of the magical helpers!";

            timer1.Start();
        }

        #endregion
    }
}
