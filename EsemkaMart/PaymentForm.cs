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
    public partial class PaymentForm : Form
    {

        DataEsemkaMartDataContext db = new DataEsemkaMartDataContext();
        public PaymentForm()
        {
            InitializeComponent();
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
         

        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            StrukForm f = new StrukForm();
            f.ShowDialog();
        }
    }
}
