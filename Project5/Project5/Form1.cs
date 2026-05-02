using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project5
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
            textBox1.Text = label4.Text;
            label5.Text = textBox3.Text;
            textBox2.Text = "World";
            richTextBox1.Text = "Програмування - процес проектування, написання, зневадження і підтримки комп'ютерних програм.Програмування поєднує в собі елементи інжинерії(існує навіть відповідна галузь інженерії - програмна інженерія, англ. software engineering), фундоментальних наук(перш за все математики) і мистецтва.";
            int a = 10;
            float b = 5.5f;
            char c = '+';
            textBox4.Text = a.ToString();
            textBox5.Text = b.ToString();
            textBox6.Text = c.ToString();

        }
    }
}
