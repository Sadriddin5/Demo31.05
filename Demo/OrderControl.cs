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
    public partial class OrderControl : UserControl
    {
        private MainOrder maino;
        private Order order;
        public OrderControl(Order _order, MainOrder _maino)
        {
            InitializeComponent();
            order = _order;
            maino = _maino;
            try
            {
                label1.Text = "Артикул: " + order.Articul;
                label2.Text = "Статус: " + order.Status;
                label3.Text = "Адрес ПВЗ: " + order.Address;
                label4.Text = "Дата заказа: " + order.DateOrder;
                label5.Text = "Дата доставки: " + order.DateArive;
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
                db.Orders.Remove(order);
                db.SaveChanges();
                maino.UpdateOrder(db.Orders.ToList());
            }
        }

        

        private void OrderControl_DoubleClick(object sender, EventArgs e)
        {
            OrderAdd oAd = new OrderAdd(order);
            if (oAd.ShowDialog() == DialogResult.OK)
            {
               
                using (DemoDbContext db = new DemoDbContext())
                {
                     order = db.Orders.FirstOrDefault(p => p.OrderId == order.OrderId);
                }
                try
                {
                    order.Articul = oAd.comboBox1.SelectedValue.ToString();
                    order.Count = (int)oAd.numericUpDown1.Value;
                    order.DateOrder = DateOnly.FromDateTime(oAd.dateTimePicker1.Value);
                    order.DateArive = DateOnly.FromDateTime(oAd.dateTimePicker2.Value);
                    order.Address = (int)oAd.comboBox2.SelectedValue!;
                    order.LoginUser = oAd.comboBox3.SelectedValue.ToString();
                    order.Code = int.Parse(oAd.textBox1.Text);
                    if (oAd.comboBox4.SelectedIndex == 0 || oAd.comboBox4.SelectedIndex == 1)
                    {
                        order.Status = "Новый";

                    }
                    else if (oAd.comboBox4.SelectedIndex == 2)
                    {
                        order.Status = "Завершен";
                    }

                    using (DemoDbContext db = new DemoDbContext())
                    {
                        db.Orders.Update(order);
                        db.SaveChanges();
                        maino.UpdateOrder(db.Orders.ToList());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
