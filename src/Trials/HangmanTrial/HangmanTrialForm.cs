using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HangmanTrial
{
    public partial class HangmanTrialForm : Form
    {
        string[] padure = { "f", "o", "r", "e", "s", "t" };
        string[] cerb = { "d", "e", "e", "r" };
        string[] aventura = { "j", "o", "u", "r", "n", "e", "y", "s" };
        string[] insula = { "i", "s", "l", "a", "n", "d" };
        string[] span = { "b", "a", "l", "d" };
        string[] erou = { "h", "e", "r", "o" };
        string[] gradina = { "g", "a", "r", "d", "e", "n", "s" };
        string[] pasare = { "b", "i", "r", "d", "i", "e" };
        string[] prieteni = { "c", "o", "m", "r", "a", "d", "e", "s" };
        string[] provocare = { "c", "h", "a", "l", "l", "e", "n", "g", "e" };
        string[] albastru;
        string[] rosu;
        int ct1 = 0;
        int ct2 = 0;
        int ct3 = 0;
        int ct4 = 0;
        public HangmanTrialForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ba1.Text = "0";
            ba2.Text = "0";
            ba3.Text = "0";
            ba4.Text = "0";
            ba5.Text = "0";
            ba6.Text = "0";
            ba7.Text = "0";
            ba8.Text = "0";
            ba9.Text = "0";
            br1.Text = "0";
            br2.Text = "0";
            br3.Text = "0";
            br4.Text = "0";
            br5.Text = "0";
            br6.Text = "0";
            br7.Text = "0";
            br8.Text = "0";
            br9.Text = "0";
            inceput();
        }
        private void inceput()
        {
            Random random = new Random();
            int number = random.Next(1,10);
            if (number == 1)
                padure_a();
            else
            {
                if (number == 2)
                    cerb_a();
                else
                {
                    if (number == 3)
                        aventura_a();
                    else
                    {
                        if (number == 4)
                            insula_a();
                        else
                        {
                            if (number == 5)
                                span_a();
                            else
                            {
                                if (number == 6)
                                    erou_a();
                                else
                                {
                                    if (number == 7)
                                        gradina_a();
                                    else
                                    {
                                        if (number == 8)
                                            pasare_a();
                                        else
                                        {
                                            if (number == 9)
                                                prieteni_a();
                                            else
                                                provocare_a();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            Random random2 = new Random();
            int number2 = random.Next(1, 10);
            if (number2 == 1)
                padure_r();
            else
            {
                if (number2 == 2)
                    cerb_r();
                else
                {
                    if (number2 == 3)
                        aventura_r();
                    else
                    {
                        if (number2 == 4)
                            insula_r();
                        else
                        {
                            if (number2 == 5)
                                span_r();
                            else
                            {
                                if (number2 == 6)
                                    erou_r();
                                else
                                {
                                    if (number2 == 7)
                                        gradina_r();
                                    else
                                    {
                                        if (number2 == 8)
                                            pasare_r();
                                        else
                                        {
                                            if (number2 == 9)
                                                prieteni_r();
                                            else
                                                provocare_r();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        private void padure_a()
        {
            ba1.Text = "f";
            ba2.Text = "o";
            ba3.Text = "r";
            ba4.Text = "e";
            ba5.Text = "s";
            ba6.Text = "t";
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox2.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            ba1.Visible = true;
            ba6.Visible = true;
            albastru = padure;
        }
        private void padure_r()
        {
            br1.Text = "f";
            br2.Text = "o";
            br3.Text = "r";
            br4.Text = "e";
            br5.Text = "s";
            br6.Text = "t";
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;
            pictureBox13.Visible = true;
            pictureBox14.Visible = true;
            pictureBox15.Visible = true;
            br1.Visible = true;
            br6.Visible = true;
            rosu = padure;
        }
        private void cerb_a()
        {
            ba1.Text = "d";
            ba2.Text = "e";
            ba3.Text = "e";
            ba4.Text = "r";
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox2.Visible = true;
            pictureBox4.Visible = true;
            ba1.Visible = true;
            ba4.Visible = true;
            albastru = cerb;
        }
        private void cerb_r()
        {
            br1.Text = "d";
            br2.Text = "e";
            br3.Text = "e";
            br4.Text = "r";
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;
            pictureBox13.Visible = true;
            br1.Visible = true;
            br4.Visible = true;
            rosu = cerb;
        }
        private void aventura_a()
        {
            ba1.Text = "j";
            ba2.Text = "o";
            ba3.Text = "u";
            ba4.Text = "r";
            ba5.Text = "n";
            ba6.Text = "e";
            ba7.Text = "y";
            ba8.Text = "s";
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox2.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            pictureBox7.Visible = true;
            pictureBox8.Visible = true;
            ba1.Visible = true;
            ba8.Visible = true;
            albastru = aventura;
        }
        private void aventura_r()
        {
            br1.Text = "j";
            br2.Text = "o";
            br3.Text = "u";
            br4.Text = "r";
            br5.Text = "n";
            br6.Text = "e";
            br7.Text = "y";
            br8.Text = "s";
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;
            pictureBox13.Visible = true;
            pictureBox14.Visible = true;
            pictureBox15.Visible = true;
            pictureBox16.Visible = true;
            pictureBox17.Visible = true;
            br1.Visible = true;
            br8.Visible = true;
            rosu = aventura;
        }
        private void insula_a()
        {
            ba1.Text = "i";
            ba2.Text = "s";
            ba3.Text = "l";
            ba4.Text = "a";
            ba5.Text = "n";
            ba6.Text = "d";
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox2.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            ba1.Visible = true;
            ba6.Visible = true;
            albastru = insula;
        }
        private void insula_r()
        {
            br1.Text = "i";
            br2.Text = "s";
            br3.Text = "l";
            br4.Text = "a";
            br5.Text = "n";
            br6.Text = "d";
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;
            pictureBox13.Visible = true;
            pictureBox14.Visible = true;
            pictureBox15.Visible = true;
            br1.Visible = true;
            br6.Visible = true;
            rosu = insula;
        }
        private void span_a()
        {
            ba1.Text = "b";
            ba2.Text = "a";
            ba3.Text = "l";
            ba4.Text = "d";
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox2.Visible = true;
            pictureBox4.Visible = true;
            ba1.Visible = true;
            ba4.Visible = true;
            albastru = span;
        }
        private void span_r()
        {
            br1.Text = "b";
            br2.Text = "a";
            br3.Text = "l";
            br4.Text = "d";
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;
            pictureBox13.Visible = true;
            br1.Visible = true;
            br4.Visible = true;
            rosu = span;
        }
        private void erou_a()
        {
            ba1.Text = "h";
            ba2.Text = "e";
            ba3.Text = "r";
            ba4.Text = "o";
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox2.Visible = true;
            pictureBox4.Visible = true;
            ba1.Visible = true;
            ba4.Visible = true;
            albastru = erou;
        }
        private void erou_r()
        {
            br1.Text = "h";
            br2.Text = "e";
            br3.Text = "r";
            br4.Text = "o";
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;
            pictureBox13.Visible = true;
            br1.Visible = true;
            br4.Visible = true;
            rosu = erou;
        }
        private void gradina_a()
        {
            ba1.Text = "g";
            ba2.Text = "a";
            ba3.Text = "r";
            ba4.Text = "d";
            ba5.Text = "e";
            ba6.Text = "n";
            ba7.Text = "s";
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox2.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            pictureBox7.Visible = true;
            ba1.Visible = true;
            ba7.Visible = true;
            albastru = gradina;
        }
        private void gradina_r()
        {
            br1.Text = "g";
            br2.Text = "a";
            br3.Text = "r";
            br4.Text = "d";
            br5.Text = "e";
            br6.Text = "n";
            br7.Text = "s";
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;
            pictureBox13.Visible = true;
            pictureBox14.Visible = true;
            pictureBox15.Visible = true;
            pictureBox16.Visible = true;
            br1.Visible = true;
            br7.Visible = true;
            rosu = gradina;
        }
        private void pasare_a()
        {
            ba1.Text = "b";
            ba2.Text = "i";
            ba3.Text = "r";
            ba4.Text = "d";
            ba5.Text = "i";
            ba6.Text = "e";
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox2.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            ba1.Visible = true;
            ba6.Visible = true;
            albastru = pasare;
        }
        private void pasare_r()
        {
            br1.Text = "b";
            br2.Text = "i";
            br3.Text = "r";
            br4.Text = "d";
            br5.Text = "i";
            br6.Text = "e";
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;
            pictureBox13.Visible = true;
            pictureBox14.Visible = true;
            pictureBox15.Visible = true;
            br1.Visible = true;
            br6.Visible = true;
            rosu = pasare;
        }
        private void prieteni_a()
        {
            ba1.Text = "c";
            ba2.Text = "o";
            ba3.Text = "m";
            ba4.Text = "r";
            ba5.Text = "a";
            ba6.Text = "d";
            ba7.Text = "e";
            ba8.Text = "s";
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox2.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            pictureBox7.Visible = true;
            pictureBox8.Visible = true;
            ba1.Visible = true;
            ba8.Visible = true;
            albastru = prieteni;
        }
        private void prieteni_r()
        {
            br1.Text = "c";
            br2.Text = "o";
            br3.Text = "m";
            br4.Text = "r";
            br5.Text = "a";
            br6.Text = "d";
            br7.Text = "e";
            br8.Text = "s";
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;
            pictureBox13.Visible = true;
            pictureBox14.Visible = true;
            pictureBox15.Visible = true;
            pictureBox16.Visible = true;
            pictureBox17.Visible = true;
            br1.Visible = true;
            br8.Visible = true;
            rosu = prieteni;
        }
        private void provocare_a()
        {
            ba1.Text = "c";
            ba2.Text = "h";
            ba3.Text = "a";
            ba4.Text = "l";
            ba5.Text = "l";
            ba6.Text = "e";
            ba7.Text = "n";
            ba8.Text = "g";
            ba9.Text = "e";
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox2.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            pictureBox7.Visible = true;
            pictureBox8.Visible = true;
            pictureBox9.Visible = true;
            ba1.Visible = true;
            ba9.Visible = true;
            albastru = provocare;
        }
        private void provocare_r()
        {
            br1.Text = "c";
            br2.Text = "h";
            br3.Text = "a";
            br4.Text = "l";
            br5.Text = "l";
            br6.Text = "e";
            br7.Text = "n";
            br8.Text = "g";
            br9.Text = "e";
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;
            pictureBox13.Visible = true;
            pictureBox14.Visible = true;
            pictureBox15.Visible = true;
            pictureBox16.Visible = true;
            pictureBox17.Visible = true;
            pictureBox18.Visible = true;
            br1.Visible = true;
            br9.Visible = true;
            rosu = provocare;
        }
        void Gresit_a ()
        {
            if(ct1==0)
            {
                HAa_Cap.Visible = true;
            }
            else
            {
                if (ct1 == 1)
                    HAa_corp.Visible = true;
                else
                {
                    if (ct1 == 2)
                        HAa_ms.Visible = true;
                    else
                    {
                        if (ct1 == 3)
                            HAa_md.Visible = true;
                        else
                        {
                            if (ct1 == 4)
                                HAa_ps.Visible = true;
                            else
                            {
                                if (ct1 == 5)
                                    HAa_pd.Visible = true;
                                else
                                {
                                    HA_gata.Visible = true;
                                    Aa.Visible = false;
                                    Ba.Visible = false;
                                    Ca.Visible = false;
                                    Da.Visible = false;
                                    Ea.Visible = false;
                                    Fa.Visible = false;
                                    Ga.Visible = false;
                                    Ha.Visible = false;
                                    Ia.Visible = false;
                                    Ja.Visible = false;
                                    Ka.Visible = false;
                                    La.Visible = false;
                                    Ma.Visible = false;
                                    Na.Visible = false;
                                    Oa.Visible = false;
                                    Pa.Visible = false;
                                    Qa.Visible = false;
                                    Ra.Visible = false;
                                    Sa.Visible = false;
                                    Ta.Visible = false;
                                    Ua.Visible = false;
                                    Va.Visible = false;
                                    Wa.Visible = false;
                                    Xa.Visible = false;
                                    Ya.Visible = false;
                                    Za.Visible = false;
                                    Șa.Visible = false;
                                    Ța.Visible = false;
                                    button32.Visible = false;
                                    button33.Visible = false;
                                    button34.Visible = false;
                                }
                            }
                        }
                    }
                }
            }
            ct1++;
        }
        void Gresit_r()
        {
            if (ct2 == 0)
            {
                HAr_cap.Visible = true;
            }
            else
            {
                if (ct2 == 1)
                    HAr_corp.Visible = true;
                else
                {
                    if (ct2 == 2)
                        HAr_ms.Visible = true;
                    else
                    {
                        if (ct2 == 3)
                            HAr_md.Visible = true;
                        else
                        {
                            if (ct2 == 4)
                                HAr_ps.Visible = true;
                            else
                            {
                                if (ct2 == 5)
                                    HAr_pd.Visible = true;
                                else
                                {
                                    HA_gata2.Visible = true;
                                    button25.Visible = false;
                                    button24.Visible = false;
                                    button23.Visible = false;
                                    button22.Visible = false;
                                    button28.Visible = false;
                                    button21.Visible = false;
                                    button26.Visible = false;
                                    button27.Visible = false;
                                    button14.Visible = false;
                                    button15.Visible = false;
                                    button16.Visible = false;
                                    button17.Visible = false;
                                    button18.Visible = false;
                                    button19.Visible = false;
                                    button20.Visible = false;
                                    button1.Visible = false;
                                    button2.Visible = false;
                                    button3.Visible = false;
                                    button4.Visible = false;
                                    button5.Visible = false;
                                    button31.Visible = false;
                                    button30.Visible = false;
                                    button29.Visible = false;
                                    button9.Visible = false;
                                    button10.Visible = false;
                                    button11.Visible = false;
                                    button12.Visible = false;
                                    button13.Visible = false;
                                    button6.Visible = false;
                                    button7.Visible = false;
                                    button8.Visible = false;
                                }
                            }
                        }
                    }
                }
            }
            ct2++;
        }
        void Verif_Corect_a (string x)
        {
            int gas = 0;
            int i;
            //string ReferenceEqual;
            for(i=0; i<albastru.Length; i++)
            {
                if (x == albastru[i])
                {
                    gas = 1;
                    /*ReferenceEqual = "ba" + i;
                    foreach (Control control in Controls)
{
                        Button buton = control as Button;
                        if (ReferenceEqual==buton.Text)
                        {
                            buton.Visible = true;
                        }
                    }*/
                    if (ba1.Text == x && ba1.Visible == false)
                        ct3++;
                    if (ba2.Text == x && ba2.Visible == false)
                        ct3++;
                    if (ba3.Text == x && ba3.Visible == false)
                        ct3++;
                    if (ba4.Text == x && ba4.Visible == false)
                        ct3++;
                    if (ba5.Text == x && ba5.Visible == false)
                        ct3++;
                    if (ba6.Text == x && ba6.Visible == false)
                        ct3++;
                    if (ba7.Text == x && ba7.Visible == false)
                        ct3++;
                    if (ba8.Text == x && ba8.Visible == false)
                        ct3++;
                    if (ba9.Text == x && ba9.Visible == false)
                        ct3++;
                    if (ba1.Text == x)
                        ba1.Visible = true;
                    else
                    {
                        if (ba2.Text == x)
                            ba2.Visible = true;
                        else
                        {
                            if (ba3.Text == x)
                                ba3.Visible = true;
                            else
                            {
                                if (ba4.Text == x)
                                    ba4.Visible = true;
                                else
                                {
                                    if (ba5.Text == x)
                                        ba5.Visible = true;
                                    else
                                    {
                                        if (ba6.Text == x)
                                            ba6.Visible = true;
                                        else
                                        {
                                            if (ba7.Text == x)
                                                ba7.Visible = true;
                                            else
                                            {
                                                if (ba8.Text == x)
                                                    ba8.Visible = true;
                                                else
                                                {
                                                    if (ba9.Text == x)
                                                        ba9.Visible = true;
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
            if (gas == 0)
                Gresit_a();
            Gata_a();
        }
        void Verif_Corect_r(string x)
        {
            int gas = 0;
            int i;
            //string ReferenceEqual;
            for (i = 0; i < rosu.Length; i++)
            {
                if (x == rosu[i])
                {
                    gas = 1;
                    /*ReferenceEqual = "br" + i;
                    foreach (Control control in Controls)
                    {
                        Button buton = control as Button;
                        if (ReferenceEqual == buton.Text)
                        {
                            buton.Visible = true;
                        }
                    }*/
                    if (br1.Text == x && br1.Visible == false)
                        ct4++;
                    if (br2.Text == x && br2.Visible == false)
                        ct4++;
                    if (br3.Text == x && br3.Visible == false)
                        ct4++;
                    if (br4.Text == x && br4.Visible == false)
                        ct4++;
                    if (br5.Text == x && br5.Visible == false)
                        ct4++;
                    if (br6.Text == x && br6.Visible == false)
                        ct4++;
                    if (br7.Text == x && br7.Visible == false)
                        ct4++;
                    if (br8.Text == x && br8.Visible == false)
                        ct4++;
                    if (br9.Text == x && br9.Visible == false)
                        ct4++;
                    if (br1.Text == x)
                        br1.Visible = true;
                    else
                    {
                        if (br2.Text == x)
                            br2.Visible = true;
                        else
                        {
                            if (br3.Text == x)
                                br3.Visible = true;
                            else
                            {
                                if (br4.Text == x)
                                    br4.Visible = true;
                                else
                                {
                                    if (br5.Text == x)
                                        br5.Visible = true;
                                    else
                                    {
                                        if (br6.Text == x)
                                            br6.Visible = true;
                                        else
                                        {
                                            if (br7.Text == x)
                                                br7.Visible = true;
                                            else
                                            {
                                                if (br8.Text == x)
                                                    br8.Visible = true;
                                                else
                                                {
                                                    if (br9.Text == x)
                                                        br9.Visible = true;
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
            if (gas == 0)
                Gresit_r();
            Gata_r();
            if(ct3 == (albastru.Length - 2) && ct4 == (rosu.Length - 2))
            {
                btn101.Text = "Congratulations! Together, you saved Harap-Alb!";
                btn101.Visible = true;
                btn102.Visible = true;
                btn103.Visible = true;
            }
            /*if(ct3 == (albastru.Length - 2)  && ct4 != (rosu.Length - 2))
            {
                btn101.Text = "Congratulations, Player 1! You saved Harap-Alb!";
                btn101.Visible = true;
                btn102.Visible = true;
                btn103.Visible = true;
            }
            if (ct3 != (albastru.Length - 2) && ct4 == (rosu.Length - 2))
            {
                btn101.Text = "Congratulations, Player 2! You saved Harap-Alb!";
                btn101.Visible = true;
                btn102.Visible = true;
                btn103.Visible = true;
            }*/
        }
        private void Gata_a()
        {
            if(ct3==(albastru.Length-2))
            {
                Aa.Enabled = false;
                Ba.Enabled = false;
                Ca.Enabled = false;
                Da.Enabled = false;
                Ea.Enabled = false;
                Fa.Enabled = false;
                Ga.Enabled = false;
                Ha.Enabled = false;
                Ia.Enabled = false;
                Ja.Enabled = false;
                Ka.Enabled = false;
                La.Enabled = false;
                Ma.Enabled = false;
                Na.Enabled = false;
                Oa.Enabled = false;
                Pa.Enabled = false;
                Qa.Enabled = false;
                Ra.Enabled = false;
                Sa.Enabled = false;
                Ta.Enabled = false;
                Ua.Enabled= false;
                Va.Enabled = false;
                Wa.Enabled = false;
                Xa.Enabled = false;
                Ya.Enabled = false;
                Za.Enabled = false;
                Șa.Enabled = false;
                Ța.Enabled = false;
                button32.Enabled = false;
                button33.Enabled = false;
                button34.Enabled = false;
            }
        }
        private void Gata_r()
        {
            if(ct4==(rosu.Length-2))
            {
                button25.Enabled = false;
                button24.Enabled = false;
                button23.Enabled = false;
                button22.Enabled = false;
                button28.Enabled = false;
                button21.Enabled = false;
                button26.Enabled = false;
                button27.Enabled = false;
                button14.Enabled = false;
                button15.Enabled = false;
                button16.Enabled = false;
                button17.Enabled = false;
                button18.Enabled = false;
                button19.Enabled = false;
                button20.Enabled = false;
                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button31.Enabled = false;
                button30.Enabled = false;
                button29.Enabled = false;
                button9.Enabled = false;
                button10.Enabled = false;
                button11.Enabled = false;
                button12.Enabled = false;
                button13.Enabled = false;
                button6.Enabled = false;
                button7.Enabled = false;
                button8.Enabled = false;
            }
        }
        private void Ea_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("e");
            Ea.Visible = false;
        }

        private void Da_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("d");
            Da.Visible = false;
        }

        private void Ca_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("c");
            Ca.Visible = false;
        }

        private void Ba_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("b");
            Ba.Visible = false;
        }

        private void Aa_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("a");
            Aa.Visible = false;
        }

        private void Fa_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("f");
            Fa.Visible = false;
        }

        private void Ga_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("g");
            Ga.Visible = false;
        }

        private void Ha_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("h");
            Ha.Visible = false;
        }

        private void Ia_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("i");
            Ia.Visible = false;
        }

        private void Ja_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("j");
            Ja.Visible = false;
        }

        private void Ka_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("k");
            Ka.Visible = false;
        }

        private void La_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("l");
            La.Visible = false;
        }

        private void Ma_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("m");
            Ma.Visible = false;
        }

        private void Na_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("n");
            Na.Visible = false;
        }

        private void Oa_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("o");
            Oa.Visible = false;
        }

        private void Pa_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("p");
            Pa.Visible = false;
        }

        private void Qa_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("q");
            Qa.Visible = false;
        }

        private void Ra_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("r");
            Ra.Visible = false;
        }

        private void Sa_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("s");
            Sa.Visible = false;
        }

        private void Șa_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("ș");
            Șa.Visible = false;
        }

        private void Ta_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("t");
            Ta.Visible = false;
        }

        private void Ța_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("ț");
            Ța.Visible = false;
        }

        private void Ua_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("u");
            Ua.Visible = false;
        }

        private void Va_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("v");
            Va.Visible = false;
        }

        private void Wa_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("w");
            Wa.Visible = false;
        }

        private void Xa_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("x");
            Xa.Visible = false;
        }

        private void Ya_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("y");
            Ya.Visible = false;
        }

        private void Za_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("z");
            Za.Visible = false;
        }

        private void button25_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("e");
            button25.Visible = false;
        }

        private void button24_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("d");
            button24.Visible = false;
        }

        private void button23_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("c");
            button23.Visible = false;
        }

        private void button22_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("b");
            button22.Visible = false;
        }

        private void button28_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("a");
            button28.Visible = false;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("f");
            button21.Visible = false;
        }

        private void button26_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("g");
            button26.Visible = false;
        }

        private void button27_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("h");
            button27.Visible = false;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("i");
            button14.Visible = false;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("j");
            button15.Visible = false;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("k");
            button16.Visible = false;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("l");
            button17.Visible = false;
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("m");
            button18.Visible = false;
        }

        private void button19_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("n");
            button19.Visible = false;
        }

        private void button20_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("o");
            button20.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("p");
            button1.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("q");
            button2.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("r");
            button3.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("s");
            button4.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("ș");
            button5.Visible = false;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("t");
            button9.Visible = false;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("ț");
            button10.Visible = false;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("u");
            button11.Visible = false;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("v");
            button12.Visible = false;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("w");
            button13.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("x");
            button6.Visible = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("y");
            button7.Visible = false;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("z");
            button8.Visible = false;
        }

        private void button34_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("î");
            button34.Visible = false;
        }

        private void button33_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("â");
            button33.Visible = false;
        }

        private void button32_Click(object sender, EventArgs e)
        {
            Verif_Corect_a("ă");
            button32.Visible = false;
        }

        private void button31_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("î");
            button31.Visible = false;
        }

        private void button30_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("â");
            button30.Visible = false;
        }

        private void button29_Click(object sender, EventArgs e)
        {
            Verif_Corect_r("ă");
            button29.Visible = false;
        }
        private void btn102_Click(object sender, EventArgs e)
        {
            HangmanTrialForm f = new HangmanTrialForm();
            this.Close();
            f.Show();
        }

        private void btn103_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
