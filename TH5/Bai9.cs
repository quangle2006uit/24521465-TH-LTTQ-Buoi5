using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TH5
{
    public partial class Bai9 : Form
    {
        public Bai9()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Paint += On_Pain;
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
        }
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lệnh này sẽ kích hoạt sự kiện Form1_Paint chạy lại
            this.Invalidate();
        }
        private void On_Pain(object sender, PaintEventArgs e)
        {
            Graphics g= e.Graphics;
            Pen pen = new Pen(Color.Black,5);
            SolidBrush solidBrush = new SolidBrush(Color.Black);
            int x = this.ClientSize.Width / 2;
            int y = this.ClientSize.Height / 2;
            int index = comboBox1.SelectedIndex;
            g.Clear(BackColor);
            Rectangle rect = new Rectangle(x - 200, y - 200, 400, 400);
            if (index == -1)
                return;
            else if (index == 0)
                g.DrawEllipse(pen, x - 100, y - 100, 200, 200);
            else if (index == 1)
                g.DrawRectangle(pen, x - 100, y - 100, 200, 200);
            else if (index == 2)
                g.DrawEllipse(pen, x - 200, y - 100, 400, 200);
            else if (index == 3)
                g.DrawPie(pen, rect, 180, 60);
            else if (index == 4)
                g.FillEllipse(solidBrush, x - 100, y - 100, 200, 200);
            else if (index == 5)
                g.FillRectangle(solidBrush, x - 100, y - 100, 200, 200);
            else if (index == 6)
                g.FillEllipse(solidBrush, x - 200, y - 100, 400, 200);
            else if (index == 7)
                g.FillPie(solidBrush, rect, 180, 60);

        }
    }
}
