using System.Drawing.Text;
using System.Windows.Forms.VisualStyles;
namespace TH5
{
    public partial class Form1 : Form
    {
        Color cl;
        Font font;
        bool Bold;
        bool Italic;
        bool Underline;
        public Form1()
        {
            InitializeComponent();
            this.Load += Bai4_Load;
            font = Font;
            Bold = false;
            Italic = false;
            Underline = false;
            radioButton1.Checked = true;
        }
        private void Bai4_Load(object sendert, EventArgs e)
        {
            InstalledFontCollection installedFonts = new InstalledFontCollection();

            comboBox1.DataSource = installedFonts.Families;

            comboBox1.DisplayMember = "Name";

            comboBox2.SelectedIndex = 0;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ColorDialog cldl = new ColorDialog();
            if (cldl.ShowDialog() == DialogResult.OK)
            {
                cl = cldl.Color;
                button1.BackColor = cldl.Color;
                richTextBox1.ForeColor = cldl.Color;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void Doi_Font(object sender, EventArgs e)
        {
            Font NewFont = new Font(comboBox1.Text, font.Size, font.Style);
            font = NewFont;
            richTextBox1.Font = font;
        }

        private void DoiSize(object sender, EventArgs e)
        {
            Font NewFont = new Font(font.FontFamily, Convert.ToInt32(comboBox2.Text), font.Style);
            font = NewFont;
            richTextBox1.Font = font;
        }
        private void Doi_Font()
        {
            FontStyle NewFont = new FontStyle();
            NewFont = FontStyle.Regular;
            if (Bold && Italic && Underline)
                NewFont = FontStyle.Bold | FontStyle.Regular | FontStyle.Italic | FontStyle.Underline;
            else if (Italic && Underline)
                NewFont = FontStyle.Regular | FontStyle.Italic | FontStyle.Underline;
            else if (Underline && Bold)
                NewFont = FontStyle.Regular | FontStyle.Bold | FontStyle.Underline;
            else if (Bold && Italic)
                NewFont = FontStyle.Regular | FontStyle.Italic | FontStyle.Bold;
            else if (Bold)
                NewFont = FontStyle.Regular | FontStyle.Bold;
            else if (Italic)
                NewFont = FontStyle.Regular | FontStyle.Italic;
            else if (Underline)
                NewFont = FontStyle.Regular | FontStyle.Underline;
            font = new Font(font.FontFamily, font.Size, NewFont);
            richTextBox1.Font = font;
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Bold = !Bold;
            Doi_Font();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            Italic = !Italic;
            Doi_Font();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            Underline = !Underline;
            Doi_Font();
        }
    }
}
