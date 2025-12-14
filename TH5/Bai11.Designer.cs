namespace TH5
{
    partial class Bai11
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            flowLayoutPanel1 = new FlowLayoutPanel();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            label1 = new Label();
            panel1 = new Panel();
            button1 = new Button();
            textBox1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            radioButton7 = new RadioButton();
            radioButton6 = new RadioButton();
            radioButton5 = new RadioButton();
            radioButton4 = new RadioButton();
            label4 = new Label();
            panel3 = new Panel();
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BorderStyle = BorderStyle.Fixed3D;
            flowLayoutPanel1.Controls.Add(radioButton1);
            flowLayoutPanel1.Controls.Add(radioButton2);
            flowLayoutPanel1.Controls.Add(radioButton3);
            flowLayoutPanel1.Location = new Point(30, 25);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(165, 99);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(3, 3);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(57, 24);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "Line";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += ListRB1_Changed;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(3, 33);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(96, 24);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "Rectangle";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += ListRB1_Changed;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(3, 63);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(73, 24);
            radioButton3.TabIndex = 2;
            radioButton3.TabStop = true;
            radioButton3.Text = "Ellipse";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += ListRB1_Changed;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(40, 13);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 1;
            label1.Text = "Shapes";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(30, 147);
            panel1.Name = "panel1";
            panel1.Size = new Size(165, 113);
            panel1.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(31, 63);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "Color...";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(67, 10);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(86, 27);
            textBox1.TabIndex = 1;
            textBox1.Text = "1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 13);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 0;
            label2.Text = "Width";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Blue;
            label3.Location = new Point(40, 136);
            label3.Name = "label3";
            label3.Size = new Size(32, 20);
            label3.TabIndex = 3;
            label3.Text = "Pen";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(radioButton7);
            panel2.Controls.Add(radioButton6);
            panel2.Controls.Add(radioButton5);
            panel2.Controls.Add(radioButton4);
            panel2.Location = new Point(30, 284);
            panel2.Name = "panel2";
            panel2.Size = new Size(165, 138);
            panel2.TabIndex = 6;
            // 
            // radioButton7
            // 
            radioButton7.AutoSize = true;
            radioButton7.Location = new Point(3, 100);
            radioButton7.Name = "radioButton7";
            radioButton7.Size = new Size(163, 24);
            radioButton7.TabIndex = 3;
            radioButton7.Text = "LinearGradientBrush";
            radioButton7.UseVisualStyleBackColor = true;
            radioButton7.CheckedChanged += ListRB2_Changed;
            // 
            // radioButton6
            // 
            radioButton6.AutoSize = true;
            radioButton6.Location = new Point(3, 70);
            radioButton6.Name = "radioButton6";
            radioButton6.Size = new Size(114, 24);
            radioButton6.TabIndex = 2;
            radioButton6.Text = "TextureBrush";
            radioButton6.UseVisualStyleBackColor = true;
            radioButton6.CheckedChanged += ListRB2_Changed;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Location = new Point(3, 40);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(105, 24);
            radioButton5.TabIndex = 1;
            radioButton5.Text = "HatchBrush";
            radioButton5.UseVisualStyleBackColor = true;
            radioButton5.CheckedChanged += ListRB2_Changed;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(3, 10);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(100, 24);
            radioButton4.TabIndex = 0;
            radioButton4.Text = "SolidBrush";
            radioButton4.UseVisualStyleBackColor = true;
            radioButton4.CheckedChanged += ListRB2_Changed;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Blue;
            label4.Location = new Point(40, 273);
            label4.Name = "label4";
            label4.Size = new Size(59, 20);
            label4.TabIndex = 7;
            label4.Text = "Brushes";
            // 
            // panel3
            // 
            panel3.Location = new Point(201, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(598, 453);
            panel3.TabIndex = 8;
            panel3.Paint += panel3_Paint;
            // 
            // Bai11
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(label4);
            Controls.Add(panel2);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(flowLayoutPanel1);
            Name = "Bai11";
            Text = "Bai11";
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private Label label1;
        private Panel panel1;
        private Button button1;
        private TextBox textBox1;
        private Label label2;
        private Label label3;
        private Panel panel2;
        private RadioButton radioButton7;
        private RadioButton radioButton6;
        private RadioButton radioButton5;
        private RadioButton radioButton4;
        private Label label4;
        private Panel panel3;
    }
}