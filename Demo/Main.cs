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
    public partial class Main : Form
    {
        private List<Product> list;
        public Main()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            using (DemoDbContext db = new DemoDbContext())
            {
                list = db.Products.ToList();
                UpdateMain(list);
                if (Form1.User.LastName != "")
                {
                    label1.Text = Form1.User.LastName + " " +
                   Form1.User.FirstName.Substring(0, 1) + ". " +
                   Form1.User.MiddleName.Substring(0, 1) + ". ";
                }
                else label1.Visible = false;

                if (Form1.User.Role.Contains("Администратор"))
                {
                    textBox1.Visible = true;
                    comboBox1.Visible = true;
                    comboBox2.Visible = true;
                    button1.Visible = true;
                    button2.Visible = true;
                }
                else if (Form1.User.Role.Contains("Менеджер"))
                {
                    textBox1.Visible = true;
                    comboBox1.Visible = true;
                    comboBox2.Visible = true;
                    button1.Visible = false;
                    button2.Visible = true;
                }
                else if (Form1.User.Role.Contains("Авторизированный клиент"))
                {
                    textBox1.Visible = false;
                    comboBox1.Visible = false;
                    comboBox2.Visible = false;
                    button1.Visible = false;

                    button2.Visible = false;
                }
                else
                {
                    textBox1.Visible = false;
                    comboBox1.Visible = false;
                    button1.Visible = false;
                    button2.Visible = false;
                }


            }
        }
        public void UpdateMain(List<Product> products)
        {
            int y = 0;
            panel1.Controls.Clear();
            foreach (Product p in products)
            {
                ProductControl pc = new ProductControl(this, p);
                panel1.Controls.Add(pc);
                pc.Top = y;
                y += pc.Height;

            }
        }
        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form1.Instanse.Show();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ProductAdd add = new ProductAdd(new Product());
            if (add.ShowDialog() == DialogResult.OK)
            {
                Product pr = new Product();
                pr.Articul = add.textBox1.Text;
                pr.NameProduct = add.textBox2.Text;
                pr.Unit = add.textBox3.Text;
                pr.Price = decimal.Parse(add.textBox4.Text);
                pr.Supplier = add.textBox5.Text;
                pr.Manufactor = add.textBox6.Text;
                pr.Discount = int.Parse(add.textBox7.Text);
                pr.Quantity = int.Parse(add.textBox8.Text);
                pr.Description = add.textBox10.Text;
                if (add.comboBox1.SelectedIndex == 0 || add.comboBox1.SelectedIndex == 1)
                {
                    pr.Category = "Мужская обувь";

                }
                else
                {
                    pr.Category = "Женская обувь";
                }
                if (add.FilePath != null)
                {
                    try
                    {
                        FileInfo file = new FileInfo(add.FilePath);
                        file.CopyTo(Environment.CurrentDirectory + @"\Photo\" + add.FileName, true);
                        pr.Photo = add.FileName;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                using (DemoDbContext db = new DemoDbContext())
                {
                    try
                    {
                        db.Products.Add(pr);
                        db.SaveChanges();
                        UpdateMain(db.Products.ToList());

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }

            }

        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            SortProduct();


        }
        private void SortProduct()
        {
            using (DemoDbContext db = new DemoDbContext())
            {

                switch (comboBox2.SelectedIndex)
                {
                    case 0: list = db.Products.OrderBy(p => p.Articul).ToList(); break;
                    case 1: list = db.Products.OrderBy(p => p.NameProduct).ToList(); break;
                    case 2: list = db.Products.OrderBy(p => p.Supplier).ToList(); break;
                    case 3: list = db.Products.OrderBy(p => p.Manufactor).ToList(); break;
                    case 4: list = db.Products.OrderBy(p => p.Price).ToList(); break;
                    case 5: list = db.Products.OrderBy(p => p.Discount).ToList(); break;
                    case 6: list = db.Products.OrderBy(p => p.Quantity).ToList(); break;
                    case 7: list = db.Products.OrderBy(p => p.Description).ToList(); break;
                    default: list = db.Products.ToList(); break;
                }

                if (comboBox1.SelectedIndex > 0)
                {
                    switch (comboBox2.SelectedIndex)
                    {
                        case 0: list = db.Products.OrderByDescending(p => p.Articul).ToList(); break;
                        case 1: list = db.Products.OrderByDescending(p => p.NameProduct).ToList(); break;
                        case 2: list = db.Products.OrderByDescending(p => p.Supplier).ToList(); break;
                        case 3: list = db.Products.OrderByDescending(p => p.Manufactor).ToList(); break;
                        case 4: list = db.Products.OrderByDescending(p => p.Price).ToList(); break;
                        case 5: list = db.Products.OrderByDescending(p => p.Discount).ToList(); break;
                        case 6: list = db.Products.OrderByDescending(p => p.Quantity).ToList(); break;
                        case 7: list = db.Products.OrderByDescending(p => p.Description).ToList(); break;
                        default: list = db.Products.ToList(); break;
                    }
                }
                UpdateMain(list);

            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SortProduct();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            using (DemoDbContext db = new DemoDbContext())
            {
                list = db.Products.Where(p => p.Articul.Contains(textBox1.Text)
                || p.NameProduct.Contains(textBox1.Text)
                || p.Supplier.Contains(textBox1.Text)
                || p.Manufactor.Contains(textBox1.Text)
                || p.Description.Contains(textBox1.Text)
                || p.Category.Contains(textBox1.Text)).ToList();
                UpdateMain(list);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainOrder orderMain= new MainOrder();
            orderMain.Show();   
            this.Hide();
        }
    }
}
