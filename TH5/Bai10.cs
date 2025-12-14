using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TH5
{
    public partial class Bai10 : Form
    {
        DashStyle style;
        int width;
        DashCap cap;
        LineJoin join;
        LineCap Startlinecap;
        LineCap Endlinecap;
        bool isDashcustom;

        public Bai10()
        {
            InitializeComponent();
            isDashcustom = false;

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if(comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1 || comboBox3.SelectedIndex == -1 || comboBox4.SelectedIndex == -1 || comboBox5.SelectedIndex == -1 || comboBox6.SelectedIndex == -1 ) 
                return;
            e.Graphics.Clear(Color.White);
            Pen pen = new Pen(Color.Red, width);
            pen.DashStyle =style;
            pen.DashCap =cap;
            pen.LineJoin = join;
            pen.StartCap =Startlinecap;
            pen.EndCap =Endlinecap;
            if (isDashcustom) 
            pen.DashPattern = new float[] { 10f, 5f, 2f, 5f };
            Point[] pts =
            {
                new Point(100, 300),
                new Point(200, 100),
                new Point(400, 300)
            };

            e.Graphics.DrawLines(pen, pts);
        }

        private void Cbb1_Changed(object sender, EventArgs e)
        {
            isDashcustom = false;
            if (comboBox1.SelectedIndex == 0)
                style = DashStyle.Solid;
            else if (comboBox1.SelectedIndex == 1)
                style = DashStyle.Dash;
            else if (comboBox1.SelectedIndex == 2)
                style = DashStyle.Dot;
            else if (comboBox1.SelectedIndex == 3)
                style = DashStyle.DashDot;
            else if (comboBox1.SelectedIndex == 4)
                style = DashStyle.DashDotDot;
            else
            {
                style = DashStyle.Custom;
                isDashcustom = true;
            }
            panel1.Invalidate();
        }

        private void Cbb2_Changed(object sender, EventArgs e)
        {
            width = Convert.ToInt32(comboBox2.Text);
            panel1.Invalidate();
        }

        private void Cbb3_Changed(object sender, EventArgs e)
        {
            if (comboBox3.SelectedIndex == 0)
                join = LineJoin.Miter;
            else if (comboBox3.SelectedIndex == 1)
                join = LineJoin.Bevel;
            else if (comboBox3.SelectedIndex == 2)
                join = LineJoin.Round;
            else
                join = LineJoin.MiterClipped;
            panel1.Invalidate();
        }

        private void Cbb4_Changed(object sender, EventArgs e)
        {
            if (comboBox4.SelectedIndex == 0)
                cap = DashCap.Flat;
            else if (comboBox4.SelectedIndex == 1)
                cap = DashCap.Round;
            else
                cap = DashCap.Triangle;
            panel1.Invalidate();
        }

        private void Cbb5_Changed(object sender, EventArgs e)
        {
            if (comboBox5.SelectedIndex == 0)
                Startlinecap = LineCap.Flat;
            else if (comboBox5.SelectedIndex == 1)
                Startlinecap = LineCap.Square;
            else if (comboBox5.SelectedIndex == 2)
                Startlinecap = LineCap.Round;
            else if (comboBox5.SelectedIndex == 3)
                Startlinecap = LineCap.Triangle;
            else if (comboBox5.SelectedIndex == 4)
                Startlinecap = LineCap.NoAnchor;
            else if (comboBox5.SelectedIndex == 5)
                Startlinecap = LineCap.SquareAnchor;
            else if (comboBox5.SelectedIndex == 6)
                Startlinecap = LineCap.RoundAnchor;
            else if (comboBox5.SelectedIndex == 7)
                Startlinecap = LineCap.DiamondAnchor;
            else if (comboBox5.SelectedIndex == 8)
                Startlinecap = LineCap.ArrowAnchor;
            else if (comboBox5.SelectedIndex == 9)
                Startlinecap = LineCap.AnchorMask;
            panel1.Invalidate();
        }
        private void Cbb6_Changed(object sender, EventArgs e)
        {

            if (comboBox6.SelectedIndex == 0)
                Endlinecap = LineCap.Flat;
            else if (comboBox6.SelectedIndex == 1)
                Endlinecap = LineCap.Square;
            else if (comboBox6.SelectedIndex == 2)
                Endlinecap = LineCap.Round;
            else if (comboBox6.SelectedIndex == 3)
                Endlinecap = LineCap.Triangle;
            else if (comboBox6.SelectedIndex == 4)
                Endlinecap = LineCap.NoAnchor;
            else if (comboBox6.SelectedIndex == 5)
                Endlinecap = LineCap.SquareAnchor;
            else if (comboBox6.SelectedIndex == 6)
                Endlinecap = LineCap.RoundAnchor;
            else if (comboBox6.SelectedIndex == 7)
                Endlinecap = LineCap.DiamondAnchor;
            else if (comboBox6.SelectedIndex == 8)
                Endlinecap = LineCap.ArrowAnchor;
            else if (comboBox6.SelectedIndex == 9)
                Endlinecap = LineCap.AnchorMask;
            panel1.Invalidate();
        }
    }
}
