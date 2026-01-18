using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Trailer
{
    public partial class Trailerul : Form
    {
        int T;
        public Trailerul()
        {
            InitializeComponent();
            this.Left = -11;
            this.Top = 0;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            string cale = Path.GetDirectoryName(Path.GetDirectoryName(Environment.CurrentDirectory)) + "\\Resources\\Harap-Alb_trailer.mp4";
            axWindowsMediaPlayer1.URL = cale;
            axWindowsMediaPlayer1.Ctlcontrols.play();
            T = 212;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            T--;
            if(T==0)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer1.Stop();
            }
        }
    }
}
