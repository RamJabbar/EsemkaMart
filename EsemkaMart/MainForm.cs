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
    public partial class MainForm : Form
    {

        public static string CurrentUser;
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            IsMdiContainer = true;
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new LoginForm();
            f.Show();
            f.MdiParent = this;

        }

        private void memberToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            var f = new MemberForm();
            f.Show();
            f.MdiParent = this;
        }

        private void promoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new PromoForm();
            f.Show();
            f.MdiParent = this;
        }

        private void transactionToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var f = new TransactionForm();
            f.Show();
            f.MdiParent = this;
        }
    }
}
