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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ShowDialog();
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            chart1.Series[0].Points.Clear();

            int n = 1000;
            const double pi = 3.14;
            double[] X1 = new double[n];//
            double[] F1 = new double[n];//
                                        //оголошуємо кількість стовпців та рядків в таблице
            dataGridView1.RowCount = n;//
            dataGridView1.ColumnCount = 2;
            X1[0] = -5;
            for (int i = 1; i < n; i++)
            { X1[i] = X1[i - 1] + 0.01; }
            for (int i = 0; i < n; i++)//Заповнюємо масив значеннями функції Растригина
            { F1[i] = 10 + Math.Pow(X1[i], 2) - 10 * Math.Cos(2 * pi * X1[i]); }
            for (int ii = 0; ii < n; ii++) // заполняем таблицу Х и У
            {
                dataGridView1.Rows[ii].Cells[0].Value = X1[ii];
                dataGridView1.Rows[ii].Cells[1].Value = F1[ii];
            }
            for (int i = 0; i < n; i++) // рисуем график
            { chart1.Series[0].Points.AddXY(X1[i], F1[i]); }
        }
    }
}
