// =============================================================================
// The Island Trial - Dialogue Choices
// =============================================================================
// In this trial, players interact with a character through dialogue choices.
// The story branches based on player selections, leading to different
// conversation paths. This represents Harap-Alb's encounter on the island.
// =============================================================================

using System;
using System.IO;
using System.Windows.Forms;

namespace IslandTrial
{
    /// <summary>
    /// Island Trial form - an interactive dialogue game.
    /// Players choose dialogue options to progress through the story.
    /// </summary>
    public partial class IslandTrialForm : Form
    {
        #region Constants

        /// <summary>Video playback duration for intro (in timer ticks).</summary>
        private const int IntroDuration = 4;

        /// <summary>Video playback duration for outro (in timer ticks).</summary>
        private const int OutroDuration = 7;

        /// <summary>Delay between dialogue transitions (in timer ticks).</summary>
        private const int DialogueDelay = 7;

        #endregion

        #region Private Fields

        /// <summary>Current dialogue choice count (1-3).</summary>
        private int _choiceCount;

        /// <summary>Current story branch path.</summary>
        private int _storyBranch;

        /// <summary>Timer counter for video playback.</summary>
        private int _videoTimer;

        /// <summary>Timer counter for dialogue transitions.</summary>
        private int _dialogueTimer;

        /// <summary>Path to the currently playing video.</summary>
        private string _currentVideoPath;

