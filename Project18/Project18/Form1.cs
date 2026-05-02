using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project18
{
    public partial class Form1 : Form
    {
        int cash = 100;

        int cash_2;

        int y = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cash_2 = cash;
            if (cash == 0)
            {
                MessageBox.Show("You lose");
                this.Close();
            }
            label4.Text = System.Convert.ToString(cash);
            dvig1.Enabled = true;
            dvig2.Enabled = true;
            dvig3.Enabled = true;
            stop1.Enabled = true;
            stop2.Enabled = true;
            stop3.Enabled = true;
        }

        private void dvig1_Tick(object sender, EventArgs e)
        {
            Random rand = new Random();
            int dig = rand.Next(8);
            label1.Text = System.Convert.ToString(dig);
        }

        private void dvig2_Tick(object sender, EventArgs e)
        {
            Random rand = new Random();
            int dig = rand.Next(8);
            label2.Text = System.Convert.ToString(dig);
        }

        private void dvig3_Tick(object sender, EventArgs e)
        {
            Random rand = new Random();
            int dig = rand.Next(8);
            label3.Text = System.Convert.ToString(dig);
        }

        private void stop1_Tick(object sender, EventArgs e)
        {
            dvig1.Enabled = false;
            stop1.Enabled = false;
        }

        private void stop2_Tick(object sender, EventArgs e)
        {
            dvig2.Enabled = false;
            stop2.Enabled = false;
        }

        private void stop3_Tick(object sender, EventArgs e)
        {
            dvig3.Enabled = false;
            stop3.Enabled = false;
            if ((label1.Text == "1") && (label2.Text == "1") && (label3.Text != "1"))
            {
                MessageBox.Show("You win $100");
                cash += 100;
            }
            if ((label1.Text == "2") && (label2.Text == "2") && (label3.Text != "2"))
            {
                MessageBox.Show("You win $200");
                cash += 200;
            }
            if ((label1.Text == "3") && (label2.Text == "3") && (label3.Text != "3"))
            {
                MessageBox.Show("You win $300");
                cash += 300;
            }
            if ((label1.Text == "4") && (label2.Text == "4") && (label3.Text != "4"))
            {
                MessageBox.Show("You win $400");
                cash += 400;
            }
            if ((label1.Text == "5") && (label2.Text == "5") && (label3.Text != "5"))
            {
                MessageBox.Show("You win $500");
                cash += 500;
            }
            if ((label1.Text == "6") && (label2.Text == "6") && (label3.Text != "6"))
            {
                MessageBox.Show("You win $600");
                cash += 600;
            }
            if ((label1.Text == "7") && (label2.Text == "7") && (label3.Text != "7"))
            {
                MessageBox.Show("You win $700");
                cash += 700;
            }

            //---------------------------------------------------------------------------

            if ((label1.Text == "1") && (label2.Text == "1") && (label3.Text != "1"))
            {
                MessageBox.Show("You win $100");
                cash += 100;
            }
            if ((label1.Text == "2") && (label2.Text == "2") && (label3.Text != "2"))
            {
                MessageBox.Show("You win $200");
                cash += 200;
            }
            if ((label1.Text == "3") && (label2.Text == "3") && (label3.Text != "3"))
            {
                MessageBox.Show("You win $300");
                cash += 300;
            }
            if ((label1.Text == "4") && (label2.Text == "4") && (label3.Text != "4"))
            {
                MessageBox.Show("You win $400");
                cash += 400;
            }
            if ((label1.Text == "5") && (label2.Text == "5") && (label3.Text != "5"))
            {
                MessageBox.Show("You win $500");
                cash += 500;
            }
            if ((label1.Text == "6") && (label2.Text == "6") && (label3.Text != "6"))
            {
                MessageBox.Show("You win $600");
                cash += 600;
            }
            if ((label1.Text == "7") && (label2.Text == "7") && (label3.Text != "7"))
            {
                MessageBox.Show("You win $700");
                cash += 700;
            }

            //--------------------------------------------------------------------------

            if ((label1.Text == "1") && (label2.Text == "1") && (label3.Text != "1"))
            {
                MessageBox.Show("You win $1000");
                cash += 1000;
            }
            if ((label1.Text == "2") && (label2.Text == "2") && (label3.Text != "2"))
            {
                MessageBox.Show("You win $2000");
                cash += 2000;
            }
            if ((label1.Text == "3") && (label2.Text == "3") && (label3.Text != "3"))
            {
                MessageBox.Show("You win $3000");
                cash += 3000;
            }
            if ((label1.Text == "4") && (label2.Text == "4") && (label3.Text != "4"))
            {
                MessageBox.Show("You win $4000");
                cash += 4000;
            }
            if ((label1.Text == "5") && (label2.Text == "5") && (label3.Text != "5"))
            {
                MessageBox.Show("You win $5000");
                cash += 5000;
            }
            if ((label1.Text == "6") && (label2.Text == "6") && (label3.Text != "6"))
            {
                MessageBox.Show("You win $6000");
                cash += 6000;
            }
            if ((label1.Text == "7") && (label2.Text == "7") && (label3.Text != "7"))
            {
                MessageBox.Show("You win $70000");
                cash += 70000;
            }
            if ((label1.Text == "7") || (label2.Text == "7") || (label3.Text != "7"))
            {
                MessageBox.Show("You win $10");
                cash += 10;
            }
            y++;
            if (cash_2 == cash)
            {
                cash -= 10;
            }
            label4.Text = System.Convert.ToString(cash);
            label5.Text = System.Convert.ToString(y);

        }
    }
}
            
