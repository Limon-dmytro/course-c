using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkBox1 = (CheckBox)sender;
        if (checkBox1.Checked == true)
            {
                MessageBox.Show("Прапорець " + checkBox1.Text + " Відмічено");
            }
        else
            {
                MessageBox.Show("Прапорець " + checkBox1.Text + " Не відмічено");
            }

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton1 = (RadioButton)sender;
            if (radioButton1.Checked)
            {
                MessageBox.Show("Ви обрали " + radioButton1.Text);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox2.Items.Add("Парагвай");
            comboBox1.Items.AddRange(new string[] { "Уругвай", "Еквадор" });
            comboBox3.Items.Insert(0, "Болівія");
        }
    }
}