        /// <summary>Base path for video resources.</summary>
        private readonly string _videoBasePath;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes the Island Trial form.
        /// </summary>
        public IslandTrialForm()
        {
            InitializeComponent();
            _videoBasePath = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Video\\";
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles form load - starts the intro video.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;

            // Reset state
            _choiceCount = 0;
            _storyBranch = 0;
            _videoTimer = 0;

            // Hide dialogue buttons
            HideAllButtons();

            // Start intro video
            _currentVideoPath = _videoBasePath + "Baba1.mp4";
            axWindowsMediaPlayer1.Visible = true;
            axWindowsMediaPlayer1.URL = _currentVideoPath;
            timer2.Start();
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        /// <summary>
        /// Handles Play Again button click.
        /// </summary>
        private void btn102_Click(object sender, EventArgs e)
        {
            var newGame = new IslandTrialForm();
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
        /// Handles text panel click - dismisses it.
        /// </summary>
        private void btn_text_Click(object sender, EventArgs e)
        {
            btn_text.Visible = false;
        }

        /// <summary>
        /// Timer for video playback tracking.
        /// </summary>
        private void timer2_Tick(object sender, EventArgs e)
        {
            _videoTimer++;

            bool isIntroVideo = _currentVideoPath.EndsWith("Baba1.mp4");

            if (isIntroVideo && _videoTimer == IntroDuration)
            {
                // Intro video complete - show first dialogue
                axWindowsMediaPlayer1.Ctlcontrols.stop();
                timer2.Stop();
                axWindowsMediaPlayer1.Visible = false;
                ShowFirstDialogue();
            }
            else if (!isIntroVideo && _videoTimer == OutroDuration)
            {
                // Outro video complete - show win screen
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                ShowWinScreen();
            }
        }

        /// <summary>
        /// Timer for dialogue transition delays.
        /// </summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            _dialogueTimer++;

            if (_dialogueTimer == DialogueDelay)
            {
                timer1.Stop();
                ProcessDialogueState();
            }
        }

        /// <summary>
        /// Handles click on any dialogue button.
        /// </summary>
        private void ButtonClicked(object sender, EventArgs e)
        {
            var clickedButton = (Button)sender;
            _choiceCount++;
            ProcessChoice(clickedButton);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Shows the first dialogue options.
        /// </summary>
        private void ShowFirstDialogue()
        {
            this.BackgroundImage = Properties.Resources.Baba11;
            btn1.Text = "Why have you come to me, prince's son?";
            btn2.Text = "I know what brings you to these lands, bright young prince.";
            btn1.Visible = true;
            btn2.Visible = true;
        }

        /// <summary>
        /// Processes a dialogue choice and updates the story state.
        /// </summary>
        private void ProcessChoice(Button clickedButton)
        {
            if (_choiceCount == 1)
            {
                ProcessFirstChoice(clickedButton);
            }
            else if (_choiceCount == 2)
            {
                ProcessSecondChoice(clickedButton);
            }
            else if (_choiceCount == 3)
            {
                ProcessThirdChoice(clickedButton);
            }
        }

        /// <summary>
        /// Processes the first dialogue choice.
        /// </summary>
        private void ProcessFirstChoice(Button clickedButton)
        {
            HideAllButtons();
            _dialogueTimer = 0;

            if (clickedButton == btn1)
            {
                _storyBranch = 1;
                this.BackgroundImage = Properties.Resources.Baba_1;
            }
            else
            {
                _storyBranch = 2;
                this.BackgroundImage = Properties.Resources.Baba_2;
            }

            timer1.Start();
        }

        /// <summary>
        /// Processes the second dialogue choice.
        /// </summary>
        private void ProcessSecondChoice(Button clickedButton)
        {
            HideAllButtons();
            _dialogueTimer = 0;

            if (clickedButton == btn3)
            {
                if (_storyBranch == 1)
                {
                    this.BackgroundImage = Properties.Resources.Baba_3;
                    _storyBranch = 3;
                }
                else
                {
                    this.BackgroundImage = Properties.Resources.Baba_5;
                    _storyBranch = 4;
                }
            }
            else
            {
                if (_storyBranch == 1)
                {
                    this.BackgroundImage = Properties.Resources.Baba_4;
                    _storyBranch = 5;
                }
                else
                {
                    this.BackgroundImage = Properties.Resources.Baba_6;
                    _storyBranch = 6;
                }
            }

            timer1.Start();
        }

        /// <summary>
        /// Processes the third dialogue choice.
        /// </summary>
        private void ProcessThirdChoice(Button clickedButton)
        {
            HideAllButtons();
            _dialogueTimer = 0;

            // Select background based on story branch and choice
            var backgrounds = clickedButton == btn1
                ? new[] { null, null, null, Properties.Resources.Baba_7, Properties.Resources.Baba_9, 
                          Properties.Resources.Baba_11, Properties.Resources.Baba_13 }
                : new[] { null, null, null, Properties.Resources.Baba_8, Properties.Resources.Baba_10, 
                          Properties.Resources.Baba_12, Properties.Resources.Baba_14 };

            if (_storyBranch >= 3 && _storyBranch <= 6)
            {
                this.BackgroundImage = backgrounds[_storyBranch];
            }

            _storyBranch = 7;
            timer1.Start();
        }

        /// <summary>
        /// Processes the current dialogue state based on story branch.
        /// </summary>
        private void ProcessDialogueState()
        {
            switch (_storyBranch)
            {
                case 1:
                case 2:
                    ShowSecondDialogue();
                    break;
                case 3:
                case 4:
                case 5:
                case 6:
                    ShowThirdDialogue();
                    break;
                case 7:
                    ShowTransitionImage();
                    break;
                case 8:
                    PlayOutroVideo();
                    break;
            }
        }

        /// <summary>
        /// Shows the second set of dialogue options.
        /// </summary>
        private void ShowSecondDialogue()
        {
            this.BackgroundImage = Properties.Resources.Baba22;

            if (_storyBranch == 1)
            {
                btn3.Text = "I've come to ask for your help, for I'm in great danger...";
                btn4.Text = "My horse brought me here to seek your counsel on my journey.";
            }
            else
            {
                btn3.Text = "Then you must also know how you can help me.";
                btn4.Text = "My horse led me here so I could find help.";
            }

            btn3.Visible = true;
            btn4.Visible = true;
        }

        /// <summary>
        /// Shows the third set of dialogue options.
        /// </summary>
        private void ShowThirdDialogue()
        {
            this.BackgroundImage = Properties.Resources.Baba11;

            var dialogues = new[]
            {
                (null, null), (null, null), (null, null),
                ("You've come to the right place. I know exactly how to help you.",
                 "Do not worry; here you will find the guidance you need."),
                ("Your horse knows what it's doing. I will support you throughout your journey.",
                 "You did well to come. I will be the one to light your path."),
                ("I know the secrets of this world and its perilous roads. Fear nothing.",
                 "Leave your troubles with me. I will find a path to victory."),
                ("You've arrived where you must. I know how dangerous these trials can be.",
                 "I will help you and walk beside you on your journey. You did well to come.")
            };

            if (_storyBranch >= 3 && _storyBranch <= 6)
            {
                btn1.Text = dialogues[_storyBranch].Item1;
                btn2.Text = dialogues[_storyBranch].Item2;
            }

            btn1.Visible = true;
            btn2.Visible = true;
        }

        /// <summary>
        /// Shows the transition image before the outro.
        /// </summary>
        private void ShowTransitionImage()
        {
            this.BackgroundImage = Properties.Resources.Baba_15;
            _storyBranch = 8;
            _dialogueTimer = 0;
            timer1.Start();
        }

        /// <summary>
        /// Plays the outro video.
        /// </summary>
        private void PlayOutroVideo()
        {
            axWindowsMediaPlayer1.Visible = true;
            _videoTimer = 0;
            _currentVideoPath = _videoBasePath + "Baba2.mp4";
            axWindowsMediaPlayer1.URL = _currentVideoPath;
            timer2.Start();
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        /// <summary>
        /// Hides all dialogue buttons.
        /// </summary>
        private void HideAllButtons()
        {
            btn1.Visible = false;
            btn2.Visible = false;
            btn3.Visible = false;
            btn4.Visible = false;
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

        #endregion
    }
}
