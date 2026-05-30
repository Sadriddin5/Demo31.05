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
    public partial class MainOrder : Form
    {
        private List<Order> listo;
        public MainOrder()
        {
            InitializeComponent(); 
            using (DemoDbContext db = new DemoDbContext())
            {
                listo = db.Orders.ToList();
                UpdateOrder(listo);
            }
        }
        public void UpdateOrder(List<Order> orders)
        {
            panel1.Controls.Clear();
            int x = 0;
            foreach (Order o in orders)
            {
                OrderControl oc = new OrderControl(o, this);
                panel1.Controls.Add(oc);
                oc.Top = x;
                x += oc.Height;
            }
        }

        private void MainOrder_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form1.Instanse.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OrderAdd oAd=new OrderAdd(new Order());
            if (oAd.ShowDialog() == DialogResult.OK)
            {
                Order o = new Order();
                try
                {
                    o.Articul = oAd.comboBox1.SelectedValue.ToString();
                    o.Count = (int)oAd.numericUpDown1.Value;
                    o.DateOrder = DateOnly.FromDateTime(oAd.dateTimePicker1.Value);
                    o.DateArive = DateOnly.FromDateTime(oAd.dateTimePicker2.Value);
                    o.Address = (int)oAd.comboBox2.SelectedValue!;
                    o.LoginUser = oAd.comboBox3.SelectedValue.ToString();
                    o.Code=int.Parse(oAd.textBox1.Text);
                    if (oAd.comboBox4.SelectedIndex == 0|| oAd.comboBox4.SelectedIndex == 1)
                    {
                        o.Status = "Новый";

                    }
                    else if(oAd.comboBox4.SelectedIndex == 2)
                    {
                        o.Status = "Завершен";
                    }

                    using (DemoDbContext db = new DemoDbContext())
                    {
                        db.Orders.Add(o);
                        db.SaveChanges();
                        UpdateOrder(db.Orders.ToList());
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
