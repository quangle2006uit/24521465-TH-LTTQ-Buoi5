using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TH5
{
    public partial class Bai8 : Form
    {
        int cx;
        int cy;

        public Bai8()
        {
            InitializeComponent();
            typeof(Panel).InvokeMember("DoubleBuffered",
        System.Reflection.BindingFlags.SetProperty |
        System.Reflection.BindingFlags.Instance |
        System.Reflection.BindingFlags.NonPublic,
        null, panel1, new object[] { true });
            panel1.Paint += P_Paint;
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 1000;
            t.Tick += t_Tick;
            t.Start();

        }
        void t_Tick(object sender, EventArgs e)
        {
            panel1.Invalidate();
        }
        private void P_Paint(object sender, PaintEventArgs e)
        {
            cx = this.ClientSize.Width / 2;
            cy = this.ClientSize.Height / 2;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            SolidBrush whiteBrush = new SolidBrush(Color.White);
            e.Graphics.TranslateTransform(cx, cy);
            System.Drawing.Drawing2D.GraphicsState state = e.Graphics.Save();
            int R = 200;
            for(int i = 0; i < 60; i++)
            {
                if (i % 5 == 0)

                    e.Graphics.FillEllipse(whiteBrush, -20 / 2, -R - 20 / 2, 20,20);
                else
                    e.Graphics.FillEllipse(whiteBrush, -7/2, -R-7/2, 7, 7);
                e.Graphics.RotateTransform(6);
            }
            Pen pen = new Pen(Color.White);
            DateTime Time = DateTime.Now;
            e.Graphics.Restore(state);
            state = e.Graphics.Save();

            e.Graphics.RotateTransform(30 * Time.Hour + (Time.Minute * 0.5f));

            Point[] hourHand = {
                new Point(0, -100),  // Đầu kim (ngắn hơn kim phút)
                new Point(12, 0),    // Bụng kim (béo hơn kim phút)
                new Point(0, 20),    // Đuôi kim
                new Point(-12, 0)    // Bụng bên trái
            };

            e.Graphics.DrawPolygon(pen, hourHand);

            e.Graphics.Restore(state);
            state = e.Graphics.Save();
            e.Graphics.RotateTransform(6 * Time.Minute);

            Point[] minHand = {
                new Point(0, -160),  // Dài hơn
                new Point(8, 0),     // Mảnh hơn
                new Point(0, 20),
                new Point(-8, 0)
            };

            e.Graphics.DrawPolygon(pen, minHand);
            e.Graphics.Restore(state);
            state = e.Graphics.Save();
            e.Graphics.RotateTransform(6 * Time.Second);
            e.Graphics.DrawLine(pen, 0, 0 ,7, -180);
        }
    }
}
