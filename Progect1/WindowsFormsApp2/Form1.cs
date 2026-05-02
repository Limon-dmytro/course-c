using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath qp = new
                System.Drawing.Drawing2D.GraphicsPath();

            Point[] mp = new Point[6];
            mp[0] = new Point(200, 0);
            mp[1] = new Point(400, 100);
            mp[2] = new Point(400, 300);
            mp[3] = new Point(200, 400);
            mp[4] = new Point(0, 300);
            mp[5] = new Point(0, 100);
            qp.AddPolygon(mp);
            Region rg = new Region(qp);
            this.Region = rg;
        }
    }
}
//Завдання 2
