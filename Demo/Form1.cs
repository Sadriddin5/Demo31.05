using Demo.Model;
using Microsoft.EntityFrameworkCore;

namespace Demo
{
    public partial class Form1 : Form
    {
        public static string FilePath;
        public static string FileName;
        public static Form1 Instanse;
        public static User User;

        public Form1()
        {
            InitializeComponent();
            Instanse = this;
        }



        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != null && textBox2.Text != null)
            {
                using (DemoDbContext db = new DemoDbContext())
                {
                    User user = db.Users.FirstOrDefault(p => p.Login == textBox1.Text && p.Password == textBox2.Text);
                    if (user != null)
                    {
                        User = user;
                        Main main = new Main();
                        main.Show();
                        this.Hide();
                    }
                }
            }
        }
         

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            User user = new User();
            user.Role = "Авторизированный клиент";
            user.MiddleName = "";
            user.LastName = "";
            user.FirstName = "";
            user.Password = "";
            User = user;
            Main mainForm = new Main();
            mainForm.Show();
            this.Hide();

        }
    }
}