namespace Demo
{
    partial class ProductAdd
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            comboBox1 = new ComboBox();
            textBox10 = new TextBox();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(29, 8);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Артикул";
            textBox1.Size = new Size(327, 23);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(29, 37);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Наименование ";
            textBox2.Size = new Size(327, 23);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(29, 70);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Единица измерения";
            textBox3.Size = new Size(327, 23);
            textBox3.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(29, 99);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Цена";
            textBox4.Size = new Size(327, 23);
            textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(29, 128);
            textBox5.Name = "textBox5";
            textBox5.PlaceholderText = "Поставщик";
            textBox5.Size = new Size(327, 23);
            textBox5.TabIndex = 4;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(29, 157);
            textBox6.Name = "textBox6";
            textBox6.PlaceholderText = "Производитель";
            textBox6.Size = new Size(327, 23);
            textBox6.TabIndex = 5;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(29, 184);
            textBox7.Name = "textBox7";
            textBox7.PlaceholderText = "Скидка";
            textBox7.Size = new Size(327, 23);
            textBox7.TabIndex = 6;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(29, 213);
            textBox8.Name = "textBox8";
            textBox8.PlaceholderText = "Остаток";
            textBox8.Size = new Size(327, 23);
            textBox8.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Выберите категорию", "Мужская обувь", "Женская обувь" });
            comboBox1.Location = new Point(29, 242);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(327, 23);
            comboBox1.TabIndex = 9;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(29, 271);
            textBox10.Multiline = true;
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(327, 167);
            textBox10.TabIndex = 10;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(372, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(290, 257);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(372, 271);
            button1.Name = "button1";
            button1.Size = new Size(290, 23);
            button1.TabIndex = 12;
            button1.Text = "Загрузить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.DialogResult = DialogResult.OK;
            button2.Location = new Point(372, 302);
            button2.Name = "button2";
            button2.Size = new Size(290, 23);
            button2.TabIndex = 13;
            button2.Text = "ОК";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.DialogResult = DialogResult.Cancel;
            button3.Location = new Point(372, 331);
            button3.Name = "button3";
            button3.Size = new Size(290, 23);
            button3.TabIndex = 14;
            button3.Text = "Отмена";
            button3.UseVisualStyleBackColor = true;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // ProductAdd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(668, 450);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(textBox10);
            Controls.Add(comboBox1);
            Controls.Add(textBox8);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "ProductAdd";
            Text = "ProductAdd";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button2;
        private Button button3;
        private OpenFileDialog openFileDialog1;
        public TextBox textBox1;
        public TextBox textBox2;
        public TextBox textBox3;
        public TextBox textBox4;
        public TextBox textBox5;
        public TextBox textBox6;
        public TextBox textBox7;
        public TextBox textBox8;
        public ComboBox comboBox1;
        public TextBox textBox10;
        public Button button1;
        public PictureBox pictureBox1;
    }
}