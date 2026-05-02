using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide(); 
            Form2 form1 = new Form2(); 
            form1.ShowDialog(); 
            Close(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Hide();
            Form3 form1 = new Form3(); 
            form1.ShowDialog(); 
            Close(); 
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
