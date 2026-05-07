using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace EsemkaMart
{
    public partial class LoginForm : Form
    {
        DataEsemkaMartDataContext db = new DataEsemkaMartDataContext();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
        
            var employee = db.Employees.FirstOrDefault(x => x.Email == tbEmail.Text);

            if (employee == null)
            {
                MessageBox.Show("Username not found");
            }
            else
            {
                if (employee.Password == tbPass.Text)
                {
                    MainForm.CurrentUser = employee.Name;
                    MainForm main = new MainForm();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Incorrect Password");
                }
            }
        }
    }
}

