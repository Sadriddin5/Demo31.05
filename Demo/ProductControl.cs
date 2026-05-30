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
    public partial class ProductControl : UserControl
    {
        private Product product;
        private Main main;
        public ProductControl(Main _main, Product _product)
        {
            InitializeComponent();
            this.main = _main;
            this.product = _product;
            if (Form1.User.Role == "Администратор")
            { button1.Visible = true; }
                try
            {
                label1.Text = product.Category + " | " + product.NameProduct;
                label2.Text = product.Description;
                label3.Text = product.Manufactor;
                label4.Text = product.Supplier;
                label5.Text = product.Price.ToString();
                if (product.Discount > 15)
                {
                    this.BackColor = Color.FromArgb(46, 139, 87);
                }
                if (product.Discount > 0)
                {
                    label5.Font = new Font(new FontFamily("Times new Roman"), 9, FontStyle.Strikeout);
                    label5.ForeColor = Color.Red;
                    decimal price = product.Price - (product.Price / 100 * product.Discount);
                    label8.Visible = true;
                    label8.Text = price.ToString();
                }
                label6.Text = product.Unit;
                label7.Text = product.Quantity.ToString();
                label10.Text = product.Discount.ToString() + " %";

                if (product.Photo != "" && product.Photo != null)
                {
                    pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Photo\" + product.Photo);
                }
                else
                {
                    pictureBox1.Image = Properties.Resources.picture;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
                using (DemoDbContext db = new DemoDbContext())
                {
                    db.Products.Remove(product);
                    db.SaveChanges();
                    main.UpdateMain(db.Products.ToList());
                }
            
            
        }

        private void ProductControl_DoubleClick(object sender, EventArgs e)
        {
            if(Form1.User.Role== "Администратор")
            {
                ProductAdd add = new ProductAdd(product);
                if (add.ShowDialog() == DialogResult.OK)
                {
                    using (DemoDbContext db = new DemoDbContext())
                    {
                        product = db.Products.FirstOrDefault(p => p.Articul == product.Articul)!;
                    }
                    product.Articul = add.textBox1.Text;
                    product.NameProduct = add.textBox2.Text;
                    product.Unit = add.textBox3.Text;
                    product.Price = decimal.Parse(add.textBox4.Text);
                    product.Supplier = add.textBox5.Text;
                    product.Manufactor = add.textBox6.Text;
                    product.Discount = int.Parse(add.textBox7.Text);
                    product.Quantity = int.Parse(add.textBox8.Text);
                    product.Description = add.textBox10.Text;
                    if (add.comboBox1.SelectedIndex == 0 || add.comboBox1.SelectedIndex == 1)
                    {
                        product.Category = "Мужская обувь";

                    }
                    else
                    {
                        product.Category = "Женская обувь";
                    }
                    if (add.FilePath != null)
                    {
                        try
                        {
                            FileInfo file = new FileInfo(add.FilePath);
                            file.CopyTo(Environment.CurrentDirectory + @"\Photo\" + add.FileName, true);
                            product.Photo = add.FileName;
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
                            db.Products.Update(product);
                            db.SaveChanges();
                            main.UpdateMain(db.Products.ToList());

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }

            }


        }
    }
}
