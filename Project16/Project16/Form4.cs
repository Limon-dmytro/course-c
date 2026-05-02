using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;


namespace Project16
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            chart1.Series.Clear();

            var series = new System.Windows.Forms.DataVisualization.Charting.Series();
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            Random rnd = new Random();
            for (double x = -10; x <= 10; x += 0.5)
            {
                double y = Math.Pow(x + 3, 2);
                y += rnd.Next(-5, 6);
                series.Points.AddXY(x, y);
            }
            chart1.Series.Add(series);
        }

        private void Form4_Load(object sender, EventArgs e)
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

        private void button3_Click(object sender, EventArgs e)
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
    }
}
