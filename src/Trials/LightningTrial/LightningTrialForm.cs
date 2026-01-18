using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LightningTrial
{
    public partial class LightningTrialForm : Form
    {
        int ct1 = 0, ct2 = 0, ct=0;
        
        public LightningTrialForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Left = -11;
            this.Top = 0;
            int k;
            List<int> Indexes = new List<int>(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 24, 25, 26, 27, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43 });
            Random r = new Random();

            Indexes.Remove((k = Indexes[r.Next(0, Indexes.Count)]));
            verde(k);
            Indexes.Remove((k = Indexes[r.Next(0, Indexes.Count)]));
            verde(k);
            Indexes.Remove((k = Indexes[r.Next(0, Indexes.Count)]));
            verde(k);
            Indexes.Remove((k = Indexes[r.Next(0, Indexes.Count)]));
            verde(k);
            Indexes.Remove((k = Indexes[r.Next(0, Indexes.Count)]));
            albastru(k);
            Indexes.Remove((k = Indexes[r.Next(0, Indexes.Count)]));
            albastru(k);
            Indexes.Remove((k = Indexes[r.Next(0, Indexes.Count)]));
            albastru(k);
            Indexes.Remove((k = Indexes[r.Next(0, Indexes.Count)]));
            albastru(k);
        }
        private void verde(int k)
        {
            if (k == 0)
            {
                btn1.BackColor = Color.LawnGreen;
                btn1.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                btn1.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
            }
            else
            {
                if (k == 1)
                {
                    btn2.BackColor = Color.LawnGreen;
                    btn2.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn2.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                }
                else
                {
                    if (k == 2)
                    {
                        btn3.BackColor = Color.LawnGreen;
                        btn3.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn3.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    }
                    else
                    {
                        if (k == 3)
                        {
                            btn4.BackColor = Color.LawnGreen;
                            btn4.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn4.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        }
                        else
                        {
                            if (k == 4)
                            {
                                btn5.BackColor = Color.LawnGreen;
                                btn5.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                btn5.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            }
                            else
                            {
                                if (k == 5)
                                {
                                    btn6.BackColor = Color.LawnGreen;
                                    btn6.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                    btn6.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                }
                                else
                                {
                                    if (k == 6)
                                    {
                                        btn7.BackColor = Color.LawnGreen;
                                        btn7.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                        btn7.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                    }
                                    else
                                    {
                                        if (k == 7)
                                        {
                                            btn8.BackColor = Color.LawnGreen;
                                            btn8.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                            btn8.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                        }
                                        else
                                        {
                                            if (k == 8)
                                            {
                                                btn9.BackColor = Color.LawnGreen;
                                                btn9.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                btn9.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                            }
                                            else
                                            {
                                                if (k == 9)
                                                {
                                                    btn10.BackColor = Color.LawnGreen;
                                                    btn10.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                    btn10.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                }
                                                else
                                                {
                                                    if (k == 10)
                                                    {
                                                        btn11.BackColor = Color.LawnGreen;
                                                        btn11.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                        btn11.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                    }
                                                    else
                                                    {
                                                        if (k == 11)
                                                        {
                                                            btn12.BackColor = Color.LawnGreen;
                                                            btn12.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                            btn12.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                        }
                                                        else
                                                        {
                                                            if (k == 12)
                                                            {
                                                                btn13.BackColor = Color.LawnGreen;
                                                                btn13.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                btn13.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                            }
                                                            else
                                                            {
                                                                if (k == 13)
                                                                {
                                                                    btn14.BackColor = Color.LawnGreen;
                                                                    btn14.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                    btn14.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                }
                                                                else
                                                                {
                                                                    if (k == 14)
                                                                    {
                                                                        btn15.BackColor = Color.LawnGreen;
                                                                        btn15.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                        btn15.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                    }
                                                                    else
                                                                    {
                                                                        if (k == 15)
                                                                        {
                                                                            btn16.BackColor = Color.LawnGreen;
                                                                            btn16.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                            btn16.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                        }
                                                                        else
                                                                        {
                                                                            if (k == 16)
                                                                            {
                                                                                btn17.BackColor = Color.LawnGreen;
                                                                                btn17.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                btn17.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                            }
                                                                            else
                                                                            {
                                                                                if (k == 17)
                                                                                {
                                                                                    btn18.BackColor = Color.LawnGreen;
                                                                                    btn18.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                    btn18.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                }
                                                                                else
                                                                                {
                                                                                    if (k == 18)
                                                                                    {
                                                                                        btn19.BackColor = Color.LawnGreen;
                                                                                        btn19.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                        btn19.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (k == 19)
                                                                                        {
                                                                                            btn20.BackColor = Color.LawnGreen;
                                                                                            btn20.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                            btn20.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (k == 20)
                                                                                            {
                                                                                                btn21.BackColor = Color.LawnGreen;
                                                                                                btn21.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                btn21.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                if (k == 21)
                                                                                                {
                                                                                                    btn22.BackColor = Color.LawnGreen;
                                                                                                    btn22.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                    btn22.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    if (k == 22)
                                                                                                    {
                                                                                                        btn23.BackColor = Color.LawnGreen;
                                                                                                        btn23.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                        btn23.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        if (k == 24)
                                                                                                        {
                                                                                                            btn25.BackColor = Color.LawnGreen;
                                                                                                            btn25.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                            btn25.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            if (k == 25)
                                                                                                            {
                                                                                                                btn26.BackColor = Color.LawnGreen;
                                                                                                                btn26.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                btn26.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                            }
                                                                                                            else
                                                                                                            {
                                                                                                                if (k == 26)
                                                                                                                {
                                                                                                                    btn27.BackColor = Color.LawnGreen;
                                                                                                                    btn27.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                    btn27.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                }
                                                                                                                else
                                                                                                                {
                                                                                                                    if (k == 27)
                                                                                                                    {
                                                                                                                        btn28.BackColor = Color.LawnGreen;
                                                                                                                        btn28.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                        btn28.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                    }
                                                                                                                    else
                                                                                                                    {
                                                                                                                        if (k == 29)
                                                                                                                        {
                                                                                                                            btn30.BackColor = Color.LawnGreen;
                                                                                                                            btn30.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                            btn30.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                        }
                                                                                                                        else
                                                                                                                        {
                                                                                                                            if (k == 30)
                                                                                                                            {
                                                                                                                                btn31.BackColor = Color.LawnGreen;
                                                                                                                                btn31.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                btn31.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                            }
                                                                                                                            else
                                                                                                                            {
                                                                                                                                if (k == 31)
                                                                                                                                {
                                                                                                                                    btn32.BackColor = Color.LawnGreen;
                                                                                                                                    btn32.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                    btn32.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                }
                                                                                                                                else
                                                                                                                                {
                                                                                                                                    if (k == 32)
                                                                                                                                    {
                                                                                                                                        btn33.BackColor = Color.LawnGreen;
                                                                                                                                        btn33.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                        btn33.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                    }
                                                                                                                                    else
                                                                                                                                    {
                                                                                                                                        if (k == 33)
                                                                                                                                        {
                                                                                                                                            btn34.BackColor = Color.LawnGreen;
                                                                                                                                            btn34.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                            btn34.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                        }
                                                                                                                                        else
                                                                                                                                        {
                                                                                                                                            if (k == 34)
                                                                                                                                            {
                                                                                                                                                btn35.BackColor = Color.LawnGreen;
                                                                                                                                                btn35.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                                btn35.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                            }
                                                                                                                                            else
                                                                                                                                            {
                                                                                                                                                if (k == 35)
                                                                                                                                                {
                                                                                                                                                    btn36.BackColor = Color.LawnGreen;
                                                                                                                                                    btn36.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                                    btn36.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                                }
                                                                                                                                                else
                                                                                                                                                {
                                                                                                                                                    if (k == 36)
                                                                                                                                                    {
                                                                                                                                                        btn37.BackColor = Color.LawnGreen;
                                                                                                                                                        btn37.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                                        btn37.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                                    }
                                                                                                                                                    else
                                                                                                                                                    {
                                                                                                                                                        if (k == 37)
                                                                                                                                                        {
                                                                                                                                                            btn38.BackColor = Color.LawnGreen;
                                                                                                                                                            btn38.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                                            btn38.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                                        }
                                                                                                                                                        else
                                                                                                                                                        {
                                                                                                                                                            if (k == 38)
                                                                                                                                                            {
                                                                                                                                                                btn39.BackColor = Color.LawnGreen;
                                                                                                                                                                btn39.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                                                btn39.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                                            }
                                                                                                                                                            else
                                                                                                                                                            {
                                                                                                                                                                if (k == 39)
                                                                                                                                                                {
                                                                                                                                                                    btn40.BackColor = Color.LawnGreen;
                                                                                                                                                                    btn40.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                                                    btn40.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                                                }
                                                                                                                                                                else
                                                                                                                                                                {
                                                                                                                                                                    if (k == 40)
                                                                                                                                                                    {
                                                                                                                                                                        btn41.BackColor = Color.LawnGreen;
                                                                                                                                                                        btn41.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                                                        btn41.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                                                    }
                                                                                                                                                                    else
                                                                                                                                                                    {
                                                                                                                                                                        if (k == 41)
                                                                                                                                                                        {
                                                                                                                                                                            btn42.BackColor = Color.LawnGreen;
                                                                                                                                                                            btn42.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                                                            btn42.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                                                        }
                                                                                                                                                                        else
                                                                                                                                                                        {
                                                                                                                                                                            if (k == 42)
                                                                                                                                                                            {
                                                                                                                                                                                btn43.BackColor = Color.LawnGreen;
                                                                                                                                                                                btn43.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                                                                btn43.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                                                                                                                                                                            }
                                                                                                                                                                            else
                                                                                                                                                                            {
                                                                                                                                                                                if (k == 43)
                                                                                                                                                                                {
                                                                                                                                                                                    btn44.BackColor = Color.LawnGreen;
                                                                                                                                                                                    btn44.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                                                                                                                                                                                    btn44.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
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
        private void albastru(int k)
        {
            if (k == 0)
            {
                btn1.BackColor = Color.Cyan;
                btn1.FlatAppearance.MouseDownBackColor = Color.Cyan;
                btn1.FlatAppearance.MouseOverBackColor = Color.Cyan;
            }
            else
            {
                if (k == 1)
                {
                    btn2.BackColor = Color.Cyan;
                    btn2.FlatAppearance.MouseDownBackColor = Color.Cyan;
                    btn2.FlatAppearance.MouseOverBackColor = Color.Cyan;
                }
                else
                {
                    if (k == 2)
                    {
                        btn3.BackColor = Color.Cyan;
                        btn3.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn3.FlatAppearance.MouseOverBackColor = Color.Cyan;
                    }
                    else
                    {
                        if (k == 3)
                        {
                            btn4.BackColor = Color.Cyan;
                            btn4.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn4.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        }
                        else
                        {
                            if (k == 4)
                            {
                                btn5.BackColor = Color.Cyan;
                                btn5.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn5.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            }
                            else
                            {
                                if (k == 5)
                                {
                                    btn6.BackColor = Color.Cyan;
                                    btn6.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                    btn6.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                }
                                else
                                {
                                    if (k == 6)
                                    {
                                        btn7.BackColor = Color.Cyan;
                                        btn7.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                        btn7.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                    }
                                    else
                                    {
                                        if (k == 7)
                                        {
                                            btn8.BackColor = Color.Cyan;
                                            btn8.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                            btn8.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                        }
                                        else
                                        {
                                            if (k == 8)
                                            {
                                                btn9.BackColor = Color.Cyan;
                                                btn9.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                btn9.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                            }
                                            else
                                            {
                                                if (k == 9)
                                                {
                                                    btn10.BackColor = Color.Cyan;
                                                    btn10.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                    btn10.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                }
                                                else
                                                {
                                                    if (k == 10)
                                                    {
                                                        btn11.BackColor = Color.Cyan;
                                                        btn11.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                        btn11.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                    }
                                                    else
                                                    {
                                                        if (k == 11)
                                                        {
                                                            btn12.BackColor = Color.Cyan;
                                                            btn12.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                            btn12.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                        }
                                                        else
                                                        {
                                                            if (k == 12)
                                                            {
                                                                btn13.BackColor = Color.Cyan;
                                                                btn13.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                btn13.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                            }
                                                            else
                                                            {
                                                                if (k == 13)
                                                                {
                                                                    btn14.BackColor = Color.Cyan;
                                                                    btn14.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                    btn14.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                }
                                                                else
                                                                {
                                                                    if (k == 14)
                                                                    {
                                                                        btn15.BackColor = Color.Cyan;
                                                                        btn15.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                        btn15.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                    }
                                                                    else
                                                                    {
                                                                        if (k == 15)
                                                                        {
                                                                            btn16.BackColor = Color.Cyan;
                                                                            btn16.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                            btn16.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                        }
                                                                        else
                                                                        {
                                                                            if (k == 16)
                                                                            {
                                                                                btn17.BackColor = Color.Cyan;
                                                                                btn17.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                btn17.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                            }
                                                                            else
                                                                            {
                                                                                if (k == 17)
                                                                                {
                                                                                    btn18.BackColor = Color.Cyan;
                                                                                    btn18.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                    btn18.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                }
                                                                                else
                                                                                {
                                                                                    if (k == 18)
                                                                                    {
                                                                                        btn19.BackColor = Color.Cyan;
                                                                                        btn19.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                        btn19.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (k == 19)
                                                                                        {
                                                                                            btn20.BackColor = Color.Cyan;
                                                                                            btn20.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                            btn20.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (k == 20)
                                                                                            {
                                                                                                btn21.BackColor = Color.Cyan;
                                                                                                btn21.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                btn21.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                if (k == 21)
                                                                                                {
                                                                                                    btn22.BackColor = Color.Cyan;
                                                                                                    btn22.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                    btn22.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    if (k == 22)
                                                                                                    {
                                                                                                        btn23.BackColor = Color.Cyan;
                                                                                                        btn23.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                        btn23.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        if (k == 24)
                                                                                                        {
                                                                                                            btn25.BackColor = Color.Cyan;
                                                                                                            btn25.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                            btn25.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            if (k == 25)
                                                                                                            {
                                                                                                                btn26.BackColor = Color.Cyan;
                                                                                                                btn26.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                btn26.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                            }
                                                                                                            else
                                                                                                            {
                                                                                                                if (k == 26)
                                                                                                                {
                                                                                                                    btn27.BackColor = Color.Cyan;
                                                                                                                    btn27.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                    btn27.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                }
                                                                                                                else
                                                                                                                {
                                                                                                                    if (k == 27)
                                                                                                                    {
                                                                                                                        btn28.BackColor = Color.Cyan;
                                                                                                                        btn28.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                        btn28.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                    }
                                                                                                                    else
                                                                                                                    {
                                                                                                                        if (k == 29)
                                                                                                                        {
                                                                                                                            btn30.BackColor = Color.Cyan;
                                                                                                                            btn30.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                            btn30.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                        }
                                                                                                                        else
                                                                                                                        {
                                                                                                                            if (k == 30)
                                                                                                                            {
                                                                                                                                btn31.BackColor = Color.Cyan;
                                                                                                                                btn31.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                btn31.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                            }
                                                                                                                            else
                                                                                                                            {
                                                                                                                                if (k == 31)
                                                                                                                                {
                                                                                                                                    btn32.BackColor = Color.Cyan;
                                                                                                                                    btn32.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                    btn32.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                }
                                                                                                                                else
                                                                                                                                {
                                                                                                                                    if (k == 32)
                                                                                                                                    {
                                                                                                                                        btn33.BackColor = Color.Cyan;
                                                                                                                                        btn33.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                        btn33.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                    }
                                                                                                                                    else
                                                                                                                                    {
                                                                                                                                        if (k == 33)
                                                                                                                                        {
                                                                                                                                            btn34.BackColor = Color.Cyan;
                                                                                                                                            btn34.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                            btn34.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                        }
                                                                                                                                        else
                                                                                                                                        {
                                                                                                                                            if (k == 34)
                                                                                                                                            {
                                                                                                                                                btn35.BackColor = Color.Cyan;
                                                                                                                                                btn35.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                                btn35.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                            }
                                                                                                                                            else
                                                                                                                                            {
                                                                                                                                                if (k == 35)
                                                                                                                                                {
                                                                                                                                                    btn36.BackColor = Color.Cyan;
                                                                                                                                                    btn36.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                                    btn36.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                                }
                                                                                                                                                else
                                                                                                                                                {
                                                                                                                                                    if (k == 36)
                                                                                                                                                    {
                                                                                                                                                        btn37.BackColor = Color.Cyan;
                                                                                                                                                        btn37.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                                        btn37.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                                    }
                                                                                                                                                    else
                                                                                                                                                    {
                                                                                                                                                        if (k == 37)
                                                                                                                                                        {
                                                                                                                                                            btn38.BackColor = Color.Cyan;
                                                                                                                                                            btn38.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                                            btn38.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                                        }
                                                                                                                                                        else
                                                                                                                                                        {
                                                                                                                                                            if (k == 38)
                                                                                                                                                            {
                                                                                                                                                                btn39.BackColor = Color.Cyan;
                                                                                                                                                                btn39.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                                                btn39.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                                            }
                                                                                                                                                            else
                                                                                                                                                            {
                                                                                                                                                                if (k == 39)
                                                                                                                                                                {
                                                                                                                                                                    btn40.BackColor = Color.Cyan;
                                                                                                                                                                    btn40.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                                                    btn40.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                                                }
                                                                                                                                                                else
                                                                                                                                                                {
                                                                                                                                                                    if (k == 40)
                                                                                                                                                                    {
                                                                                                                                                                        btn41.BackColor = Color.Cyan;
                                                                                                                                                                        btn41.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                                                        btn41.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                                                    }
                                                                                                                                                                    else
                                                                                                                                                                    {
                                                                                                                                                                        if (k == 41)
                                                                                                                                                                        {
                                                                                                                                                                            btn42.BackColor = Color.Cyan;
                                                                                                                                                                            btn42.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                                                            btn42.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                                                        }
                                                                                                                                                                        else
                                                                                                                                                                        {
                                                                                                                                                                            if (k == 42)
                                                                                                                                                                            {
                                                                                                                                                                                btn43.BackColor = Color.Cyan;
                                                                                                                                                                                btn43.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                                                                btn43.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                                                                                                                                                            }
                                                                                                                                                                            else
                                                                                                                                                                            {
                                                                                                                                                                                if (k == 43)
                                                                                                                                                                                {
                                                                                                                                                                                    btn44.BackColor = Color.Cyan;
                                                                                                                                                                                    btn44.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                                                                                                                                                                    btn44.FlatAppearance.MouseOverBackColor = Color.Cyan;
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

        private void Finish(int t)
        {
            if(t==1)
            {
                btn100.Text = "Green player wins!";
                btn100.Visible = true;
                btn102.BringToFront();
                btn103.BringToFront();
                btn101.Visible = true;
                btn102.Visible = true;
                btn103.Visible = true;
            }
            else
            {
                btn100.Text = "Blue player wins!";
                btn100.Visible = true;
                btn102.BringToFront();
                btn103.BringToFront();
                btn101.Visible = true;
                btn102.Visible = true;
                btn103.Visible = true;
            }
        }
        private void Win()
        {
            if (ct1 == 4)
            {
                btn1.Enabled = false;
                btn2.Enabled = false;
                btn3.Enabled = false;
                btn4.Enabled = false;
                btn5.Enabled = false;
                btn6.Enabled = false;
                btn7.Enabled = false;
                btn8.Enabled = false;
                btn9.Enabled = false;
                btn10.Enabled = false;
                btn11.Enabled = false;
                btn12.Enabled = false;
                btn13.Enabled = false;
                btn14.Enabled = false;
                btn15.Enabled = false;
                btn16.Enabled = false;
                btn17.Enabled = false;
                btn18.Enabled = false;
                btn19.Enabled = false;
                btn20.Enabled = false;
                btn21.Enabled = false;
                btn22.Enabled = false;
                btn23.Enabled = false;
                btn24.Enabled = false;
                btn25.Enabled = false;
                btn26.Enabled = false;
                btn27.Enabled = false;
                btn28.Enabled = false;
                btn29.Enabled = false;
                btn30.Enabled = false;
                btn31.Enabled = false;
                btn32.Enabled = false;
                btn33.Enabled = false;
                btn34.Enabled = false;
                btn35.Enabled = false;
                btn36.Enabled = false;
                btn37.Enabled = false;
                btn38.Enabled = false;
                btn39.Enabled = false;
                btn40.Enabled = false;
                btn41.Enabled = false;
                btn42.Enabled = false;
                btn43.Enabled = false;
                btn44.Enabled = false;
                Finish(1);
            }
            else
            {
                if (ct2 == 4)
                {
                    btn1.Enabled = false;
                    btn2.Enabled = false;
                    btn3.Enabled = false;
                    btn4.Enabled = false;
                    btn5.Enabled = false;
                    btn6.Enabled = false;
                    btn7.Enabled = false;
                    btn8.Enabled = false;
                    btn9.Enabled = false;
                    btn10.Enabled = false;
                    btn11.Enabled = false;
                    btn12.Enabled = false;
                    btn13.Enabled = false;
                    btn14.Enabled = false;
                    btn15.Enabled = false;
                    btn16.Enabled = false;
                    btn17.Enabled = false;
                    btn18.Enabled = false;
                    btn19.Enabled = false;
                    btn20.Enabled = false;
                    btn21.Enabled = false;
                    btn22.Enabled = false;
                    btn23.Enabled = false;
                    btn24.Enabled = false;
                    btn25.Enabled = false;
                    btn26.Enabled = false;
                    btn27.Enabled = false;
                    btn28.Enabled = false;
                    btn29.Enabled = false;
                    btn30.Enabled = false;
                    btn31.Enabled = false;
                    btn32.Enabled = false;
                    btn33.Enabled = false;
                    btn34.Enabled = false;
                    btn35.Enabled = false;
                    btn36.Enabled = false;
                    btn37.Enabled = false;
                    btn38.Enabled = false;
                    btn39.Enabled = false;
                    btn40.Enabled = false;
                    btn41.Enabled = false;
                    btn42.Enabled = false;
                    btn43.Enabled = false;
                    btn44.Enabled = false;
                    Finish(2);
                }
            }
        }

        private void btn102_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void btn103_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            ct = 1;
            if (btn1.BackColor == Color.LawnGreen && btn1.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if(e.KeyCode == Keys.S)
                {
                    if (btn12.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn1.BackColor = Color.Orange;
                    btn1.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn1.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn1.Text = "";
                    btn12.BackColor = Color.LawnGreen;
                    btn12.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn12.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn12.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn2.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn1.BackColor = Color.Orange;
                        btn1.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn1.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn1.Text = "";
                        btn2.BackColor = Color.LawnGreen;
                        btn2.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn2.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn2.Text = "player 1";
                    }
                }
            }
            else
            {
                if(btn1.BackColor == Color.Cyan && btn1.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Down)
                    {
                        if (btn12.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn1.BackColor = Color.Orange;
                        btn1.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn1.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn1.Text = "";
                        btn12.BackColor = Color.Cyan;
                        btn12.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn12.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn12.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn2.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn1.BackColor = Color.Orange;
                            btn1.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn1.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn1.Text = "";
                            btn2.BackColor = Color.Cyan;
                            btn2.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn2.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn2.Text = "player 2";
                        }
                    }
                }
            }

            if (btn2.BackColor == Color.LawnGreen && btn2.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn1.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn2.BackColor = Color.Orange;
                    btn2.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn2.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn2.Text = "";
                    btn1.BackColor = Color.LawnGreen;
                    btn1.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn1.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn1.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn13.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn2.BackColor = Color.Orange;
                        btn2.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn2.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn2.Text = "";
                        btn13.BackColor = Color.LawnGreen;
                        btn13.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn13.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn13.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.D)
                        {
                            if (btn3.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn2.BackColor = Color.Orange;
                            btn2.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn2.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn2.Text = "";
                            btn3.BackColor = Color.LawnGreen;
                            btn3.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn3.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn3.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn1.BackColor == Color.Cyan && btn2.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn1.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn2.BackColor = Color.Orange;
                        btn2.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn2.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn2.Text = "";
                        btn1.BackColor = Color.Cyan;
                        btn1.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn1.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn1.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn13.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn2.BackColor = Color.Orange;
                            btn2.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn2.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn2.Text = "";
                            btn13.BackColor = Color.Cyan;
                            btn13.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn13.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn13.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Right)
                            {
                                if (btn3.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn2.BackColor = Color.Orange;
                                btn2.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn2.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn2.Text = "";
                                btn3.BackColor = Color.Cyan;
                                btn3.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn3.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn3.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn3.BackColor == Color.LawnGreen && btn3.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn2.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn3.BackColor = Color.Orange;
                    btn3.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn3.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn3.Text = "";
                    btn2.BackColor = Color.LawnGreen;
                    btn2.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn2.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn2.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn4.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn3.BackColor = Color.Orange;
                        btn3.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn3.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn3.Text = "";
                        btn4.BackColor = Color.LawnGreen;
                        btn4.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn4.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn4.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn3.BackColor == Color.Cyan && btn3.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn2.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn3.BackColor = Color.Orange;
                        btn3.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn3.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn3.Text = "";
                        btn2.BackColor = Color.Cyan;
                        btn2.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn2.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn2.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn4.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn3.BackColor = Color.Orange;
                            btn3.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn3.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn3.Text = "";
                            btn4.BackColor = Color.Cyan;
                            btn4.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn4.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn4.Text = "player 2";
                        }
                    }
                }
            }

            if (btn4.BackColor == Color.LawnGreen && btn4.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn3.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn4.BackColor = Color.Orange;
                    btn4.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn4.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn4.Text = "";
                    btn3.BackColor = Color.LawnGreen;
                    btn3.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn3.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn3.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn14.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn4.BackColor = Color.Orange;
                        btn4.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn4.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn4.Text = "";
                        btn14.BackColor = Color.LawnGreen;
                        btn14.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn14.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn14.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.D)
                        {
                            if (btn5.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn4.BackColor = Color.Orange;
                            btn4.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn4.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn4.Text = "";
                            btn5.BackColor = Color.LawnGreen;
                            btn5.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn5.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn5.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn4.BackColor == Color.Cyan && btn4.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn3.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn4.BackColor = Color.Orange;
                        btn4.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn4.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn4.Text = "";
                        btn3.BackColor = Color.Cyan;
                        btn3.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn3.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn3.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn14.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn4.BackColor = Color.Orange;
                            btn4.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn4.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn4.Text = "";
                            btn14.BackColor = Color.Cyan;
                            btn14.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn14.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn14.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Right)
                            {
                                if (btn5.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn4.BackColor = Color.Orange;
                                btn4.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn4.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn4.Text = "";
                                btn5.BackColor = Color.Cyan;
                                btn5.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn5.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn5.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn5.BackColor == Color.LawnGreen && btn5.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn4.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn5.BackColor = Color.Orange;
                    btn5.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn5.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn5.Text = "";
                    btn4.BackColor = Color.LawnGreen;
                    btn4.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn4.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn4.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn6.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn5.BackColor = Color.Orange;
                        btn5.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn5.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn5.Text = "";
                        btn6.BackColor = Color.LawnGreen;
                        btn6.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn6.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn6.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn5.BackColor == Color.Cyan && btn5.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn4.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn5.BackColor = Color.Orange;
                        btn5.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn5.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn5.Text = "";
                        btn4.BackColor = Color.Cyan;
                        btn4.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn4.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn4.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn6.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn5.BackColor = Color.Orange;
                            btn5.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn5.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn5.Text = "";
                            btn6.BackColor = Color.Cyan;
                            btn6.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn6.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn6.Text = "player 2";
                        }
                    }
                }
            }

            if (btn6.BackColor == Color.LawnGreen && btn6.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn5.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn6.BackColor = Color.Orange;
                    btn6.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn6.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn6.Text = "";
                    btn5.BackColor = Color.LawnGreen;
                    btn5.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn5.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn5.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn15.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn6.BackColor = Color.Orange;
                        btn6.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn6.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn6.Text = "";
                        btn15.BackColor = Color.LawnGreen;
                        btn15.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn15.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn15.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.D)
                        {
                            if (btn7.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn6.BackColor = Color.Orange;
                            btn6.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn6.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn6.Text = "";
                            btn7.BackColor = Color.LawnGreen;
                            btn7.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn7.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn7.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn6.BackColor == Color.Cyan && btn6.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn5.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn6.BackColor = Color.Orange;
                        btn6.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn6.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn6.Text = "";
                        btn5.BackColor = Color.Cyan;
                        btn5.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn5.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn5.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn15.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn6.BackColor = Color.Orange;
                            btn6.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn6.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn6.Text = "";
                            btn15.BackColor = Color.Cyan;
                            btn15.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn15.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn15.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Right)
                            {
                                if (btn7.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn6.BackColor = Color.Orange;
                                btn6.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn6.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn6.Text = "";
                                btn7.BackColor = Color.Cyan;
                                btn7.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn7.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn7.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn7.BackColor == Color.LawnGreen && btn7.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn6.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn7.BackColor = Color.Orange;
                    btn7.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn7.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn7.Text = "";
                    btn6.BackColor = Color.LawnGreen;
                    btn6.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn6.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn6.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn16.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn7.BackColor = Color.Orange;
                        btn7.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn7.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn7.Text = "";
                        btn16.BackColor = Color.LawnGreen;
                        btn16.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn16.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn16.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.D)
                        {
                            if (btn8.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn7.BackColor = Color.Orange;
                            btn7.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn7.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn7.Text = "";
                            btn8.BackColor = Color.LawnGreen;
                            btn8.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn8.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn8.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn7.BackColor == Color.Cyan && btn7.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn6.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn7.BackColor = Color.Orange;
                        btn7.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn7.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn7.Text = "";
                        btn6.BackColor = Color.Cyan;
                        btn6.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn6.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn6.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn16.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn7.BackColor = Color.Orange;
                            btn7.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn7.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn7.Text = "";
                            btn16.BackColor = Color.Cyan;
                            btn16.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn16.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn16.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Right)
                            {
                                if (btn8.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn7.BackColor = Color.Orange;
                                btn7.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn7.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn7.Text = "";
                                btn8.BackColor = Color.Cyan;
                                btn8.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn8.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn8.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn8.BackColor == Color.LawnGreen && btn8.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn7.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn8.BackColor = Color.Orange;
                    btn8.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn8.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn8.Text = "";
                    btn7.BackColor = Color.LawnGreen;
                    btn7.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn7.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn7.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn9.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn8.BackColor = Color.Orange;
                        btn8.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn8.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn8.Text = "";
                        btn9.BackColor = Color.LawnGreen;
                        btn9.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn9.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn9.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn8.BackColor == Color.Cyan && btn8.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn7.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn8.BackColor = Color.Orange;
                        btn8.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn8.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn8.Text = "";
                        btn7.BackColor = Color.Cyan;
                        btn7.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn7.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn7.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn9.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn8.BackColor = Color.Orange;
                            btn8.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn8.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn8.Text = "";
                            btn9.BackColor = Color.Cyan;
                            btn9.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn9.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn9.Text = "player 2";
                        }
                    }
                }
            }

            if (btn9.BackColor == Color.LawnGreen && btn9.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn8.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn9.BackColor = Color.Orange;
                    btn9.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn9.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn9.Text = "";
                    btn8.BackColor = Color.LawnGreen;
                    btn8.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn8.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn8.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn17.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn9.BackColor = Color.Orange;
                        btn9.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn9.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn9.Text = "";
                        btn17.BackColor = Color.LawnGreen;
                        btn17.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn17.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn17.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.D)
                        {
                            if (btn10.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn9.BackColor = Color.Orange;
                            btn9.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn9.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn9.Text = "";
                            btn10.BackColor = Color.LawnGreen;
                            btn10.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn10.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn10.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn9.BackColor == Color.Cyan && btn9.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn8.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn9.BackColor = Color.Orange;
                        btn9.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn9.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn9.Text = "";
                        btn8.BackColor = Color.Cyan;
                        btn8.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn8.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn8.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn17.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn9.BackColor = Color.Orange;
                            btn9.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn9.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn9.Text = "";
                            btn17.BackColor = Color.Cyan;
                            btn17.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn17.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn17.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Right)
                            {
                                if (btn10.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn9.BackColor = Color.Orange;
                                btn9.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn9.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn9.Text = "";
                                btn10.BackColor = Color.Cyan;
                                btn10.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn10.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn10.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn10.BackColor == Color.LawnGreen && btn10.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn9.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn10.BackColor = Color.Orange;
                    btn10.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn10.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn10.Text = "";
                    btn9.BackColor = Color.LawnGreen;
                    btn9.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn9.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn9.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn11.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn10.BackColor = Color.Orange;
                        btn10.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn10.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn10.Text = "";
                        btn11.BackColor = Color.LawnGreen;
                        btn11.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn11.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn11.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn10.BackColor == Color.Cyan && btn10.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn9.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn10.BackColor = Color.Orange;
                        btn10.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn10.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn10.Text = "";
                        btn9.BackColor = Color.Cyan;
                        btn9.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn9.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn9.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn11.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn10.BackColor = Color.Orange;
                            btn10.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn10.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn10.Text = "";
                            btn11.BackColor = Color.Cyan;
                            btn11.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn11.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn11.Text = "player 2";
                        }
                    }
                }
            }

            if (btn11.BackColor == Color.LawnGreen && btn11.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn10.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn11.BackColor = Color.Orange;
                    btn11.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn11.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn11.Text = "";
                    btn10.BackColor = Color.LawnGreen;
                    btn10.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn10.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn10.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn18.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn11.BackColor = Color.Orange;
                        btn11.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn11.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn11.Text = "";
                        btn18.BackColor = Color.LawnGreen;
                        btn18.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn18.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn18.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn11.BackColor == Color.Cyan && btn11.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn10.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn11.BackColor = Color.Orange;
                        btn11.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn11.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn11.Text = "";
                        btn10.BackColor = Color.Cyan;
                        btn10.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn10.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn10.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn18.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn11.BackColor = Color.Orange;
                            btn11.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn11.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn11.Text = "";
                            btn18.BackColor = Color.Cyan;
                            btn18.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn18.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn18.Text = "player 2";
                        }
                    }
                }
            }

            if (btn12.BackColor == Color.LawnGreen && btn12.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn1.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn12.BackColor = Color.Orange;
                    btn12.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn12.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn12.Text = "";
                    btn1.BackColor = Color.LawnGreen;
                    btn1.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn1.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn1.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn13.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn12.BackColor = Color.Orange;
                        btn12.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn12.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn12.Text = "";
                        btn13.BackColor = Color.LawnGreen;
                        btn13.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn13.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn13.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn12.BackColor == Color.Cyan && btn12.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn1.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn12.BackColor = Color.Orange;
                        btn12.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn12.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn12.Text = "";
                        btn1.BackColor = Color.Cyan;
                        btn1.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn1.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn1.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn13.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn12.BackColor = Color.Orange;
                            btn12.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn12.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn12.Text = "";
                            btn13.BackColor = Color.Cyan;
                            btn13.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn13.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn13.Text = "player 2";
                        }
                    }
                }
            }

            if (btn13.BackColor == Color.LawnGreen && btn13.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn2.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn13.BackColor = Color.Orange;
                    btn13.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn13.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn13.Text = "";
                    btn2.BackColor = Color.LawnGreen;
                    btn2.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn2.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn2.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.A)
                    {
                        if (btn12.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn13.BackColor = Color.Orange;
                        btn13.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn13.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn13.Text = "";
                        btn12.BackColor = Color.LawnGreen;
                        btn12.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn12.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn12.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn13.BackColor == Color.Cyan && btn13.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn2.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn13.BackColor = Color.Orange;
                        btn13.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn13.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn13.Text = "";
                        btn2.BackColor = Color.Cyan;
                        btn2.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn2.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn2.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Left)
                        {
                            if (btn12.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn13.BackColor = Color.Orange;
                            btn13.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn13.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn13.Text = "";
                            btn12.BackColor = Color.Cyan;
                            btn12.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn12.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn12.Text = "player 2";
                        }
                    }
                }
            }

            if (btn14.BackColor == Color.LawnGreen && btn14.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn4.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn14.BackColor = Color.Orange;
                    btn14.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn14.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn14.Text = "";
                    btn4.BackColor = Color.LawnGreen;
                    btn4.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn4.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn4.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn19.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn14.BackColor = Color.Orange;
                        btn14.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn14.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn14.Text = "";
                        btn19.BackColor = Color.LawnGreen;
                        btn19.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn19.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn19.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn14.BackColor == Color.Cyan && btn14.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn4.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn14.BackColor = Color.Orange;
                        btn14.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn14.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn14.Text = "";
                        btn4.BackColor = Color.Cyan;
                        btn4.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn4.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn4.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn19.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn14.BackColor = Color.Orange;
                            btn14.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn14.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn14.Text = "";
                            btn19.BackColor = Color.Cyan;
                            btn19.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn19.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn19.Text = "player 2";
                        }
                    }
                }
            }

            if (btn15.BackColor == Color.LawnGreen && btn15.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn6.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn15.BackColor = Color.Orange;
                    btn15.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn15.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn15.Text = "";
                    btn6.BackColor = Color.LawnGreen;
                    btn6.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn6.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn6.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn21.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn15.BackColor = Color.Orange;
                        btn15.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn15.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn15.Text = "";
                        btn21.BackColor = Color.LawnGreen;
                        btn21.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn21.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn21.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.D)
                        {
                            if (btn16.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn15.BackColor = Color.Orange;
                            btn15.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn15.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn15.Text = "";
                            btn16.BackColor = Color.LawnGreen;
                            btn16.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn16.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn16.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn15.BackColor == Color.Cyan && btn15.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn6.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn15.BackColor = Color.Orange;
                        btn15.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn15.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn15.Text = "";
                        btn6.BackColor = Color.Cyan;
                        btn6.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn6.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn6.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn21.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn15.BackColor = Color.Orange;
                            btn15.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn15.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn15.Text = "";
                            btn21.BackColor = Color.Cyan;
                            btn21.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn21.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn21.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Right)
                            {
                                if (btn16.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn15.BackColor = Color.Orange;
                                btn15.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn15.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn15.Text = "";
                                btn16.BackColor = Color.Cyan;
                                btn16.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn16.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn16.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn16.BackColor == Color.LawnGreen && btn16.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn7.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn16.BackColor = Color.Orange;
                    btn16.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn16.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn16.Text = "";
                    btn7.BackColor = Color.LawnGreen;
                    btn7.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn7.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn7.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.A)
                    {
                        if (btn15.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn16.BackColor = Color.Orange;
                        btn16.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn16.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn16.Text = "";
                        btn15.BackColor = Color.LawnGreen;
                        btn15.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn15.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn15.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn16.BackColor == Color.Cyan && btn16.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn7.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn16.BackColor = Color.Orange;
                        btn16.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn16.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn16.Text = "";
                        btn7.BackColor = Color.Cyan;
                        btn7.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn7.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn7.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Left)
                        {
                            if (btn15.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn16.BackColor = Color.Orange;
                            btn16.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn16.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn16.Text = "";
                            btn15.BackColor = Color.Cyan;
                            btn15.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn15.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn15.Text = "player 2";
                        }
                    }
                }
            }

            if (btn17.BackColor == Color.LawnGreen && btn17.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn9.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn17.BackColor = Color.Orange;
                    btn17.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn17.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn17.Text = "";
                    btn9.BackColor = Color.LawnGreen;
                    btn9.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn9.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn9.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn23.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn17.BackColor = Color.Orange;
                        btn17.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn17.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn17.Text = "";
                        btn23.BackColor = Color.LawnGreen;
                        btn23.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn23.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn23.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn17.BackColor == Color.Cyan && btn17.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn9.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn17.BackColor = Color.Orange;
                        btn17.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn17.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn17.Text = "";
                        btn9.BackColor = Color.Cyan;
                        btn9.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn9.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn9.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn19.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn17.BackColor = Color.Orange;
                            btn17.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn17.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn17.Text = "";
                            btn23.BackColor = Color.Cyan;
                            btn23.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn23.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn23.Text = "player 2";
                        }
                    }
                }
            }

            if (btn18.BackColor == Color.LawnGreen && btn18.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn11.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn18.BackColor = Color.Orange;
                    btn18.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn18.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn18.Text = "";
                    btn11.BackColor = Color.LawnGreen;
                    btn11.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn11.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn11.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn24.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn18.BackColor = Color.Orange;
                        btn18.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn18.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn18.Text = "";
                        btn24.BackColor = Color.LawnGreen;
                        btn24.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn24.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn24.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn18.BackColor == Color.Cyan && btn18.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn11.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn18.BackColor = Color.Orange;
                        btn18.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn18.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn18.Text = "";
                        btn11.BackColor = Color.Cyan;
                        btn11.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn11.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn11.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn24.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn18.BackColor = Color.Orange;
                            btn18.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn18.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn18.Text = "";
                            btn24.BackColor = Color.Cyan;
                            btn24.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn24.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn24.Text = "player 2";
                        }
                    }
                }
            }

            if (btn19.BackColor == Color.LawnGreen && btn19.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn14.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn19.BackColor = Color.Orange;
                    btn19.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn19.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn19.Text = "";
                    btn14.BackColor = Color.LawnGreen;
                    btn14.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn14.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn14.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn20.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn19.BackColor = Color.Orange;
                        btn19.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn19.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn19.Text = "";
                        btn20.BackColor = Color.LawnGreen;
                        btn20.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn20.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn20.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn19.BackColor == Color.Cyan && btn19.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn14.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn19.BackColor = Color.Orange;
                        btn19.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn19.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn19.Text = "";
                        btn14.BackColor = Color.Cyan;
                        btn14.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn14.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn14.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn20.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn19.BackColor = Color.Orange;
                            btn19.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn19.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn19.Text = "";
                            btn20.BackColor = Color.Cyan;
                            btn20.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn20.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn20.Text = "player 2";
                        }
                    }
                }
            }

            if (btn20.BackColor == Color.LawnGreen && btn20.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn19.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn20.BackColor = Color.Orange;
                    btn20.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn20.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn20.Text = "";
                    btn19.BackColor = Color.LawnGreen;
                    btn19.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn19.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn19.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn25.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn20.BackColor = Color.Orange;
                        btn20.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn20.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn20.Text = "";
                        btn25.BackColor = Color.LawnGreen;
                        btn25.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn25.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn25.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.D)
                        {
                            if (btn21.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn20.BackColor = Color.Orange;
                            btn20.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn20.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn20.Text = "";
                            btn21.BackColor = Color.LawnGreen;
                            btn21.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn21.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn21.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn20.BackColor == Color.Cyan && btn20.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn19.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn20.BackColor = Color.Orange;
                        btn20.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn20.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn20.Text = "";
                        btn19.BackColor = Color.Cyan;
                        btn19.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn19.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn19.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn25.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn20.BackColor = Color.Orange;
                            btn20.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn20.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn20.Text = "";
                            btn25.BackColor = Color.Cyan;
                            btn25.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn25.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn25.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Right)
                            {
                                if (btn21.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn20.BackColor = Color.Orange;
                                btn20.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn20.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn20.Text = "";
                                btn21.BackColor = Color.Cyan;
                                btn21.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn21.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn21.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn21.BackColor == Color.LawnGreen && btn21.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn15.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn21.BackColor = Color.Orange;
                    btn21.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn21.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn21.Text = "";
                    btn15.BackColor = Color.LawnGreen;
                    btn15.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn15.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn15.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.A)
                    {
                        if (btn20.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn21.BackColor = Color.Orange;
                        btn21.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn21.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn21.Text = "";
                        btn20.BackColor = Color.LawnGreen;
                        btn20.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn20.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn20.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.S)
                        {
                            if (btn26.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn21.BackColor = Color.Orange;
                            btn21.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn21.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn21.Text = "";
                            btn26.BackColor = Color.LawnGreen;
                            btn26.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn26.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn26.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn21.BackColor == Color.Cyan && btn21.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn15.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn21.BackColor = Color.Orange;
                        btn21.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn21.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn21.Text = "";
                        btn15.BackColor = Color.Cyan;
                        btn15.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn15.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn15.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Left)
                        {
                            if (btn20.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn21.BackColor = Color.Orange;
                            btn21.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn21.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn21.Text = "";
                            btn20.BackColor = Color.Cyan;
                            btn20.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn20.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn20.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Down)
                            {
                                if (btn26.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn21.BackColor = Color.Orange;
                                btn21.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn21.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn21.Text = "";
                                btn26.BackColor = Color.Cyan;
                                btn26.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn26.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn26.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn22.BackColor == Color.LawnGreen && btn22.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.D)
                {
                    if (btn23.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn22.BackColor = Color.Orange;
                    btn22.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn22.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn22.Text = "";
                    btn23.BackColor = Color.LawnGreen;
                    btn23.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn23.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn23.Text = "player 1";
                }
            }
            else
            {
                if (btn22.BackColor == Color.Cyan && btn22.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Right)
                    {
                        if (btn23.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn22.BackColor = Color.Orange;
                        btn22.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn22.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn22.Text = "";
                        btn23.BackColor = Color.Cyan;
                        btn23.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn23.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn23.Text = "player 2";
                    }
                }
            }

            if (btn23.BackColor == Color.LawnGreen && btn23.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn17.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn23.BackColor = Color.Orange;
                    btn23.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn23.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn23.Text = "";
                    btn17.BackColor = Color.LawnGreen;
                    btn17.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn17.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn17.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.A)
                    {
                        if (btn22.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn23.BackColor = Color.Orange;
                        btn23.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn23.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn23.Text = "";
                        btn22.BackColor = Color.LawnGreen;
                        btn22.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn22.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn22.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn23.BackColor == Color.Cyan && btn23.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn17.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn23.BackColor = Color.Orange;
                        btn23.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn23.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn23.Text = "";
                        btn17.BackColor = Color.Cyan;
                        btn17.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn17.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn17.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Left)
                        {
                            if (btn22.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn23.BackColor = Color.Orange;
                            btn23.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn23.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn23.Text = "";
                            btn22.BackColor = Color.Cyan;
                            btn22.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn22.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn22.Text = "player 2";
                        }
                    }
                }
            }

            if (btn24.BackColor == Color.LawnGreen && btn24.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn18.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn24.BackColor = Color.Orange;
                    btn24.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn24.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn24.Text = "";
                    btn18.BackColor = Color.LawnGreen;
                    btn18.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn18.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn18.Text = "player 1";
                }
            }
            else
            {
                if (btn24.BackColor == Color.Cyan && btn24.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn18.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn24.BackColor = Color.Orange;
                        btn24.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn24.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn24.Text = "";
                        btn18.BackColor = Color.Cyan;
                        btn18.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn18.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn18.Text = "player 2";
                    }
                }
            }

            if (btn25.BackColor == Color.LawnGreen && btn25.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn20.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn25.BackColor = Color.Orange;
                    btn25.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn25.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn25.Text = "";
                    btn20.BackColor = Color.LawnGreen;
                    btn20.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn20.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn20.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn32.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn25.BackColor = Color.Orange;
                        btn25.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn25.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn25.Text = "";
                        btn32.BackColor = Color.LawnGreen;
                        btn32.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn32.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn32.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.D)
                        {
                            if (btn26.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn25.BackColor = Color.Orange;
                            btn25.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn25.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn25.Text = "";
                            btn26.BackColor = Color.LawnGreen;
                            btn26.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn26.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn26.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn25.BackColor == Color.Cyan && btn25.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn20.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn25.BackColor = Color.Orange;
                        btn25.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn25.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn25.Text = "";
                        btn20.BackColor = Color.Cyan;
                        btn20.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn20.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn20.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn32.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn25.BackColor = Color.Orange;
                            btn25.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn25.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn25.Text = "";
                            btn32.BackColor = Color.Cyan;
                            btn32.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn32.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn32.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Right)
                            {
                                if (btn26.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn25.BackColor = Color.Orange;
                                btn25.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn25.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn25.Text = "";
                                btn26.BackColor = Color.Cyan;
                                btn26.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn26.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn26.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn26.BackColor == Color.LawnGreen && btn26.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn21.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn26.BackColor = Color.Orange;
                    btn26.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn26.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn26.Text = "";
                    btn21.BackColor = Color.LawnGreen;
                    btn21.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn21.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn21.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.A)
                    {
                        if (btn25.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn26.BackColor = Color.Orange;
                        btn26.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn26.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn26.Text = "";
                        btn25.BackColor = Color.LawnGreen;
                        btn25.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn25.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn25.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.D)
                        {
                            if (btn27.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn26.BackColor = Color.Orange;
                            btn26.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn26.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn26.Text = "";
                            btn27.BackColor = Color.LawnGreen;
                            btn27.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn27.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn27.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn26.BackColor == Color.Cyan && btn26.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn21.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn26.BackColor = Color.Orange;
                        btn26.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn26.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn26.Text = "";
                        btn21.BackColor = Color.Cyan;
                        btn21.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn21.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn21.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Left)
                        {
                            if (btn25.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn26.BackColor = Color.Orange;
                            btn26.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn26.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn26.Text = "";
                            btn25.BackColor = Color.Cyan;
                            btn25.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn25.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn25.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Right)
                            {
                                if (btn27.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn26.BackColor = Color.Orange;
                                btn26.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn26.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn26.Text = "";
                                btn27.BackColor = Color.Cyan;
                                btn27.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn27.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn27.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn27.BackColor == Color.LawnGreen && btn27.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn26.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn27.BackColor = Color.Orange;
                    btn27.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn27.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn27.Text = "";
                    btn26.BackColor = Color.LawnGreen;
                    btn26.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn26.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn26.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn33.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn27.BackColor = Color.Orange;
                        btn27.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn27.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn27.Text = "";
                        btn33.BackColor = Color.LawnGreen;
                        btn33.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn33.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn33.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn27.BackColor == Color.Cyan && btn27.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn26.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn27.BackColor = Color.Orange;
                        btn27.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn27.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn27.Text = "";
                        btn26.BackColor = Color.Cyan;
                        btn26.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn26.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn26.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn33.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn27.BackColor = Color.Orange;
                            btn27.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn27.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn27.Text = "";
                            btn33.BackColor = Color.Cyan;
                            btn33.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn33.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn33.Text = "player 2";
                        }
                    }
                }
            }

            if (btn28.BackColor == Color.LawnGreen && btn28.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.S)
                {
                    if (btn35.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn28.BackColor = Color.Orange;
                    btn28.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn28.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn28.Text = "";
                    btn35.BackColor = Color.LawnGreen;
                    btn35.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn35.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn35.Text = "player 1";
                }
            }
            else
            {
                if (btn28.BackColor == Color.Cyan && btn28.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Down)
                    {
                        if (btn35.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn28.BackColor = Color.Orange;
                        btn28.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn28.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn28.Text = "";
                        btn35.BackColor = Color.Cyan;
                        btn35.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn35.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn35.Text = "player 2";
                    }
                }
            }

            if (btn29.BackColor == Color.LawnGreen && btn29.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.S)
                {
                    if (btn37.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn29.BackColor = Color.Orange;
                    btn29.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn29.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn29.Text = "";
                    btn37.BackColor = Color.LawnGreen;
                    btn37.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn37.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn37.Text = "player 1";
                }
            }
            else
            {
                if (btn29.BackColor == Color.Cyan && btn29.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Down)
                    {
                        if (btn37.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn29.BackColor = Color.Orange;
                        btn29.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn29.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn29.Text = "";
                        btn37.BackColor = Color.Cyan;
                        btn37.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn37.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn37.Text = "player 2";
                    }
                }
            }

            if (btn30.BackColor == Color.LawnGreen && btn30.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.S)
                {
                    if (btn39.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn30.BackColor = Color.Orange;
                    btn30.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn30.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn30.Text = "";
                    btn39.BackColor = Color.LawnGreen;
                    btn39.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn39.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn39.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn31.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn30.BackColor = Color.Orange;
                        btn30.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn30.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn30.Text = "";
                        btn31.BackColor = Color.LawnGreen;
                        btn31.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn31.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn31.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn30.BackColor == Color.Cyan && btn30.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Down)
                    {
                        if (btn39.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn30.BackColor = Color.Orange;
                        btn30.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn30.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn30.Text = "";
                        btn39.BackColor = Color.Cyan;
                        btn39.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn39.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn39.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn31.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn30.BackColor = Color.Orange;
                            btn30.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn30.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn30.Text = "";
                            btn31.BackColor = Color.Cyan;
                            btn31.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn31.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn31.Text = "player 2";
                        }
                    }
                }
            }

            if (btn31.BackColor == Color.LawnGreen && btn31.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn30.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn31.BackColor = Color.Orange;
                    btn31.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn31.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn31.Text = "";
                    btn30.BackColor = Color.LawnGreen;
                    btn30.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn30.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn30.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn32.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn31.BackColor = Color.Orange;
                        btn31.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn31.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn31.Text = "";
                        btn32.BackColor = Color.LawnGreen;
                        btn32.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn32.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn32.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn31.BackColor == Color.Cyan && btn31.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn30.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn31.BackColor = Color.Orange;
                        btn31.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn31.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn31.Text = "";
                        btn30.BackColor = Color.Cyan;
                        btn30.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn30.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn30.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn32.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn31.BackColor = Color.Orange;
                            btn31.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn31.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn31.Text = "";
                            btn32.BackColor = Color.Cyan;
                            btn32.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn32.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn32.Text = "player 2";
                        }
                    }
                }
            }

            if (btn32.BackColor == Color.LawnGreen && btn32.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn25.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn32.BackColor = Color.Orange;
                    btn32.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn32.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn32.Text = "";
                    btn25.BackColor = Color.LawnGreen;
                    btn25.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn25.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn25.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.A)
                    {
                        if (btn31.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn32.BackColor = Color.Orange;
                        btn32.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn32.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn32.Text = "";
                        btn31.BackColor = Color.LawnGreen;
                        btn31.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn31.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn31.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.S)
                        {
                            if (btn40.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn32.BackColor = Color.Orange;
                            btn32.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn32.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn32.Text = "";
                            btn40.BackColor = Color.LawnGreen;
                            btn40.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn40.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn40.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn32.BackColor == Color.Cyan && btn32.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn25.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn32.BackColor = Color.Orange;
                        btn32.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn32.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn32.Text = "";
                        btn25.BackColor = Color.Cyan;
                        btn25.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn25.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn25.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Left)
                        {
                            if (btn31.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn32.BackColor = Color.Orange;
                            btn32.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn32.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn32.Text = "";
                            btn31.BackColor = Color.Cyan;
                            btn31.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn31.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn31.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Down)
                            {
                                if (btn40.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn32.BackColor = Color.Orange;
                                btn32.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn32.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn32.Text = "";
                                btn40.BackColor = Color.Cyan;
                                btn40.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn40.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn40.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn33.BackColor == Color.LawnGreen && btn33.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn27.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn33.BackColor = Color.Orange;
                    btn33.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn33.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn33.Text = "";
                    btn27.BackColor = Color.LawnGreen;
                    btn27.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn27.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn27.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn34.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn33.BackColor = Color.Orange;
                        btn33.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn33.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn33.Text = "";
                        btn34.BackColor = Color.LawnGreen;
                        btn34.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn34.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn34.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn33.BackColor == Color.Cyan && btn33.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn27.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn33.BackColor = Color.Orange;
                        btn33.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn33.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn33.Text = "";
                        btn27.BackColor = Color.Cyan;
                        btn27.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn27.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn27.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn34.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn33.BackColor = Color.Orange;
                            btn33.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn33.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn33.Text = "";
                            btn34.BackColor = Color.Cyan;
                            btn34.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn34.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn34.Text = "player 2";
                        }
                    }
                }
            }

            if (btn34.BackColor == Color.LawnGreen && btn34.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn33.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn34.BackColor = Color.Orange;
                    btn34.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn34.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn34.Text = "";
                    btn33.BackColor = Color.LawnGreen;
                    btn33.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn33.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn33.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn42.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn34.BackColor = Color.Orange;
                        btn34.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn34.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn34.Text = "";
                        btn42.BackColor = Color.LawnGreen;
                        btn42.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn42.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn42.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn34.BackColor == Color.Cyan && btn34.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn33.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn34.BackColor = Color.Orange;
                        btn34.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn34.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn34.Text = "";
                        btn33.BackColor = Color.Cyan;
                        btn33.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn33.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn33.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn42.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn34.BackColor = Color.Orange;
                            btn34.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn34.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn34.Text = "";
                            btn42.BackColor = Color.Cyan;
                            btn42.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn42.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn42.Text = "player 2";
                        }
                    }
                }
            }

            if (btn35.BackColor == Color.LawnGreen && btn35.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn28.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn35.BackColor = Color.Orange;
                    btn35.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn35.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn35.Text = "";
                    btn28.BackColor = Color.LawnGreen;
                    btn28.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn28.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn28.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.S)
                    {
                        if (btn44.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn35.BackColor = Color.Orange;
                        btn35.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn35.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn35.Text = "";
                        btn44.BackColor = Color.LawnGreen;
                        btn44.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn44.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn44.Text = "player 1";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.D)
                        {
                            if (btn36.BackColor == Color.LawnGreen)
                            {
                                ct1++;
                            }
                            btn35.BackColor = Color.Orange;
                            btn35.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn35.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn35.Text = "";
                            btn36.BackColor = Color.LawnGreen;
                            btn36.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                            btn36.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                            btn36.Text = "player 1";
                        }
                    }
                }
            }
            else
            {
                if (btn35.BackColor == Color.Cyan && btn35.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn28.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn35.BackColor = Color.Orange;
                        btn35.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn35.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn35.Text = "";
                        btn28.BackColor = Color.Cyan;
                        btn28.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn28.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn28.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            if (btn44.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn35.BackColor = Color.Orange;
                            btn35.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn35.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn35.Text = "";
                            btn44.BackColor = Color.Cyan;
                            btn44.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn44.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn44.Text = "player 2";
                        }
                        else
                        {
                            if (e.KeyCode == Keys.Right)
                            {
                                if (btn36.BackColor == Color.LawnGreen)
                                {
                                    ct2++;
                                }
                                btn35.BackColor = Color.Orange;
                                btn35.FlatAppearance.MouseDownBackColor = Color.Orange;
                                btn35.FlatAppearance.MouseOverBackColor = Color.Orange;
                                btn35.Text = "";
                                btn36.BackColor = Color.Cyan;
                                btn36.FlatAppearance.MouseDownBackColor = Color.Cyan;
                                btn36.FlatAppearance.MouseOverBackColor = Color.Cyan;
                                btn36.Text = "player 2";
                            }
                        }
                    }
                }
            }

            if (btn36.BackColor == Color.LawnGreen && btn36.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn35.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn36.BackColor = Color.Orange;
                    btn36.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn36.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn36.Text = "";
                    btn35.BackColor = Color.LawnGreen;
                    btn35.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn35.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn35.Text = "player 1";
                }
            }
            else
            {
                if (btn36.BackColor == Color.Cyan && btn36.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn37.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn36.BackColor = Color.Orange;
                        btn36.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn36.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn36.Text = "";
                        btn35.BackColor = Color.Cyan;
                        btn35.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn35.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn35.Text = "player 2";
                    }
                }
            }

            if (btn37.BackColor == Color.LawnGreen && btn37.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn29.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn37.BackColor = Color.Orange;
                    btn37.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn37.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn37.Text = "";
                    btn29.BackColor = Color.LawnGreen;
                    btn29.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn29.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn29.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn38.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn37.BackColor = Color.Orange;
                        btn37.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn37.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn37.Text = "";
                        btn38.BackColor = Color.LawnGreen;
                        btn38.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn38.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn38.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn37.BackColor == Color.Cyan && btn37.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn29.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn37.BackColor = Color.Orange;
                        btn37.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn37.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn37.Text = "";
                        btn29.BackColor = Color.Cyan;
                        btn29.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn29.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn29.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn38.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn37.BackColor = Color.Orange;
                            btn37.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn37.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn37.Text = "";
                            btn38.BackColor = Color.Cyan;
                            btn38.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn38.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn38.Text = "player 2";
                        }
                    }
                }
            }

            if (btn38.BackColor == Color.LawnGreen && btn38.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn37.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn38.BackColor = Color.Orange;
                    btn38.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn38.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn38.Text = "";
                    btn37.BackColor = Color.LawnGreen;
                    btn37.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn37.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn37.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn39.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn38.BackColor = Color.Orange;
                        btn38.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn38.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn38.Text = "";
                        btn39.BackColor = Color.LawnGreen;
                        btn39.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn39.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn39.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn38.BackColor == Color.Cyan && btn38.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn37.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn38.BackColor = Color.Orange;
                        btn38.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn38.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn38.Text = "";
                        btn37.BackColor = Color.Cyan;
                        btn37.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn37.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn37.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn39.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn38.BackColor = Color.Orange;
                            btn38.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn38.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn38.Text = "";
                            btn39.BackColor = Color.Cyan;
                            btn39.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn39.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn39.Text = "player 2";
                        }
                    }
                }
            }

            if (btn39.BackColor == Color.LawnGreen && btn39.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn30.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn39.BackColor = Color.Orange;
                    btn39.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn39.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn39.Text = "";
                    btn30.BackColor = Color.LawnGreen;
                    btn30.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn30.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn30.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.A)
                    {
                        if (btn38.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn39.BackColor = Color.Orange;
                        btn39.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn39.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn39.Text = "";
                        btn38.BackColor = Color.LawnGreen;
                        btn38.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn38.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn38.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn39.BackColor == Color.Cyan && btn39.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn30.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn39.BackColor = Color.Orange;
                        btn39.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn39.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn39.Text = "";
                        btn30.BackColor = Color.Cyan;
                        btn30.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn30.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn30.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Left)
                        {
                            if (btn38.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn39.BackColor = Color.Orange;
                            btn39.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn39.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn39.Text = "";
                            btn38.BackColor = Color.Cyan;
                            btn38.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn38.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn38.Text = "player 2";
                        }
                    }
                }
            }

            if (btn40.BackColor == Color.LawnGreen && btn40.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn32.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn40.BackColor = Color.Orange;
                    btn40.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn40.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn40.Text = "";
                    btn32.BackColor = Color.LawnGreen;
                    btn32.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn32.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn32.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn41.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn40.BackColor = Color.Orange;
                        btn40.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn40.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn40.Text = "";
                        btn41.BackColor = Color.LawnGreen;
                        btn41.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn41.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn41.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn40.BackColor == Color.Cyan && btn40.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn32.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn40.BackColor = Color.Orange;
                        btn40.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn40.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn40.Text = "";
                        btn32.BackColor = Color.Cyan;
                        btn32.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn32.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn32.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn41.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn40.BackColor = Color.Orange;
                            btn40.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn40.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn40.Text = "";
                            btn41.BackColor = Color.Cyan;
                            btn41.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn41.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn41.Text = "player 2";
                        }
                    }
                }
            }

            if (btn41.BackColor == Color.LawnGreen && btn41.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn40.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn41.BackColor = Color.Orange;
                    btn41.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn41.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn41.Text = "";
                    btn40.BackColor = Color.LawnGreen;
                    btn40.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn40.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn40.Text = "player 1";
                }
            }
            else
            {
                if (btn41.BackColor == Color.Cyan && btn41.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn40.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn41.BackColor = Color.Orange;
                        btn41.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn41.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn41.Text = "";
                        btn40.BackColor = Color.Cyan;
                        btn40.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn40.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn40.Text = "player 2";
                    }
                }
            }

            if (btn42.BackColor == Color.LawnGreen && btn42.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn34.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn42.BackColor = Color.Orange;
                    btn42.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn42.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn42.Text = "";
                    btn34.BackColor = Color.LawnGreen;
                    btn34.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn34.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn34.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn43.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn42.BackColor = Color.Orange;
                        btn42.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn42.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn42.Text = "";
                        btn43.BackColor = Color.LawnGreen;
                        btn43.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn43.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn43.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn42.BackColor == Color.Cyan && btn42.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn34.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn42.BackColor = Color.Orange;
                        btn42.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn42.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn42.Text = "";
                        btn34.BackColor = Color.Cyan;
                        btn34.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn34.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn34.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn43.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn42.BackColor = Color.Orange;
                            btn42.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn42.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn42.Text = "";
                            btn43.BackColor = Color.Cyan;
                            btn43.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn43.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn43.Text = "player 2";
                        }
                    }
                }
            }

            if (btn43.BackColor == Color.LawnGreen && btn43.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.A)
                {
                    if (btn42.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn43.BackColor = Color.Orange;
                    btn43.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn43.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn43.Text = "";
                    btn42.BackColor = Color.LawnGreen;
                    btn42.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn42.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn42.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.D)
                    {
                        if (btn44.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn43.BackColor = Color.Orange;
                        btn43.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn43.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn43.Text = "";
                        btn44.BackColor = Color.LawnGreen;
                        btn44.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn44.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn44.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn43.BackColor == Color.Cyan && btn43.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Left)
                    {
                        if (btn42.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn43.BackColor = Color.Orange;
                        btn43.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn43.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn43.Text = "";
                        btn42.BackColor = Color.Cyan;
                        btn42.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn42.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn42.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Right)
                        {
                            if (btn44.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn43.BackColor = Color.Orange;
                            btn43.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn43.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn43.Text = "";
                            btn44.BackColor = Color.Cyan;
                            btn44.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn44.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn44.Text = "player 2";
                        }
                    }
                }
            }

            if (btn44.BackColor == Color.LawnGreen && btn44.Text == "player 1" && ct == 1)
            {
                ct = 0;
                if (e.KeyCode == Keys.W)
                {
                    if (btn35.BackColor == Color.LawnGreen)
                    {
                        ct1++;
                    }
                    btn44.BackColor = Color.Orange;
                    btn44.FlatAppearance.MouseDownBackColor = Color.Orange;
                    btn44.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn44.Text = "";
                    btn35.BackColor = Color.LawnGreen;
                    btn35.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    btn35.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                    btn35.Text = "player 1";
                }
                else
                {
                    if (e.KeyCode == Keys.A)
                    {
                        if (btn43.BackColor == Color.LawnGreen)
                        {
                            ct1++;
                        }
                        btn44.BackColor = Color.Orange;
                        btn44.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn44.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn44.Text = "";
                        btn43.BackColor = Color.LawnGreen;
                        btn43.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                        btn43.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                        btn43.Text = "player 1";
                    }
                }
            }
            else
            {
                if (btn44.BackColor == Color.Cyan && btn44.Text == "player 2" && ct == 1)
                {
                    ct = 0;
                    if (e.KeyCode == Keys.Up)
                    {
                        if (btn35.BackColor == Color.Cyan)
                        {
                            ct2++;
                        }
                        btn44.BackColor = Color.Orange;
                        btn44.FlatAppearance.MouseDownBackColor = Color.Orange;
                        btn44.FlatAppearance.MouseOverBackColor = Color.Orange;
                        btn44.Text = "";
                        btn35.BackColor = Color.Cyan;
                        btn35.FlatAppearance.MouseDownBackColor = Color.Cyan;
                        btn35.FlatAppearance.MouseOverBackColor = Color.Cyan;
                        btn35.Text = "player 2";
                    }
                    else
                    {
                        if (e.KeyCode == Keys.Left)
                        {
                            if (btn43.BackColor == Color.LawnGreen)
                            {
                                ct2++;
                            }
                            btn44.BackColor = Color.Orange;
                            btn44.FlatAppearance.MouseDownBackColor = Color.Orange;
                            btn44.FlatAppearance.MouseOverBackColor = Color.Orange;
                            btn44.Text = "";
                            btn43.BackColor = Color.Cyan;
                            btn43.FlatAppearance.MouseDownBackColor = Color.Cyan;
                            btn43.FlatAppearance.MouseOverBackColor = Color.Cyan;
                            btn43.Text = "player 2";
                        }
                    }
                }
            }
            Win();
            ct = 1;
        }
    }
}
