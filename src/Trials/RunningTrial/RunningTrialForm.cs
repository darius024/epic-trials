using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RunningTrial
{
    public partial class RunningTrialForm : Form
    {
        int q = 0, p = 0, ct=0, x=0, timp=0, flash=0, g=0;
        Random r = new Random();
        Random k = new Random();
        List<int> Indexes = new List<int>(new int[] { 0, 1, 2, 3, 4, 5 });
        List<int> Indexes2 = new List<int>(new int[] { 0, 1, 2 });
        private List<string> configMovies = new List<string>();

        public RunningTrialForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;

            axWindowsMediaPlayer1.Visible = false;
            btn8.Visible = false;           
            timer1.Stop();
            timer2.Stop();
            Random();
        }

        private void btn102_Click(object sender, EventArgs e)
        {
            RunningTrialForm f = new RunningTrialForm();
            this.Close();
            f.Show();
        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }

        private void btn103_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timp++;
            if (timp == 2)
            {
                axWindowsMediaPlayer1.Visible = true;
                btn1.Visible = false;
                btn2.Visible = false;
                btn3.Visible = false;
                btn4.Visible = false;
                btn5.Visible = false;
                btn6.Visible = false;
                btn7.Visible = false;
                btn8.Visible = false;
                btn_Text.Visible = false;
                PlayVideo();
            }
            if (timp == 4 && x == 5)
            {
                timer1.Stop();
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                btn101.Visible = true;
                btn102.Visible = true;
                btn103.Visible = true;
            }
            else
            {
                if (timp == 5 && x < 5)
                {
                    timer1.Stop();
                    axWindowsMediaPlayer1.Ctlcontrols.stop();
                    axWindowsMediaPlayer1.Visible = false;
                    Random();
                }
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            flash++;
            if(ct == 1)
            {
                if(flash < 11)
                {
                    if(flash % 2 == 0)
                    {
                        btn2.BackColor = Color.LightGreen;
                    }
                    else
                    {
                        btn2.BackColor = Color.PaleGoldenrod;
                    }
                }
                else
                {
                    timer2.Stop();
                    g = 0;
                    timp = 0;
                    timer1.Start();
                }
            }
            else
            {
                if(ct == 2)
                {
                    if (flash < 11)
                    {
                        if (flash % 2 == 0)
                        {
                            btn2.BackColor = Color.Red;
                        }
                        else
                        {
                            btn2.BackColor = Color.PaleGoldenrod;
                        }
                    }
                    else
                    {
                        timer2.Stop();
                        g = 0;
                        btn8.Visible = true;
                    }
                }
                else
                {
                    if (ct == 3)
                    {
                        if (flash < 11)
                        {
                            if (flash % 2 == 0)
                            {
                                btn3.BackColor = Color.LightGreen;
                            }
                            else
                            {
                                btn3.BackColor = Color.Aqua;
                            }
                        }
                        else
                        {
                            timer2.Stop();
                            g = 0;
                            timp = 0;
                            timer1.Start();
                        }
                    }
                    else
                    {
                        if (ct == 4)
                        {
                            if (flash < 11)
                            {
                                if (flash % 2 == 0)
                                {
                                    btn3.BackColor = Color.Red;
                                }
                                else
                                {
                                    btn3.BackColor = Color.Aqua;
                                }
                            }
                            else
                            {
                                timer2.Stop();
                                g = 0;
                                btn8.Visible = true;
                            }
                        }
                        else
                        {
                            if (ct == 5)
                            {
                                if (flash < 11)
                                {
                                    if (flash % 2 == 0)
                                    {
                                        btn4.BackColor = Color.LightGreen;
                                    }
                                    else
                                    {
                                        btn4.BackColor = Color.Pink;
                                    }
                                }
                                else
                                {
                                    timer2.Stop();
                                    g = 0;
                                    timp = 0;
                                    timer1.Start();
                                }
                            }
                            else
                            {
                                if (ct == 6)
                                {
                                    if (flash < 11)
                                    {
                                        if (flash % 2 == 0)
                                        {
                                            btn4.BackColor = Color.Red;
                                        }
                                        else
                                        {
                                            btn4.BackColor = Color.Pink;
                                        }
                                    }
                                    else
                                    {
                                        timer2.Stop();
                                        g = 0;
                                        btn8.Visible = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void Random()
        {
            int j, t;
            btn2.Enabled = true;
            btn3.Enabled = true;
            btn4.Enabled = true;
            btn2.BackColor = Color.PaleGoldenrod;
            btn3.BackColor = Color.Aqua;
            btn4.BackColor = Color.Pink;
            btn1.Visible = true;
            btn2.Visible = true;
            btn3.Visible = true;
            btn4.Visible = true;
            btn5.Visible = true;
            btn6.Visible = true;
            btn7.Visible = true;
            btn8.Visible = false;
            btn_Text.Visible = true;
            Indexes.Remove(j = Indexes[r.Next(0, Indexes.Count)]);
            if (j==0)
            {
                btn1.Text = "Synonyms for \"brave\" are:";
                q = 1;
                t = Indexes2[k.Next(0, Indexes2.Count)];
                if(t==0)
                {
                    btn2.Text = "valiant, bold";
                    btn3.Text = "happy, proud";
                    btn4.Text = "fearful, daring";
                    p = 1;
                }
                else
                {
                    if(t==1)
                    {
                        btn2.Text = "happy, proud";
                        btn3.Text = "fearful, daring";
                        btn4.Text = "valiant, bold";
                        p = 2;
                    }
                    else

                    {
                        if(t==2)
                        {
                            btn2.Text = "fearful, daring";
                            btn3.Text = "valiant, bold";
                            btn4.Text = "happy, proud";
                            p = 3;
                        }
                    }
                }
            }
            else
            {
                if(j==1)
                {
                    btn1.Text = "Synonyms for \"road\" are:";
                    q = 2;
                    t = Indexes2[k.Next(0, Indexes2.Count)];
                    if (t == 0)
                    {
                        btn2.Text = "field, hill";
                        btn3.Text = "adventure, trek";
                        btn4.Text = "path, way";
                        p = 1;
                    }
                    else
                    {
                        if (t == 1)
                        {
                            btn2.Text = "adventure, trek";
                            btn3.Text = "path, way";
                            btn4.Text = "field, hill";
                            p = 2;
                        }
                        else

                        {
                            if (t == 2)
                            {
                                btn2.Text = "path, way";
                                btn3.Text = "adventure, trek";
                                btn4.Text = "happy, proud";
                                p = 3;
                            }
                        }
                    }
                }
                else
                {
                    if(j==2)
                    {
                        btn1.Text = "Synonyms for \"forest\" are:";
                        q = 3;
                        t = Indexes2[k.Next(0, Indexes2.Count)];
                        if (t == 0)
                        {
                            btn2.Text = "mountain, tree";
                            btn3.Text = "woodland, forest";
                            btn4.Text = "leaf, plant";
                            p = 1;
                        }
                        else
                        {
                            if (t == 1)
                            {
                                btn2.Text = "woodland, forest";
                                btn3.Text = "leaf, plant";
                                btn4.Text = "mountain, tree";
                                p = 2;
                            }
                            else

                            {
                                if (t == 2)
                                {
                                    btn2.Text = "leaf, plant";
                                    btn3.Text = "mountain, tree";
                                    btn4.Text = "woodland, forest";
                                    p = 3;
                                }
                            }
                        }
                    }
                    else
                    {
                        if(j==3)
                        {
                            btn1.Text = "Antonyms for \"young\" are:";
                            q = 4;
                            t = Indexes2[k.Next(0, Indexes2.Count)];
                            if (t == 0)
                            {
                                btn2.Text = "calm, bored";
                                btn3.Text = "old woman, old man";
                                btn4.Text = "old, elderly";
                                p = 1;
                            }
                            else
                            {
                                if (t == 1)
                                {
                                    btn2.Text = "old, elderly";
                                    btn3.Text = "calm, bored";
                                    btn4.Text = "old woman, old man";
                                    p = 2;
                                }
                                else

                                {
                                    if (t == 2)
                                    {
                                        btn2.Text = "old woman, old man";
                                        btn3.Text = "old, elderly";
                                        btn4.Text = "calm, bored";
                                        p = 3;
                                    }
                                }
                            }
                        }
                        else
                        {
                            if(j==4)
                            {
                                btn1.Text = "Antonyms for \"poor\" are:";
                                q = 5;
                                t = Indexes2[k.Next(0, Indexes2.Count)];
                                if (t == 0)
                                {
                                    btn2.Text = "happy, well-off";
                                    btn3.Text = "rich, wealthy";
                                    btn4.Text = "popular, smart";
                                    p = 1;
                                }
                                else
                                {
                                    if (t == 1)
                                    {
                                        btn2.Text = "popular, smart";
                                        btn3.Text = "happy, well-off";
                                        btn4.Text = "rich, wealthy";
                                        p = 2;
                                    }
                                    else

                                    {
                                        if (t == 2)
                                        {
                                            btn2.Text = "rich, wealthy";
                                            btn3.Text = "popular, smart";
                                            btn4.Text = "happy, well-off";
                                            p = 3;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if(j==5)
                                {
                                    btn1.Text = "Antonyms for \"slave\" are:";
                                    q = 6;
                                    t = Indexes2[k.Next(0, Indexes2.Count)];
                                    if (t == 0)
                                    {
                                        btn2.Text = "master, free person";
                                        btn3.Text = "parent, emperor";
                                        btn4.Text = "freedom, excited";
                                        p = 1;
                                    }
                                    else
                                    {
                                        if (t == 1)
                                        {
                                            btn2.Text = "parent, emperor";
                                            btn3.Text = "freedom, excited";
                                            btn4.Text = "master, free person";
                                            p = 2;
                                        }
                                        else

                                        {
                                            if (t == 2)
                                            {
                                                btn2.Text = "freedom, excited";
                                                btn3.Text = "master, free person";
                                                btn4.Text = "parent, emperor";
                                                p = 3;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void ButtonClicked(object sender, EventArgs e)
        {
            var senderObject = (Button)sender;
            btn8.Visible = false;
            if (btn2.BackColor != Color.LightGreen && btn3.BackColor != Color.LightGreen && btn4.BackColor != Color.LightGreen && g==0)
            {
                g = -1;
                if (senderObject == btn2)
                {
                    if ((q == 1 && p == 1) || (q == 2 && p == 3) || (q == 3 && p == 2) || (q == 4 && p == 2) || (q == 5 && p == 3) || (q == 6 && p == 1))
                    {
                        ct = 1;
                        flash = 0;
                        timer2.Start();
                    }
                    else
                    {
                        ct = 2;
                        flash = 0;
                        timer2.Start();

                    }
                }
                else
                {
                    if (senderObject == btn3)
                    {
                        if ((q == 1 && p == 3) || (q == 2 && p == 2) || (q == 3 && p == 1) || (q == 4 && p == 3) || (q == 5 && p == 1) || (q == 6 && p == 3))
                        {
                            ct = 3;
                            flash = 0;
                            timer2.Start();
                        }
                        else
                        {
                            ct = 4;
                            flash = 0;
                            timer2.Start();

                        }
                    }
                    else
                    {
                        if (senderObject == btn4)
                        {
                            if ((q == 1 && p == 2) || (q == 2 && p == 1) || (q == 3 && p == 3) || (q == 4 && p == 1) || (q == 5 && p == 2) || (q == 6 && p == 2))
                            {
                                ct = 5;
                                flash = 0;
                                timer2.Start();
                            }
                            else
                            {
                                ct = 6;
                                flash = 0;
                                timer2.Start();

                            }
                        }
                    }
                }
            }
        }

        private void PlayVideo()
        {
            string cale;
            if (x == 0)
            {
                cale = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Video\\Alerg1.mp4";
            }
            else
            {
                if (x == 1)
                {
                    cale = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Video\\Alerg2.mp4";
                }
                else
                {
                    if (x == 2)
                    {
                        cale = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Video\\Alerg3.mp4";
                    }
                    else
                    {
                        if (x == 3)
                        {
                            cale = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Video\\Alerg4.mp4";
                        }
                        else
                        {
                            if (x == 4)
                            {
                                cale = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Video\\Alerg5.mp4";
                            }
                            else
                            {
                                cale = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Video\\Alerg6.mp4";
                            }
                        }
                    }
                }
            }
            axWindowsMediaPlayer1.URL = cale;
            axWindowsMediaPlayer1.Ctlcontrols.play();
            x++;
        }
    }
}
