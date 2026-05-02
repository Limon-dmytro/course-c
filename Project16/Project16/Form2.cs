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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            richTextBox1.Text = "Tvit — це сучасна агенція нерухомості, яка надає повний спектр послуг у сфері купівлі, продажу та оренди житлової і комерційної нерухомості. Ми орієнтуємося на потреби клієнтів, пропонуючи індивідуальні рішення та професійний супровід на кожному етапі угоди.\r\n\r\nОсновною перевагою Tvit є поєднання інноваційних технологій та досвіду фахівців, що дозволяє швидко знаходити найкращі варіанти відповідно до запитів клієнтів. Ми ретельно перевіряємо об’єкти нерухомості, забезпечуємо юридичну підтримку та гарантуємо прозорість усіх процесів.\r\n\r\nКоманда Tvit прагне створити комфортні умови співпраці, де кожен клієнт відчуває довіру та впевненість у результаті. Ми постійно вдосконалюємо наш сервіс, впроваджуємо нові підходи та слідкуємо за тенденціями ринку нерухомості.\r\n\r\nОбираючи Tvit, клієнти отримують надійного партнера, який допомагає реалізувати житлові та інвестиційні цілі швидко, безпечно та ефективно.";
               
        }

        private void Form2_Load(object sender, EventArgs e)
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
    }
}
