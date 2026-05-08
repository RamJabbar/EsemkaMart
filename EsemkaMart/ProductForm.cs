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
    public partial class ProductForm : Form
    {

        DataEsemkaMartDataContext db = new DataEsemkaMartDataContext();

        public static string ProdukId = "";

        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            showData();
        }

        void showData()
        {
            var query = db.Produks.Where(x => x.ProdukId.Contains(tbSearch.Text) || x.Name.Contains(tbSearch.Text)).Select(x => new
            {
                x.ProdukId,
                x.Name,
                x.Specification,
                x.SellPrice
            }).ToList();

            dgvData.DataSource = query;

        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            showData();
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow != null)
            {

                ProdukId = dgvData.CurrentRow.Cells["ProdukId"].Value.ToString();
                this.Close();

            }
            else
            {
                MessageBox.Show("please choose the product");
            }
        }

        
    }
}
