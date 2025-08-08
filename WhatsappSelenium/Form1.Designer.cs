namespace WhatsappSelenium
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            label1 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label2 = new Label();
            comboBox1 = new ComboBox();
            myLabel = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(783, 17);
            button1.Name = "button1";
            button1.Size = new Size(179, 52);
            button1.TabIndex = 0;
            button1.Text = "Gönder";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(259, 30);
            label1.TabIndex = 1;
            label1.Text = "Mesajın Gönderileceği Telefon :";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(277, 17);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(216, 23);
            textBox1.TabIndex = 2;
            textBox1.Text = "905392350448";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(277, 46);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(500, 23);
            textBox2.TabIndex = 3;
            textBox2.Text = "C:\\Users\\Yusuf\\Downloads\\adli-sicil-kaydi (2).pdf";
            // 
            // label2
            // 
            label2.Location = new Point(12, 41);
            label2.Name = "label2";
            label2.Size = new Size(259, 30);
            label2.TabIndex = 4;
            label2.Text = "Mesaj :";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "File", "Text" });
            comboBox1.Location = new Point(499, 17);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(278, 23);
            comboBox1.TabIndex = 5;
            comboBox1.Text = "Text";
            // 
            // myLabel
            // 
            myLabel.Location = new Point(277, 72);
            myLabel.Name = "myLabel";
            myLabel.Size = new Size(500, 29);
            myLabel.TabIndex = 6;
            myLabel.Text = "0";
            myLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Location = new Point(277, 101);
            label3.Name = "label3";
            label3.Size = new Size(500, 29);
            label3.TabIndex = 7;
            label3.Text = "Statü";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(974, 136);
            Controls.Add(label3);
            Controls.Add(myLabel);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Whatsappur xD";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label2;
        private ListBox listBox1;
        private ComboBox comboBox1;
        private Label myLabel;
        private Label label3;
    }
}
