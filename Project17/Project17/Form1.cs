using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Project17
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_DragDrop(object sender, DragEventArgs e)
        {
            label1.Text = "Файл видалився";
            foreach (string file in (string[])e.Data.GetData(DataFormats.FileDrop))
            {
                File.Delete(file);
            }
        }

        private void panel1_DragEnter(object sender, DragEventArgs e)
        {
           if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                label1.Text = "Відпустіть мишку";
                e.Effect = DragDropEffects.Move;
            }
        }

        private void panel1_DragLeave(object sender, EventArgs e)
        {
            label1.Text = "";
        }

        private void panel2_DragDrop(object sender, DragEventArgs e)
        {
            List<string> paths = new List<string>();
            foreach (string obj in (string[])e.Data.GetData(DataFormats.FileDrop))
                if (Directory.Exists(obj))
                    paths.AddRange(Directory.GetFiles(obj, "*.*", SearchOption.AllDirectories));
                else
                    paths.Add(obj);
            label3.Text = string.Join("\r\n", paths);
        }

        private void panel2_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                label2.Text = "Відпустіть мишку";
                e.Effect = DragDropEffects.Move;
            }
        }

        private void panel2_DragLeave(object sender, EventArgs e)
        {

            label2.Text = "Перемістить сюди мишку";
        }

        private void panel3_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();
            file.Title = "Вкажіть який небудь файл";
            file.InitialDirectory = @"C:\Users\Zver\Desktop\Ноа";
            if(file.ShowDialog() == DialogResult.OK)
            {
                label5.Text = file.FileName;
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            Pen pen = new Pen(Color.DarkBlue);
            e.Graphics.DrawRectangle(pen, 0, 0, panel3.Width - 1, panel3.Height - 1);
        }
        private void pictureBox2_DragDrop(object sender, DragEventArgs e)
        {
            pictureBox2.Image = (Image)e.Data.GetData(DataFormats.Bitmap);
        }

        private void pictureBox2_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox2.AllowDrop = true;
        }

        private void pictureBox1_MouseDown_1(object sender, MouseEventArgs e)
        {
            pictureBox1.DoDragDrop(pictureBox1.Image, DragDropEffects.Copy);
        }
    }
}
