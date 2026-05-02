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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
            Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n = 10, m = 5, c = 1;//

            double[,] mas = new double[m, n];// масив
            Random rand = new Random(); // змінна яка приймає рандомні значення
            dataGridView1.ColumnCount = m;// кількість колонок в таблиці
            dataGridView1.RowCount = n; // кількість рядків
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    mas[j, i] = c++; // перевірочне заповнення масиву
                    mas[j, i] = rand.Next(-100, 100); // заповнюємо масив

                }
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = mas[j, i];//вивід масиву
                }
            }
        }
    }
}
