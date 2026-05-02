using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project10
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
            int rows = 5;
            int colums = 7;

            dataGridView1.RowCount = rows; 
            dataGridView1.ColumnCount = colums;

            string[] day = {"ПН" , "ВТ" , "СР" , "ЧТ" , "ПТ" , "СБ" , "ВС"};
            for (int i = 0; i < colums; i++)
            {
                dataGridView1.Columns[i].HeaderText = day[i];
            }
            int[,] calendars = new int[rows, colums];
            int a = 1;

            for(int j = 0; j < rows; j++)
            {
                for (int u = 0; u < colums; u++)
                {
                    if (a <= 31)
                    {
                        calendars[j, u] = a;
                        a++;
                    }
                }
            }
            for (int j = 0; j < rows; j++)
            {
                for (int u = 0; u < colums; u++)
                {
                    dataGridView1.Rows[j].Cells[u].Value = calendars[j, u];
                }
            }

            for (int i = 0; i < rows; i++)
            {
                dataGridView1.Rows[i].Cells[5].Style.BackColor = Color.Red;
                dataGridView1.Rows[i].Cells[6].Style.BackColor = Color.Red;
            }

        }
    }
}
