using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Timers;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaldManTrial
{
    public partial class BaldManTrialForm : Form
    {
        int ct = 11, ctn=0;
        int m=3, s=0;
        int k;
        public BaldManTrialForm()
        {
            InitializeComponent();
            timer1.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = 0;
            this.Top = 0;
            this.Width = Screen.PrimaryScreen.Bounds.Width;
            this.Height = Screen.PrimaryScreen.Bounds.Height;
            btn1.Visible = false;
            Random r = new Random();
            List<int> Indexes = new List<int>(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25 });
            k = Indexes[r.Next(0, Indexes.Count)];
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ct++;
            if (ct % 100 == 0)
            {
                pictureBox1.Visible = true;
            }
            else
            {
                if (ct % 100 == 1)
                {
                    pictureBox1.Visible = false;
                }
                else
                {
                    if (ct % 100 == 2)
                    {
                        pictureBox1.Visible = true;
                    }
                    else
                    {
                        if (ct % 100 == 3)
                        {
                            pictureBox1.Visible = false;
                        }
                        else
                        {
                            if (ct % 100 == 4)
                            {
                                pictureBox1.Visible = true;
                            }
                            else
                            {
                                if (ct % 100 == 5)
                                {
                                    pictureBox1.Visible = false;
                                }
                                else
                                {
                                    if (ct % 100 == 6)
                                    {
                                        pictureBox1.Visible = false;
                                    }
                                    else
                                    {
                                        if (ct % 100 == 7)
                                        {
                                            pictureBox1.Visible = true;
                                        }
                                        else
                                        {
                                            if (ct % 100 == 8)
                                            {
                                                pictureBox1.Visible = false;
                                            }
                                            else
                                            {
                                                if (ct % 100 == 9)
                                                {
                                                    pictureBox1.Visible = true;
                                                }
                                                else
                                                {
                                                    if (ct % 100 == 10)
                                                    {
                                                        pictureBox1.Visible = false;
                                                    }
                                                    else
                                                    {
                                                        if (ct % 100 == 11)
                                                        {
                                                            pictureBox1.Visible = true;
                                                        }
                                                        else
                                                        {
                                                            pictureBox1.Visible = false;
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
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if(k<100)
            {
                if (k == 0 && e.KeyCode == Keys.A)
                {
                    btn1.Text = "You win!";
                    btn1.ForeColor = Color.GreenYellow;
                    btn1.Visible = true;
                    pictureBox1.Visible = false;
                    timer1.Stop();
                    timer2.Stop();
                    timer3.Start();
                }
                else
                {
                    if (k == 1 && e.KeyCode == Keys.B)
                    {
                        btn1.Text = "You win!";
                        btn1.ForeColor = Color.GreenYellow;
                        btn1.Visible = true;
                        pictureBox1.Visible = false;
                        timer1.Stop();
                        timer2.Stop();
                        timer3.Start();
                    }
                    else
                    {
                        if (k == 2 && e.KeyCode == Keys.C)
                        {
                            btn1.Text = "You win!";
                            btn1.ForeColor = Color.GreenYellow;
                            btn1.Visible = true;
                            pictureBox1.Visible = false;
                            timer1.Stop();
                            timer2.Stop();
                            timer3.Start();
                        }
                        else
                        {
                            if (k == 3 && e.KeyCode == Keys.D)
                            {
                                btn1.Text = "You win!";
                                btn1.ForeColor = Color.GreenYellow;
                                btn1.Visible = true;
                                pictureBox1.Visible = false;
                                timer1.Stop();
                                timer2.Stop();
                                timer3.Start();
                            }
                            else
                            {
                                if (k == 4 && e.KeyCode == Keys.E)
                                {
                                    btn1.Text = "You win!";
                                    btn1.ForeColor = Color.GreenYellow;
                                    btn1.Visible = true;
                                    pictureBox1.Visible = false;
                                    timer1.Stop();
                                    timer2.Stop();
                                    timer3.Start();
                                }
                                else
                                {
                                    if (k == 5 && e.KeyCode == Keys.F)
                                    {
                                        btn1.Text = "You win!";
                                        btn1.ForeColor = Color.GreenYellow;
                                        btn1.Visible = true;
                                        pictureBox1.Visible = false;
                                        timer1.Stop();
                                        timer2.Stop();
                                        timer3.Start();
                                    }
                                    else
                                    {
                                        if (k == 6 && e.KeyCode == Keys.G)
                                        {
                                            btn1.Text = "You win!";
                                            btn1.ForeColor = Color.GreenYellow;
                                            btn1.Visible = true;
                                            pictureBox1.Visible = false;
                                            timer1.Stop();
                                            timer2.Stop();
                                            timer3.Start();
                                        }
                                        else
                                        {
                                            if (k == 7 && e.KeyCode == Keys.H)
                                            {
                                                btn1.Text = "You win!";
                                                btn1.ForeColor = Color.GreenYellow;
                                                btn1.Visible = true;
                                                pictureBox1.Visible = false;
                                                timer1.Stop();
                                                timer2.Stop();
                                                timer3.Start();
                                            }
                                            else
                                            {
                                                if (k == 8 && e.KeyCode == Keys.I)
                                                {
                                                    btn1.Text = "You win!";
                                                    btn1.ForeColor = Color.GreenYellow;
                                                    btn1.Visible = true;
                                                    pictureBox1.Visible = false;
                                                    timer1.Stop();
                                                    timer2.Stop();
                                                    timer3.Start();
                                                }
                                                else
                                                {
                                                    if (k == 9 && e.KeyCode == Keys.J)
                                                    {
                                                        btn1.Text = "You win!";
                                                        btn1.ForeColor = Color.GreenYellow;
                                                        btn1.Visible = true;
                                                        pictureBox1.Visible = false;
                                                        timer1.Stop();
                                                        timer2.Stop();
                                                        timer3.Start();
                                                    }
                                                    else
                                                    {
                                                        if (k == 10 && e.KeyCode == Keys.K)
                                                        {
                                                            btn1.Text = "You win!";
                                                            btn1.ForeColor = Color.GreenYellow;
                                                            btn1.Visible = true;
                                                            pictureBox1.Visible = false;
                                                            timer1.Stop();
                                                            timer2.Stop();
                                                            timer3.Start();
                                                        }
                                                        else
                                                        {
                                                            if (k == 11 && e.KeyCode == Keys.L)
                                                            {
                                                                btn1.Text = "You win!";
                                                                btn1.ForeColor = Color.GreenYellow;
                                                                btn1.Visible = true;
                                                                pictureBox1.Visible = false;
                                                                timer1.Stop();
                                                                timer2.Stop();
                                                                timer3.Start();
                                                            }
                                                            else
                                                            {
                                                                if (k == 12 && e.KeyCode == Keys.M)
                                                                {
                                                                    btn1.Text = "You win!";
                                                                    btn1.ForeColor = Color.GreenYellow;
                                                                    btn1.Visible = true;
                                                                    pictureBox1.Visible = false;
                                                                    timer1.Stop();
                                                                    timer2.Stop();
                                                                    timer3.Start();
                                                                }
                                                                else
                                                                {
                                                                    if (k == 13 && e.KeyCode == Keys.N)
                                                                    {
                                                                        btn1.Text = "You win!";
                                                                        btn1.ForeColor = Color.GreenYellow;
                                                                        btn1.Visible = true;
                                                                        pictureBox1.Visible = false;
                                                                        timer1.Stop();
                                                                        timer2.Stop();
                                                                        timer3.Start();
                                                                    }
                                                                    else
                                                                    {
                                                                        if (k == 14 && e.KeyCode == Keys.O)
                                                                        {
                                                                            btn1.Text = "You win!";
                                                                            btn1.ForeColor = Color.GreenYellow;
                                                                            btn1.Visible = true;
                                                                            pictureBox1.Visible = false;
                                                                            timer1.Stop();
                                                                            timer2.Stop();
                                                                            timer3.Start();
                                                                        }
                                                                        else
                                                                        {
                                                                            if (k == 15 && e.KeyCode == Keys.P)
                                                                            {
                                                                                btn1.Text = "You win!";
                                                                                btn1.ForeColor = Color.GreenYellow;
                                                                                btn1.Visible = true;
                                                                                pictureBox1.Visible = false;
                                                                                timer1.Stop();
                                                                                timer2.Stop();
                                                                                timer3.Start();
                                                                            }
                                                                            else
                                                                            {
                                                                                if (k == 16 && e.KeyCode == Keys.Q)
                                                                                {
                                                                                    btn1.Text = "You win!";
                                                                                    btn1.ForeColor = Color.GreenYellow;
                                                                                    btn1.Visible = true;
                                                                                    pictureBox1.Visible = false;
                                                                                    timer1.Stop();
                                                                                    timer2.Stop();
                                                                                    timer3.Start();
                                                                                }
                                                                                else
                                                                                {
                                                                                    if (k == 17 && e.KeyCode == Keys.R)
                                                                                    {
                                                                                        btn1.Text = "You win!";
                                                                                        btn1.ForeColor = Color.GreenYellow;
                                                                                        btn1.Visible = true;
                                                                                        pictureBox1.Visible = false;
                                                                                        timer1.Stop();
                                                                                        timer2.Stop();
                                                                                        timer3.Start();
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (k == 18 && e.KeyCode == Keys.S)
                                                                                        {
                                                                                            btn1.Text = "You win!";
                                                                                            btn1.ForeColor = Color.GreenYellow;
                                                                                            btn1.Visible = true;
                                                                                            pictureBox1.Visible = false;
                                                                                            timer1.Stop();
                                                                                            timer2.Stop();
                                                                                            timer3.Start();
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (k == 19 && e.KeyCode == Keys.T)
                                                                                            {
                                                                                                btn1.Text = "You win!";
                                                                                                btn1.ForeColor = Color.GreenYellow;
                                                                                                btn1.Visible = true;
                                                                                                pictureBox1.Visible = false;
                                                                                                timer1.Stop();
                                                                                                timer2.Stop();
                                                                                                timer3.Start();
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                if (k == 20 && e.KeyCode == Keys.U)
                                                                                                {
                                                                                                    btn1.Text = "You win!";
                                                                                                    btn1.ForeColor = Color.GreenYellow;
                                                                                                    btn1.Visible = true;
                                                                                                    pictureBox1.Visible = false;
                                                                                                    timer1.Stop();
                                                                                                    timer2.Stop();
                                                                                                    timer3.Start();
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    if (k == 21 && e.KeyCode == Keys.V)
                                                                                                    {
                                                                                                        btn1.Text = "You win!";
                                                                                                        btn1.ForeColor = Color.GreenYellow;
                                                                                                        btn1.Visible = true;
                                                                                                        pictureBox1.Visible = false;
                                                                                                        timer1.Stop();
                                                                                                        timer2.Stop();
                                                                                                        timer3.Start();
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        if (k == 22 && e.KeyCode == Keys.W)
                                                                                                        {
                                                                                                            btn1.Text = "You win!";
                                                                                                            btn1.ForeColor = Color.GreenYellow;
                                                                                                            btn1.Visible = true;
                                                                                                            pictureBox1.Visible = false;
                                                                                                            timer1.Stop();
                                                                                                            timer2.Stop();
                                                                                                            timer3.Start();
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            if (k == 23 && e.KeyCode == Keys.X)
                                                                                                            {
                                                                                                                btn1.Text = "You win!";
                                                                                                                btn1.ForeColor = Color.GreenYellow;
                                                                                                                btn1.Visible = true;
                                                                                                                pictureBox1.Visible = false;
                                                                                                                timer1.Stop();
                                                                                                                timer2.Stop();
                                                                                                                timer3.Start();
                                                                                                            }
                                                                                                            else
                                                                                                            {
                                                                                                                if (k == 24 && e.KeyCode == Keys.Y)
                                                                                                                {
                                                                                                                    btn1.Text = "You win!";
                                                                                                                    btn1.ForeColor = Color.GreenYellow;
                                                                                                                    btn1.Visible = true;
                                                                                                                    pictureBox1.Visible = false;
                                                                                                                    timer1.Stop();
                                                                                                                    timer2.Stop();
                                                                                                                    timer3.Start();
                                                                                                                }
                                                                                                                else
                                                                                                                {
                                                                                                                    if (k == 25 && e.KeyCode == Keys.Z)
                                                                                                                    {
                                                                                                                        btn1.Text = "You win!";
                                                                                                                        btn1.ForeColor = Color.GreenYellow;
                                                                                                                        btn1.Visible = true;
                                                                                                                        pictureBox1.Visible = false;
                                                                                                                        timer1.Stop();
                                                                                                                        timer2.Stop();
                                                                                                                        timer3.Start();
                                                                                                                    }
                                                                                                                    else
                                                                                                                    {
                                                                                                                        if(s>=10)
                                                                                                                        {
                                                                                                                            s = s - 9;
                                                                                                                        }
                                                                                                                        else
                                                                                                                        {
                                                                                                                            if (m == 0)
                                                                                                                            {
                                                                                                                                s = 0;
                                                                                                                            }
                                                                                                                            else
                                                                                                                            {
                                                                                                                                m--;
                                                                                                                                s = s + 50;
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

        private void timer2_Tick(object sender, EventArgs e)
        {
            if(m==0 && s<=30)
            {
                label1.ForeColor = Color.Yellow;
            }
            s = s - 1;
            if (s <= -1 && m!=0)
            {
                m = m - 1;
                s = 59;
            }
            else
            {
                if(s<=-1 && m==0)
                {
                    s = 0;
                }    
            }
            if (m <= 0 && s <= 0)
            {
                pictureBox1.Visible = false;
                timer1.Stop();
                timer2.Stop();
                timer3.Start();
                btn1.Visible = true;
            }
            if (s < 10)
                label1.Text = "0" + m + " : 0" + s;
            else
                label1.Text = "0" + m + " : " + s;
        }
        private void timer3_Tick(object sender, EventArgs e)
        {
            ctn++;
            if (ctn == 6)
            {
                timer3.Stop();
                this.Close();
            }
        }
    }
}
