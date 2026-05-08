using System;
using System.Collections;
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
    public partial class TransactionForm : Form
    {

        DataEsemkaMartDataContext db = new DataEsemkaMartDataContext();
        string id = "";
        public TransactionForm()
        {
            InitializeComponent();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            PaymentForm f = new PaymentForm();
            f.Show();
            Hide();
        }

        private void TransactionForm_Load(object sender, EventArgs e)
        {

            lbldate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            generateTransactionId();

        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            ProductForm f = new ProductForm();
            f.ShowDialog();

            ProductForm.ProdukId = "";

            if (ProductForm.ProdukId != "")
            {

                tbProdukId.Text = ProductForm.ProdukId;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            dgvData.DataSource = db.Produks.Where(x => x.ProdukId == tbProdukId.Text).Select(x => new
            {
                x.ProdukId,
                x.Name,
                x.Specification,
                x.SellPrice,
                x.BuyPrice,
                Total = x.BuyPrice * x.SellPrice
            }).ToList();

            showData();

        }

        void generateTransactionId()
        {
            var query = db.Produks.OrderByDescending(x => x.ProdukId).FirstOrDefault()?.ProdukId;
            var substring = query != null ? (Convert.ToInt32(query.Substring(5)) + 1) : 0001;
            var id = $"M{DateTime.Now.Year}{substring.ToString().PadLeft(5, '0')}";

            lbltransId.Text = id;
        }

        void showData()
        {
            var query = db.Produks.Where(x => x.ProdukId.Contains(tbProdukId.Text) || x.Name.Contains(tbName.Text)).Select(x => new
            {
                x.ProdukId,
                x.Name,
                x.Specification,
                x.SellPrice
            }).ToList();

            dgvData.DataSource = query;
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = dgvData.Rows[e.RowIndex].Cells["ProdukId"].Value.ToString();
                var query = db.Produks.FirstOrDefault(x => x.ProdukId == id);

                if (query != null)
                {
                    tbProdukId.Text = query.ProdukId;
                    tbName.Text = query.Name;
                    tbPrice.Text = query.SellPrice.ToString();
                    tbBuyQty.Text = query.BuyPrice.ToString();

                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {

            if (id == "")
            {
                MessageBox.Show("Error"); // Jika belum ada data yang dipilih
                return;
            }


            var produk = db.Produks.Where(x => x.ProdukId == id).FirstOrDefault();

            db.Produks.DeleteOnSubmit(produk);
            db.SubmitChanges();
            MessageBox.Show("Berhasil hapus data!!");
            clearField();
            generateTransactionId();
            showData();
            if (id == "")
            {
                MessageBox.Show("Select data first!");
                return;
            }
        }
        void clearField()
        {
            tbProdukId.Text = "";
            tbName.Text = "";
            tbPrice.Text = "";
            tbBuyQty.Text = "";
        }
    }
}
