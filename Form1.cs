using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace Tic_Tac
{
    public partial class Form1 : Form
    {
        public bool isGameOver = false;
        public bool s = true;
        enum EnWinner {Player1,Player2,Draw,GameInProgress}
       
        public Button[,] but;
        public Form1()
        {
            InitializeComponent();
            but = new Button[,] {
            { b00, b01, b02 },
            { b10, b11, b12 },
            { b20, b21, b22 }
        };
            label5.Text= EnWinner.GameInProgress.ToString();
        }
        void Change(Button b)
        {
            if (label1.Text == "Player1")
            {
                b.Text = "X";
               
                b.Enabled = false;
                label1.Text = "Player2";
            }
            else
            {
                b.Text = "O";
               
                b.Enabled = false;
                label1.Text = "Player1";
            }
            int diag = 0;
            int diag1 = 0;
            int diag2 = 0;
            int diag3 = 0;
            for (int k = 0; k < 3;k++)
            {
                int coloum = 0;
                int coloum1 = 0;
                int line = 0;
                int line1 = 0;
                for (int j = 0; j < 3; j++)
                {

                    if (but[k,j].Text == "X")
                    {
                        line++;
                    }
                    else if(but[k, j].Text == "O")
                    {
                        line1++;
                    }

                    if (but[j, k].Text == "X")
                    {
                        coloum++;

                    }
                    else if (but[j, k].Text == "O")
                    {
                        coloum1++;
                    }
                    if (k == j)
                    {
                        if (but[k, j].Text == "X")
                        {
                            diag++;
                        }
                        else if (but[k, j].Text == "O")
                        {
                            diag1++;
                        }
                    }
                    if (k + j == 2)
                    {
                        if (but[k, j].Text == "X")
                        {
                            diag2++;
                        }
                        else if (but[k, j].Text == "O")
                        {
                            diag3++;
                        }
                    }
                }
                if (line== 3 || coloum == 3 || diag == 3 || diag3 == 3)
                {
             
                    isGameOver = true;
                    label5.Text=EnWinner.Player1.ToString();
                    
                }
                if (line1 == 3 || coloum1 == 3 || diag1 == 3 || diag2 == 3)
                {

                    isGameOver = true;
                    label5.Text = EnWinner.Player2.ToString();

                }

               
               
                Disable();
                
            
         
            }
           
          
         

            int i = 0;
            foreach (Control c in Controls)
            {
                if (c is Button l && (l.Text == "X" || l.Text == "O"))
                {
                    i++;
                    if (i == 9)
                    {
                        s = false;
                    }
                }
            }
            if (!s)
            {
                MessageBox.Show("Game Over");
                label5.Text=EnWinner.Draw.ToString();
            }






        }

     public void Disable()
        {
            if (isGameOver)
            {
                MessageBox.Show("Game Over");
                foreach (Control c in Controls)
                {
                    if (c is Button)
                    {
                        c.Enabled = false;
                    }
                }
            }
            button1.Enabled = true;

        }
        private void b00_Click(object sender, EventArgs e)
        {
            Change((Button)sender);
        }

        private void b01_Click(object sender, EventArgs e)
        {
            Change((Button)sender);
        }

        private void b02_Click(object sender, EventArgs e)
        {
            Change((Button)sender);
        }

        private void b10_Click(object sender, EventArgs e)
        {
            Change((Button)sender);
        }

        private void b11_Click(object sender, EventArgs e)
        {
            Change((Button)sender);
        }

        private void b12_Click(object sender, EventArgs e)
        {
            Change((Button)sender);
        }

        private void b20_Click(object sender, EventArgs e)
        {
            Change((Button)sender); 
        }

        private void b21_Click(object sender, EventArgs e)
        {
            Change((Button)sender);
        }

        private void b22_Click(object sender, EventArgs e)
        {
            Change((Button)sender);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color Black = Color.FromArgb(255, 0, 0, 0);
            Pen Pen = new Pen(Black);
            Pen.Width = 10;
            Pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            Pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            e.Graphics.DrawLine(Pen, 370, 100, 370, 280);
            e.Graphics.DrawLine(Pen, 500, 100, 500, 280);

            e.Graphics.DrawLine(Pen, 190, 155, 650, 155);
            e.Graphics.DrawLine(Pen, 190, 210, 650, 210);
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            Application.Restart();
            Environment.Exit(0);

        }
    }
}
