using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a, b;
            if (int.TryParse(textBox1.Text, out a) && int.TryParse(textBox2.Text, out b))
            {
                if (a > b)
                {
                    textBox3.Text = "Перше число більше другого";
                }
                else if (a < b)
                {
                    textBox3.Text = "Перше число менше другого";
                }
                else
                {
                    textBox3.Text = "Рівні";
                }
            }
            else
            {
                textBox3.Text = "Помилка!";
            }
        }
    }
}
