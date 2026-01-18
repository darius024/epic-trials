using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeerTrial
{
    public partial class DeerTrialForm : Form
    {
        int ct = 0, t=0, timp=0;
        public DeerTrialForm()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;
            timer1.Stop();
            PutImage();
        }
        void PutImage()
        {
            int j;
            pb1.Visible = false;
            pb2.Visible = false;
            pb3.Visible = false;
            pb4.Visible = false;
            pb5.Visible = false;
            pb6.Visible = false;
            pb7.Visible = false;
      
            tb2.Visible = false;
            tb2.Visible = false;

            List<int> Indexes = new List<int>(new int[] { 0, 1, 2, 3, 4 });
            Random r = new Random();
            j = Indexes[r.Next(0, Indexes.Count)];
            if(j==0)
            {
                this.BackgroundImage = Properties.Resources.Cerb_1;
                t = 0;
                btn1.Visible = true;
                btn2.Visible = true;
                btn3.Visible = true;
                btn4.Visible = true;
                btn5.Visible = true;
                btn6.Visible = true;
                btn7.Visible = true;
            }
            else
            {
                if(j==1)
                {
                    this.BackgroundImage = Properties.Resources.Cerb_2;
                    t = 1;
                    btn8.Visible = true;
                    btn9.Visible = true;
                    btn10.Visible = true;
                    btn11.Visible = true;
                    btn12.Visible = true;
                    btn13.Visible = true;
                    btn14.Visible = true;
                }
                else
                {
                    if(j==2)
                    {
                        this.BackgroundImage = Properties.Resources.Cerb_3;
                        t = 2;
                        btn15.Visible = true;
                        btn16.Visible = true;
                        btn17.Visible = true;
                        btn18.Visible = true;
                        btn19.Visible = true;
                        btn20.Visible = true;
                        btn21.Visible = true;
                    }
                    else
                    {
                        if(j==3)
                        {
                            this.BackgroundImage = Properties.Resources.Cerb_4;
                            t = 3;
                            btn22.Visible = true;
                            btn23.Visible = true;
                            btn24.Visible = true;
                            btn25.Visible = true;
                            btn26.Visible = true;
                            btn27.Visible = true;
                            btn28.Visible = true;
                        }
                        else
                        {
                            this.BackgroundImage = Properties.Resources.Cerb_5;
                            t = 4;
                            btn29.Visible = true;
                            btn30.Visible = true;
                            btn31.Visible = true;
                            btn32.Visible = true;
                            btn33.Visible = true;
                            btn34.Visible = true;
                            btn35.Visible = true;
                        }
                    }
                }
            }
        }

        private void btn102_Click(object sender, EventArgs e)
        {
            DeerTrialForm f = new DeerTrialForm();
            this.Close();
            f.Show();
        }

        private void btn103_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timp++;
            if(timp==1)
            {
                this.BackColor = Color.Red;
                btn1.Visible = false;
                this.BackColor = Color.Orange;
                btn2.Visible = false;
                this.BackColor = Color.Yellow;
                btn3.Visible = false;
                this.BackColor = Color.Lime;
                btn4.Visible = false;
                this.BackColor = Color.Cyan;
                btn5.Visible = false;
                this.BackColor = Color.DarkBlue;
                btn6.Visible = false;
                this.BackColor = Color.Purple;
                btn7.Visible = false;
                this.BackColor = Color.Red;
                btn8.Visible = false;
                this.BackColor = Color.Orange;
                btn9.Visible = false;
                this.BackColor = Color.Yellow;
                btn10.Visible = false;
                this.BackColor = Color.Lime;
                btn11.Visible = false;
                this.BackColor = Color.Cyan;
                btn12.Visible = false;
                this.BackColor = Color.DarkBlue;
                btn13.Visible = false;
                this.BackColor = Color.Purple;
                btn14.Visible = false;
                this.BackColor = Color.Red;
                btn15.Visible = false;
                this.BackColor = Color.Orange;
                btn16.Visible = false;
                this.BackColor = Color.Yellow;
                btn17.Visible = false;
                this.BackColor = Color.Lime;
                btn18.Visible = false;
                this.BackColor = Color.Cyan;
                btn19.Visible = false;
                this.BackColor = Color.DarkBlue;
                btn20.Visible = false;
                this.BackColor = Color.Purple;
                btn21.Visible = false;
                this.BackColor = Color.Red;
                btn22.Visible = false;
                this.BackColor = Color.Orange;
                btn23.Visible = false;
                this.BackColor = Color.Yellow;
                btn24.Visible = false;
                this.BackColor = Color.Lime;
                btn25.Visible = false;
                this.BackColor = Color.Cyan;
                btn26.Visible = false;
                this.BackColor = Color.DarkBlue;
                btn27.Visible = false;
                this.BackColor = Color.Purple;
                btn28.Visible = false;
                this.BackColor = Color.Red;
                btn29.Visible = false;
                this.BackColor = Color.Orange;
                btn30.Visible = false;
                this.BackColor = Color.Yellow;
                btn31.Visible = false;
                this.BackColor = Color.Lime;
                btn32.Visible = false;
                this.BackColor = Color.Cyan;
                btn33.Visible = false;
                this.BackColor = Color.DarkBlue;
                btn34.Visible = false;
                this.BackColor = Color.Purple;
                btn35.Visible = false;
                this.BackgroundImage = Properties.Resources.Cerb_6;
            }
            else
            {
                if(timp==5)
                {
                    timer1.Stop();
                    btn101.SendToBack();
                    btn102.BringToFront();
                    btn103.BringToFront();
                    btn101.Visible = true;
                    btn102.Visible = true;
                    btn103.Visible = true;
                }
            }

        }

        private void ButtonClicked(object sender, EventArgs e)
        {
            var senderObject = (Button)sender;
            ct++;
            if (t==0)
            {
                if(senderObject == btn1)
                {
                    if(ct==1)
                    {
                        tb1.Visible = true;
                        tb2.Visible = false;
                        pb1.Visible = true;
                        btn1.Enabled = false;
                    }
                    else
                    {
                        tb1.Visible = false;
                        tb2.Visible = true;
                        ct--;
                    }
                }
                else
                {
                    if(senderObject == btn2)
                    {
                        if (ct == 2)
                        {
                            tb1.Visible = true;
                            tb2.Visible = false;
                            pb2.Visible = true;
                            btn2.Enabled= false;
                        }
                        else
                        {
                            tb1.Visible = false;
                            tb2.Visible = true;
                            ct--;
                        }
                    }
                    else
                    {
                        if (senderObject == btn3)
                        {
                            if (ct == 3)
                            {
                                tb1.Visible = true;
                                tb2.Visible = false;
                                pb3.Visible = true;
                                btn3.Enabled = false;
                            }
                            else
                            {
                                tb1.Visible = false;
                                tb2.Visible = true;
                                ct--;
                            }
                        }
                        else
                        {
                            if (senderObject == btn4)
                            {
                                if (ct == 4)
                                {
                                    tb1.Visible = true;
                                    tb2.Visible = false;
                                    pb4.Visible = true;
                                    btn4.Enabled = false;
                                }
                                else
                                {
                                    tb1.Visible = false;
                                    tb2.Visible = true;
                                    ct--;
                                }
                            }
                            else
                            {
                                if (senderObject == btn5)
                                {
                                    if (ct == 5)
                                    {
                                        tb1.Visible = true;
                                        tb2.Visible = false;
                                        pb5.Visible = true;
                                        btn5.Enabled = false;
                                    }
                                    else
                                    {
                                        tb1.Visible = false;
                                        tb2.Visible = true;
                                        ct--;
                                    }
                                }
                                else
                                {
                                    if (senderObject == btn6)
                                    {
                                        if (ct == 6)
                                        {
                                            tb1.Visible = true;
                                            tb2.Visible = false;
                                            pb6.Visible = true;
                                            btn6.Enabled = false;
                                        }
                                        else
                                        {
                                            tb1.Visible = false;
                                            tb2.Visible = true;
                                            ct--;
                                        }
                                    }
                                    else
                                    {
                                        if (senderObject == btn7)
                                        {
                                            if (ct == 7)
                                            {
                                                tb1.Visible = true;
                                                tb2.Visible = false;
                                                pb7.Visible = true;
                                                btn7.Enabled = false;
                                            }
                                            else
                                            {
                                                tb1.Visible = false;
                                                tb2.Visible = true;
                                                ct--;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                if(t==1)
                {
                    if (senderObject == btn8)
                    {
                        if (ct == 1)
                        {
                            tb1.Visible = true;
                            tb2.Visible = false;
                            pb1.Visible = true;
                            btn8.Enabled = false;
                        }
                        else
                        {
                            tb1.Visible = false;
                            tb2.Visible = true;
                            ct--;
                        }
                    }
                    else
                    {
                        if (senderObject == btn9)
                        {
                            if (ct == 2)
                            {
                                tb1.Visible = true;
                                tb2.Visible = false;
                                pb2.Visible = true;
                                btn9.Enabled = false;
                            }
                            else
                            {
                                tb1.Visible = false;
                                tb2.Visible = true;
                                ct--;
                            }
                        }
                        else
                        {
                            if (senderObject == btn10)
                            {
                                if (ct == 3)
                                {
                                    tb1.Visible = true;
                                    tb2.Visible = false;
                                    pb3.Visible = true;
                                    btn10.Enabled = false;
                                }
                                else
                                {
                                    tb1.Visible = false;
                                    tb2.Visible = true;
                                    ct--;
                                }
                            }
                            else
                            {
                                if (senderObject == btn11)
                                {
                                    if (ct == 4)
                                    {
                                        tb1.Visible = true;
                                        tb2.Visible = false;
                                        pb4.Visible = true;
                                        btn11.Enabled = false;
                                    }
                                    else
                                    {
                                        tb1.Visible = false;
                                        tb2.Visible = true;
                                        ct--;
                                    }
                                }
                                else
                                {
                                    if (senderObject == btn12)
                                    {
                                        if (ct == 5)
                                        {
                                            tb1.Visible = true;
                                            tb2.Visible = false;
                                            pb5.Visible = true;
                                            btn12.Enabled = false;
                                        }
                                        else
                                        {
                                            tb1.Visible = false;
                                            tb2.Visible = true;
                                            ct--;
                                        }
                                    }
                                    else
                                    {
                                        if (senderObject == btn13)
                                        {
                                            if (ct == 6)
                                            {
                                                tb1.Visible = true;
                                                tb2.Visible = false;
                                                pb6.Visible = true;
                                                btn13.Enabled = false;
                                            }
                                            else
                                            {
                                                tb1.Visible = false;
                                                tb2.Visible = true;
                                                ct--;
                                            }
                                        }
                                        else
                                        {
                                            if (senderObject == btn14)
                                            {
                                                if (ct == 7)
                                                {
                                                    tb1.Visible = true;
                                                    tb2.Visible = false;
                                                    pb7.Visible = true;
                                                    btn14.Enabled = false;
                                                }
                                                else
                                                {
                                                    tb1.Visible = false;
                                                    tb2.Visible = true;
                                                    ct--;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    if(t==2)
                    {
                        if (senderObject == btn15)
                        {
                            if (ct == 1)
                            {
                                tb1.Visible = true;
                                tb2.Visible = false;
                                pb1.Visible = true;
                                btn15.Enabled = false;
                            }
                            else
                            {
                                tb1.Visible = false;
                                tb2.Visible = true;
                                ct--;
                            }
                        }
                        else
                        {
                            if (senderObject == btn16)
                            {
                                if (ct == 2)
                                {
                                    tb1.Visible = true;
                                    tb2.Visible = false;
                                    pb2.Visible = true;
                                    btn16.Enabled = false;
                                }
                                else
                                {
                                    tb1.Visible = false;
                                    tb2.Visible = true;
                                    ct--;
                                }
                            }
                            else
                            {
                                if (senderObject == btn17)
                                {
                                    if (ct == 3)
                                    {
                                        tb1.Visible = true;
                                        tb2.Visible = false;
                                        pb3.Visible = true;
                                        btn17.Enabled = false;
                                    }
                                    else
                                    {
                                        tb1.Visible = false;
                                        tb2.Visible = true;
                                        ct--;
                                    }
                                }
                                else
                                {
                                    if (senderObject == btn18)
                                    {
                                        if (ct == 4)
                                        {
                                            tb1.Visible = true;
                                            tb2.Visible = false;
                                            pb4.Visible = true;
                                            btn18.Enabled = false;
                                        }
                                        else
                                        {
                                            tb1.Visible = false;
                                            tb2.Visible = true;
                                            ct--;
                                        }
                                    }
                                    else
                                    {
                                        if (senderObject == btn19)
                                        {
                                            if (ct == 5)
                                            {
                                                tb1.Visible = true;
                                                tb2.Visible = false;
                                                pb5.Visible = true;
                                                btn19.Enabled = false;
                                            }
                                            else
                                            {
                                                tb1.Visible = false;
                                                tb2.Visible = true;
                                                ct--;
                                            }
                                        }
                                        else
                                        {
                                            if (senderObject == btn20)
                                            {
                                                if (ct == 6)
                                                {
                                                    tb1.Visible = true;
                                                    tb2.Visible = false;
                                                    pb6.Visible = true;
                                                    btn20.Enabled = false;
                                                }
                                                else
                                                {
                                                    tb1.Visible = false;
                                                    tb2.Visible = true;
                                                    ct--;
                                                }
                                            }
                                            else
                                            {
                                                if (senderObject == btn21)
                                                {
                                                    if (ct == 7)
                                                    {
                                                        tb1.Visible = true;
                                                        tb2.Visible = false;
                                                        pb7.Visible = true;
                                                        btn21.Enabled = false;
                                                    }
                                                    else
                                                    {
                                                        tb1.Visible = false;
                                                        tb2.Visible = true;
                                                        ct--;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if(t==3)
                        {
                            if (senderObject == btn22)
                            {
                                if (ct == 1)
                                {
                                    tb1.Visible = true;
                                    tb2.Visible = false;
                                    pb1.Visible = true;
                                    btn22.Enabled = false;
                                }
                                else
                                {
                                    tb1.Visible = false;
                                    tb2.Visible = true;
                                    ct--;
                                }
                            }
                            else
                            {
                                if (senderObject == btn23)
                                {
                                    if (ct == 2)
                                    {
                                        tb1.Visible = true;
                                        tb2.Visible = false;
                                        pb2.Visible = true;
                                        btn23.Enabled = false;
                                    }
                                    else
                                    {
                                        tb1.Visible = false;
                                        tb2.Visible = true;
                                        ct--;
                                    }
                                }
                                else
                                {
                                    if (senderObject == btn24)
                                    {
                                        if (ct == 3)
                                        {
                                            tb1.Visible = true;
                                            tb2.Visible = false;
                                            pb3.Visible = true;
                                            btn24.Enabled = false;
                                        }
                                        else
                                        {
                                            tb1.Visible = false;
                                            tb2.Visible = true;
                                            ct--;
                                        }
                                    }
                                    else
                                    {
                                        if (senderObject == btn25)
                                        {
                                            if (ct == 4)
                                            {
                                                tb1.Visible = true;
                                                tb2.Visible = false;
                                                pb4.Visible = true;
                                                btn25.Enabled = false;
                                            }
                                            else
                                            {
                                                tb1.Visible = false;
                                                tb2.Visible = true;
                                                ct--;
                                            }
                                        }
                                        else
                                        {
                                            if (senderObject == btn26)
                                            {
                                                if (ct == 5)
                                                {
                                                    tb1.Visible = true;
                                                    tb2.Visible = false;
                                                    pb5.Visible = true;
                                                    btn26.Enabled = false;
                                                }
                                                else
                                                {
                                                    tb1.Visible = false;
                                                    tb2.Visible = true;
                                                    ct--;
                                                }
                                            }
                                            else
                                            {
                                                if (senderObject == btn27)
                                                {
                                                    if (ct == 6)
                                                    {
                                                        tb1.Visible = true;
                                                        tb2.Visible = false;
                                                        pb6.Visible = true;
                                                        btn27.Enabled = false;
                                                    }
                                                    else
                                                    {
                                                        tb1.Visible = false;
                                                        tb2.Visible = true;
                                                        ct--;
                                                    }
                                                }
                                                else
                                                {
                                                    if (senderObject == btn28)
                                                    {
                                                        if (ct == 7)
                                                        {
                                                            tb1.Visible = true;
                                                            tb2.Visible = false;
                                                            pb7.Visible = true;
                                                            btn28.Enabled = false;
                                                        }
                                                        else
                                                        {
                                                            tb1.Visible = false;
                                                            tb2.Visible = true;
                                                            ct--;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if(t==4)
                            {
                                if (senderObject == btn29)
                                {
                                    if (ct == 1)
                                    {
                                        tb1.Visible = true;
                                        tb2.Visible = false;
                                        pb1.Visible = true;
                                        btn29.Enabled = false;
                                    }
                                    else
                                    {
                                        tb1.Visible = false;
                                        tb2.Visible = true;
                                        ct--;
                                    }
                                }
                                else
                                {
                                    if (senderObject == btn30)
                                    {
                                        if (ct == 2)
                                        {
                                            tb1.Visible = true;
                                            tb2.Visible = false;
                                            pb2.Visible = true;
                                            btn30.Enabled = false;
                                        }
                                        else
                                        {
                                            tb1.Visible = false;
                                            tb2.Visible = true;
                                            ct--;
                                        }
                                    }
                                    else
                                    {
                                        if (senderObject == btn31)
                                        {
                                            if (ct == 3)
                                            {
                                                tb1.Visible = true;
                                                tb2.Visible = false;
                                                pb3.Visible = true;
                                                btn31.Enabled = false;
                                            }
                                            else
                                            {
                                                tb1.Visible = false;
                                                tb2.Visible = true;
                                                ct--;
                                            }
                                        }
                                        else
                                        {
                                            if (senderObject == btn32)
                                            {
                                                if (ct == 4)
                                                {
                                                    tb1.Visible = true;
                                                    tb2.Visible = false;
                                                    pb4.Visible = true;
                                                    btn32.Enabled = false;
                                                }
                                                else
                                                {
                                                    tb1.Visible = false;
                                                    tb2.Visible = true;
                                                    ct--;
                                                }
                                            }
                                            else
                                            {
                                                if (senderObject == btn33)
                                                {
                                                    if (ct == 5)
                                                    {
                                                        tb1.Visible = true;
                                                        tb2.Visible = false;
                                                        pb5.Visible = true;
                                                        btn33.Enabled = false;
                                                    }
                                                    else
                                                    {
                                                        tb1.Visible = false;
                                                        tb2.Visible = true;
                                                        ct--;
                                                    }
                                                }
                                                else
                                                {
                                                    if (senderObject == btn34)
                                                    {
                                                        if (ct == 6)
                                                        {
                                                            tb1.Visible = true;
                                                            tb2.Visible = false;
                                                            pb6.Visible = true;
                                                            btn34.Enabled = false;
                                                        }
                                                        else
                                                        {
                                                            tb1.Visible = false;
                                                            tb2.Visible = true;
                                                            ct--;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (senderObject == btn35)
                                                        {
                                                            if (ct == 7)
                                                            {
                                                                tb1.Visible = true;
                                                                tb2.Visible = false;
                                                                pb7.Visible = true;
                                                                btn35.Enabled = false;
                                                            }
                                                            else
                                                            {
                                                                tb1.Visible = false;
                                                                tb2.Visible = true;
                                                                ct--;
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
            if(ct==7)
            {
                timer1.Start();
            }
        }
    }
}
