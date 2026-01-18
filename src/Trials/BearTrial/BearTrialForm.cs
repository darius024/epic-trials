// =============================================================================
// The Bear Trial - Math Game
// =============================================================================
// In this trial, players answer math questions while Harap-Alb collects
// lettuces in a garden guarded by a bear. Correct answers earn lettuces,
// while wrong answers anger the bear.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace BearTrial
{
    /// <summary>
    /// Bear Trial form - a math quiz game.
    /// Players solve math problems to help Harap-Alb collect lettuces.
    /// </summary>
    public partial class BearTrialForm : Form
    {
        #region Constants

        /// <summary>Total number of questions in the game.</summary>
        private const int TotalQuestions = 6;

        /// <summary>Timer delay between questions (in ticks).</summary>
        private const int QuestionDelay = 8;

        /// <summary>Initial timer delay (in ticks).</summary>
        private const int InitialDelay = 2;

        #endregion

        #region Private Fields

        /// <summary>Timer counter for transitions.</summary>
        private int _timerCount;

        /// <summary>Number of lettuces collected (correct answers).</summary>
        private int _lettuceCount;

        /// <summary>Current question index.</summary>
        private int _questionIndex;

        /// <summary>Index into the shuffled question list.</summary>
        private int _listIndex;

        /// <summary>UI scaling ratios.</summary>
        private double _widthRatio;
        private double _heightRatio;

        /// <summary>All correct answers for validation.</summary>
        private readonly HashSet<string> _correctAnswers;

        /// <summary>Shuffled order of question indices.</summary>
        private int[] _questionOrder;

        /// <summary>Base path for video resources.</summary>
        private readonly string _resourcePath;

        /// <summary>
        /// Math questions: each contains (question text, answer1, answer2, answer3).
        /// The correct answer is always in _correctAnswers.
        /// </summary>
        private readonly (string Question, string Ans1, string Ans2, string Ans3)[] _questions;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes the Bear Trial form.
        /// </summary>
        public BearTrialForm()
        {
            InitializeComponent();

            _resourcePath = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Resources\\";

            // Define all math questions
            _questions = new[]
            {
                ("19*6=", "109", "114", "123"),      // Answer: 114
                ("8*16=", "128", "126", "148"),      // Answer: 128
                ("7*34=", "256", "224", "238"),      // Answer: 238
                ("5*23=", "115", "110", "125"),      // Answer: 115
                ("11*24=", "268", "251", "264"),     // Answer: 264
                ("133+49=", "172", "182", "183"),    // Answer: 182
                ("67+41=", "108", "111", "106"),     // Answer: 108
                ("46+98=", "134", "144", "128"),     // Answer: 144
                ("112+35=", "153", "147", "157"),    // Answer: 147
                ("238+162=", "400", "300", "390"),   // Answer: 400
                ("298-142=", "156", "146", "154"),   // Answer: 156
                ("341-177=", "153", "264", "164"),   // Answer: 164
                ("129-53=", "61", "76", "94"),       // Answer: 76
                ("212-54=", "158", "136", "163"),    // Answer: 158
                ("175-116=", "51", "59", "45"),      // Answer: 59
                ("152/8=", "21", "14", "19"),        // Answer: 19
                ("256/16=", "16", "11", "14"),       // Answer: 16
                ("198/11=", "17", "18", "21"),       // Answer: 18
                ("219/3=", "63", "73", "81"),        // Answer: 73
                ("92/4=", "14", "28", "23")          // Answer: 23
            };

            // Set of all correct answers for quick lookup
            _correctAnswers = new HashSet<string>
            {
                "114", "128", "238", "115", "264", "182", "108", "144", "147", "400",
                "156", "164", "76", "158", "59", "19", "16", "18", "73", "23"
            };

            // Initialize question order (will be shuffled on start)
            _questionOrder = Enumerable.Range(0, _questions.Length).ToArray();
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles form load - plays intro video.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;

            string videoPath = _resourcePath + "Cadru_gradina.mp4";
            axWindowsMediaPlayer1.URL = videoPath;
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        /// <summary>
        /// Handles Start button click - begins the game.
        /// </summary>
        private void Start1_Click(object sender, EventArgs e)
        {
            Start1.Enabled = false;
            Imagine.Visible = true;
            axWindowsMediaPlayer1.Visible = false;

            // Initialize game state
            _timerCount = InitialDelay;
            _questionIndex = 0;
            _listIndex = 0;
            _lettuceCount = 0;

            // Shuffle questions
            ShuffleQuestions();

            // Calculate UI scaling
            _widthRatio = (double)rasp1.Width / Imagine.Width;
            _heightRatio = (double)rasp1.Height / Imagine.Height;

            timer.Start();
        }

        /// <summary>
        /// Timer tick for question transitions.
        /// </summary>
        private void timer_Tick(object sender, EventArgs e)
        {
            _timerCount--;

            if (_timerCount == 0)
            {
                timer.Stop();
                axWindowsMediaPlayer1.Visible = false;

                if (_questionIndex == TotalQuestions)
                {
                    ShowWinScreen();
                }
                else
                {
                    ShowNextQuestion();
                }
            }
        }

        /// <summary>
        /// Handles click on answer button 1.
        /// </summary>
        private void rasp1_Click(object sender, EventArgs e)
        {
            ProcessAnswer(rasp1, "Salata_mijloc.mp4");
        }

        /// <summary>
        /// Handles click on answer button 2.
        /// </summary>
        private void rasp2_Click(object sender, EventArgs e)
        {
            ProcessAnswer(rasp2, "Salata_stanga.mp4");
        }

        /// <summary>
        /// Handles click on answer button 3.
        /// </summary>
        private void rasp3_Click(object sender, EventArgs e)
        {
            ProcessAnswer(rasp3, "Salata_dreapta.mp4");
        }

        /// <summary>
        /// Handles form size change - rescales UI elements.
        /// </summary>
        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            int width = Imagine.Width;
            int height = Imagine.Height;
            int left = Imagine.Left;
            int top = Imagine.Top;

            // Rescale answer buttons
            rasp1.Width = (int)(_widthRatio * width);
            rasp2.Width = (int)(_widthRatio * width);
            rasp3.Width = (int)(_widthRatio * width);
            rasp1.Height = (int)(_heightRatio * height);
            rasp2.Height = (int)(_heightRatio * height);
            rasp3.Height = (int)(_heightRatio * height);

            // Reposition answer buttons
            rasp1.Location = new Point(left + 2 * width / 12, top + 2 * height / 5 + rasp1.Height);
            rasp2.Location = new Point(left + width / 12, top + 2 * height / 5);
            rasp3.Location = new Point(left + 3 * width / 12, top + 2 * height / 5);
        }

        /// <summary>
        /// Handles Play Again button click.
        /// </summary>
        private void btn102_Click(object sender, EventArgs e)
        {
            var newGame = new BearTrialForm();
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
        /// Shuffles the question order using Fisher-Yates algorithm.
        /// </summary>
        private void ShuffleQuestions()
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
            for (int i = array.Length; i > 1; i--)
            {
                int j = random.Next(i);
                T tmp = array[j];
                array[j] = array[i - 1];
                array[i - 1] = tmp;
            }
            return array;
        }

        /// <summary>
        /// Displays the next math question.
        /// </summary>
        private void ShowNextQuestion()
        {
            int questionIdx = _questionOrder[_listIndex];
            var q = _questions[questionIdx];

            btnintrebare1.Text = q.Question;
            rasp1.Text = q.Ans1;
            rasp2.Text = q.Ans2;
            rasp3.Text = q.Ans3;

            Imagine.Visible = true;
            btnintrebare1.Visible = true;
            rasp1.Visible = true;
            rasp2.Visible = true;
            rasp3.Visible = true;

            _questionIndex++;
            _listIndex++;
        }

        /// <summary>
        /// Processes an answer selection.
        /// </summary>
        private void ProcessAnswer(Button answerButton, string correctVideo)
        {
            bool isCorrect = _correctAnswers.Contains(answerButton.Text);
            string videoPath;

            if (isCorrect)
            {
                answerButton.BackgroundImage = Properties.Resources.Salata_mai_verde;
                videoPath = _resourcePath + correctVideo;
                _lettuceCount++;
            }
            else
            {
                answerButton.BackgroundImage = Properties.Resources.Salata_rosie;
                videoPath = _resourcePath + "Urs_gresit.mp4";
            }

            // Play feedback video
            axWindowsMediaPlayer1.URL = videoPath;
            axWindowsMediaPlayer1.Visible = true;
            Imagine.Visible = false;
            axWindowsMediaPlayer1.Ctlcontrols.play();

            // Start transition timer
            _timerCount = QuestionDelay;
            timer.Start();
            Thread.Sleep(1000);

            // Reset button appearances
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
            rasp1.BackgroundImage = Properties.Resources.Salata_verde;
            rasp2.BackgroundImage = Properties.Resources.Salata_verde;
            rasp3.BackgroundImage = Properties.Resources.Salata_verde;
        }

        /// <summary>
        /// Shows the win screen with final score.
        /// </summary>
        private void ShowWinScreen()
        {
            Imagine.Visible = true;
            btnintrebare1.Text = $"Well done! You collected {_lettuceCount} lettuces. Harap-Alb will return home happy.";
            btnintrebare1.Visible = true;
            btn101.Visible = true;
            btn102.Visible = true;
            btn103.Visible = true;
            btn102.BringToFront();
            btn103.BringToFront();
        }

        #endregion
    }
}
