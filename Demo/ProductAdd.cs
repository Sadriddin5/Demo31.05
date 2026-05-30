using Demo.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing; 
using System.Text;
using System.Windows.Forms;

namespace Demo
{
    public partial class ProductAdd : Form
    {
        public  string FileName;
        public  string FilePath;

        public ProductAdd(Product pr)
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;
            if (textBox1.Text != null)
            {
                textBox1.Text = pr.Articul;
                textBox2.Text = pr.NameProduct;
                textBox3.Text = pr.Unit;
                textBox4.Text = pr.Price.ToString();
                textBox5.Text = pr.Supplier;
                textBox6.Text = pr.Manufactor;
                textBox7.Text = pr.Discount.ToString();
                textBox8.Text = pr.Quantity.ToString();
                textBox10.Text = pr.Description;
                if (pr.Category == "Мужская обувь")
                {
                    comboBox1.SelectedIndex = 1;
                }
                else comboBox1.SelectedIndex = 2;
                if (pr.Photo != "" && pr.Photo != null)
                {
                    pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Photo\" + pr.Photo);
                }
                else
                {
                    pictureBox1.Image = Properties.Resources.picture;
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        { if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                FilePath = openFileDialog1.FileName;
                FileName = openFileDialog1.SafeFileName;

            }
        }
    }
}
