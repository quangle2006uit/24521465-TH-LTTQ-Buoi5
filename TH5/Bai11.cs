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

namespace TH5
{
    public partial class Bai11 : Form
    {
        bool isPen;
        int width;
        Color color;
        Random random;
        public Bai11()
        {
            InitializeComponent();
            isPen = true;
            color = Color.Black;
            random = new Random();
            radioButton4.Checked = true;
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);
            if (isPen)
            {
                try
                {
                    width = Convert.ToInt32(textBox1.Text);

                }
                catch
                {
                    return;
                }
                Pen pen = new Pen(color,width);
                e.Graphics.DrawLine(pen, 50, 50, 100, 100);
            }
            else
            {
                Brush brush;
                if (radioButton4.Checked)
                {
                    brush = new SolidBrush(color);
                }
                else if (radioButton5.Checked)
                {
                    
                        brush = new HatchBrush(HatchStyle.Horizontal, Color.Blue, Color.Green );
                }
                else if (radioButton6.Checked)
                {
                    brush = new TextureBrush(Properties.Resources.bold);
                }
                else
                {
                    Rectangle rect = new Rectangle(100, 100, 200, 200);
                    LinearGradientBrush linGrBrush = new LinearGradientBrush(
                   rect, 
                   Color.Red,
                   Color.Green,
                   LinearGradientMode.Vertical);


                    brush = linGrBrush;
                }
                if(radioButton2.Checked)
                    e.Graphics.FillRectangle(brush,100,100,200,200);
                else
                    e.Graphics.FillEllipse(brush, random.Next(50, 200), random.Next(50, 200), 200, 200);
            }
            
        }

        private void ListRB1_Changed(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
                isPen = true;
            else
                isPen = false;
            panel3.Invalidate();
        }

        private void ListRB2_Changed(object sender, EventArgs e)
        {
            panel3.Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if(dlg.ShowDialog() == DialogResult.OK)
                color = dlg.Color;
            panel3.Invalidate();
        }
    }
}
