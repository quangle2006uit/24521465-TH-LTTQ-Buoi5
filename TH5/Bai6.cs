using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TH5
{
    public partial class Bai6 : Form
    {
        public Bai6()
        {
            InitializeComponent();
            richTextBox1.SelectionFont = Font;
            richTextBox1.Text = "";
            this.Load += Bai6_Load;
        }
        private void Bai6_Load(object sender, EventArgs e)
        {
            InstalledFontCollection isfc = new InstalledFontCollection();
            foreach (FontFamily f in isfc.Families) {
                string chuoi = ".VN" + f.Name + "\n";
                richTextBox1.SelectionStart = richTextBox1.TextLength;
                Font font = new Font(f , 16 , FontStyle.Bold);
                richTextBox1.SelectionFont = font;
                richTextBox1.AppendText(chuoi);
            }

        }
    }
}
