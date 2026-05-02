using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Project16
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            comboBox1.Items.AddRange(new string[] {"Київ", "Львів", "Дніпро", "Одеса", "Харків", "Хмельницький", "Вінниця" });
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            domainUpDown1.Items.AddRange(new string[] { "Київська", "Дніпропетровська", "Львівська", "Харківська", "Одеська", "Хмельницька", "Вінницька" });
            trackBar1.Scroll += trackBar1_Scroll;
            button1.Click += button1_Click;
            monthCalendar1.AddBoldedDate(new DateTime(2026, 03, 21));
            monthCalendar1.AddBoldedDate(new DateTime(2026, 03, 22));
            monthCalendar1.AddAnnuallyBoldedDate(new DateTime(2026, 03, 25));
            monthCalendar1.AddMonthlyBoldedDate(new DateTime(2026, 03, 30));
            monthCalendar1.DateChanged += monthCalendar1_DateChanged;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
            CheckBox chekBox1 = (CheckBox)sender;
        if (chekBox1.Checked == true)
            { MessageBox.Show("Ви обрали " + chekBox1.Text); }
        else
            { MessageBox.Show("Ви прибрали " + chekBox1.Text); }
           
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            
            RadioButton radioButton1 = (RadioButton)sender;
            if (radioButton1.Checked)
            {
                MessageBox.Show("Ви обрали " + radioButton1.Text);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedState = comboBox1.SelectedItem.ToString();
            MessageBox.Show(selectedState);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chekBox2 = (CheckBox)sender;
            if (chekBox2.Checked == true)
            { MessageBox.Show("Ви обрали " + chekBox2.Text); }
            else
            { MessageBox.Show("Ви прибрали " + chekBox2.Text); }

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chekBox3 = (CheckBox)sender;
            if (chekBox3.Checked == true)
            { MessageBox.Show("Ви обрали " + chekBox3.Text); }
            else
            { MessageBox.Show("Ви прибрали " + chekBox3.Text); }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton2 = (RadioButton)sender;
            if (radioButton2.Checked)
            {
                MessageBox.Show("Ви обрали " + radioButton2.Text);
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton3 = (RadioButton)sender;
            if (radioButton3.Checked)
            {
                MessageBox.Show("Ви обрали " + radioButton3.Text);
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            label6.Text = String.Format("Поточна ціна: {0} мільйонів", trackBar1.Value);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Для першої кнопки
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.UseVisualStyleBackColor = false;
            button1.BackColor = Color.WhiteSmoke;
            button1.ForeColor = Color.Black;
            button1.BackColor = Color.Gainsboro;
            button1.FlatAppearance.MouseOverBackColor = Color.WhiteSmoke;
            button1.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            int radius = 15;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(button1.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(button1.Width - radius, button1.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, button1.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();

            button1.Region = new Region(path);


            // Для другої кнопки
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button2.UseVisualStyleBackColor = false;
            button2.BackColor = Color.WhiteSmoke;
            button2.ForeColor = Color.Black;
            button2.BackColor = Color.Gainsboro;
            button2.FlatAppearance.MouseOverBackColor = Color.WhiteSmoke;
            button2.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            int radiusm = 15;
            GraphicsPath paths = new GraphicsPath();
            paths.AddArc(0, 0, radiusm, radiusm, 180, 90);
            paths.AddArc(button2.Width - radiusm, 0, radiusm, radiusm, 270, 90);
            paths.AddArc(button2.Width - radiusm, button2.Height - radiusm, radiusm, radiusm, 0, 90);
            paths.AddArc(0, button2.Height - radiusm, radiusm, radiusm, 90, 90);
            paths.CloseAllFigures();

            button2.Region = new Region(paths);



            // Для третьої кнопки
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;
            button3.UseVisualStyleBackColor = false;
            button3.BackColor = Color.WhiteSmoke;
            button3.ForeColor = Color.Black;
            button3.BackColor = Color.Gainsboro;
            button3.FlatAppearance.MouseOverBackColor = Color.WhiteSmoke;
            button3.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            int radi = 15;
            GraphicsPath pat = new GraphicsPath();
            pat.AddArc(0, 0, radi, radi, 180, 90);
            pat.AddArc(button3.Width - radi, 0, radi, radi, 270, 90);
            pat.AddArc(button3.Width - radi, button2.Height - radi, radi, radi, 0, 90);
            pat.AddArc(0, button3.Height - radi, radi, radi, 90, 90);
            pat.CloseAllFigures();

            button3.Region = new Region(pat);


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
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
            List<string> row = new List<string>();
            int colIndex = 0;
            for (double i = -10; i <= 10; i += 0.5)
            {
                dataGridView1.Columns.Add("col" + colIndex, "Число");
                row.Add(i.ToString("F1"));
                colIndex++;
            }
            dataGridView1.Rows.Add(row.ToArray());
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            label8.Text = String.Format("Ви забронювали покупку на цю дату: {0}", e.Start.ToLongDateString());
        }
    }
    
}
