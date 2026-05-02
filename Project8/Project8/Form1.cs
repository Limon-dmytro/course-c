using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a;
            if (int.TryParse(textBox1.Text, out a))
            {
                if (a < 0)
                {
                    textBox2.Text = "Краще вдягтись тепліше";
                }
                else if (a == 0)
                {
                    textBox2.Text = "Збалансований одяг";
                }
                else if (a > 0)
                {
                    textBox2.Text = "Легкий одяг";
                }  
            }
            else
            {
                textBox2.Text = "Помилка!";
            }

        }
    }
}
