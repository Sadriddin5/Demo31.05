using Demo.Model;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Demo
{
    public partial class OrderAdd : Form
    {
        public OrderAdd(Order or)
        {
            InitializeComponent();
            comboBox4.SelectedIndex = 0;
            using (DemoDbContext db= new DemoDbContext())
            {
                var products = db.Products.Select(p=>new {
                    p.Articul,
                    DisplayName = $"{p.Manufactor}-{ p.NameProduct}"
                }).OrderBy(p=>p.Articul).ToList();

                comboBox1.DataSource = products;
                comboBox1.DisplayMember = "DisplayName";
                comboBox1.ValueMember = "Articul"; 

                var adreslist = db.Addresses.ToList();
                comboBox2.DataSource = adreslist;
                comboBox2.DisplayMember = "Address1";
                comboBox2.ValueMember = "IdPv";
                var clientList = db.Users.ToList();
                comboBox3.DataSource = clientList;
                comboBox3.DisplayMember = "LastName";
                comboBox3.ValueMember = "Login"; 
                
                if (or.DateOrder != null && or.DateOrder != DateOnly.MinValue)
                {
                    dateTimePicker1.Value = or.DateOrder.ToDateTime(new TimeOnly(12, 30));
                }
                else dateTimePicker2.Value = DateTime.Today;

                if (or.DateArive!= null && or.DateArive != DateOnly.MinValue)
                {
                    dateTimePicker2.Value = or.DateArive.ToDateTime(new TimeOnly(12, 30));
                }
                else dateTimePicker2.Value = DateTime.Today.AddDays(1);
                
                if (or.Articul != null)
                {
                    comboBox1.SelectedValue=or.Articul;
                    comboBox2.SelectedValue=or.Address;
                    comboBox3.SelectedValue=or.LoginUser;

                    numericUpDown1.Value = or.Count;
                    if (or.Status == "Новый")
                    {
                        comboBox4.SelectedIndex = 1;
                    }
                    else if (or.Status == "Завершен") { comboBox4.SelectedIndex = 2; }
                    dateTimePicker1.Value = or.DateOrder.ToDateTime(new TimeOnly(12, 30));
                    dateTimePicker2.Value = or.DateArive.ToDateTime(new TimeOnly(12, 30));
                    textBox1.Text = or.Code.ToString();
                    numericUpDown1.Value = or.Count;

                }


            }
              

            
            
        }
    }
}
