using System.Drawing;
using System.Drawing.Imaging;

namespace Fiqur
{
    public partial class Form1 : Form
    {
        Bitmap bmp;
        Bitmap tempBmp;
        Graphics g;
        Point p1;
        bool cizilir = false;
        Pen pen = new Pen(Color.Black, 3);

        public Form1()
        {
            InitializeComponent();

            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            pictureBox1.Image = bmp;

            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;

            comboBox2.SelectedIndexChanged += (s, e) =>
            {
                switch (comboBox2.SelectedIndex)
                {
                    case 0:
                        pen.Color = Color.Black;
                        break;
                    case 1:
                        pen.Color = Color.Red;
                        break;
                    case 2:
                        pen.Color = Color.Blue;
                        break;
                    case 3:
                        pen.Color = Color.Green;
                        break;
                }
            };

            pictureBox1.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    cizilir = true;
                    p1 = e.Location;
                    tempBmp = (Bitmap)bmp.Clone();
                }
            };

            pictureBox1.MouseMove += (s, e) =>
            {
                if (cizilir && tempBmp != null)
                {
                    Bitmap onizleme = (Bitmap)tempBmp.Clone();
                    Graphics gr = Graphics.FromImage(onizleme);
                    FiqurCek(gr, p1, e.Location);
                    pictureBox1.Image = onizleme;
                }
            };

            pictureBox1.MouseUp += (s, e) =>
            {
                if (cizilir)
                {
                    cizilir = false;
                    FiqurCek(g, p1, e.Location);
                    pictureBox1.Image = bmp;
                    if (tempBmp != null)
                    {
                        tempBmp.Dispose();
                        tempBmp = null;
                    }
                }
            };
        }

        void FiqurCek(Graphics gr, Point baslangic, Point son)
        {
            int x = Math.Min(baslangic.X, son.X);
            int y = Math.Min(baslangic.Y, son.Y);
            int en = Math.Abs(baslangic.X - son.X);
            int hundurluk = Math.Abs(baslangic.Y - son.Y);

            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    gr.DrawRectangle(pen, x, y, en, hundurluk);
                    break;
                case 1:
                    gr.DrawEllipse(pen, x, y, en, hundurluk);
                    break;
                case 2:
                    gr.DrawLine(pen, baslangic, son);
                    break;
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            pen.Width = trackBar1.Value;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult cavab = MessageBox.Show("Təmizlənsin?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cavab == DialogResult.Yes)
            {
                g.Clear(Color.White);
                pictureBox1.Image = bmp;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format = ImageFormat.Png;
                if (saveFileDialog1.FilterIndex == 2)
                {
                    format = ImageFormat.Jpeg;
                }
                bmp.Save(saveFileDialog1.FileName, format);
                MessageBox.Show("Image saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}