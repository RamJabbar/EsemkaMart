using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EsemkaMart
{
    public partial class PromoForm : Form
    {

        DataEsemkaMartDataContext db = new DataEsemkaMartDataContext();
        string id = "";
        public PromoForm()
        {
            InitializeComponent();
        }

        void enableField(bool x)
        {
            tbProdukId.Enabled = !x;
            tbPromoT.Enabled = !x;
            tbBuyQty.Enabled = !x;
            tbReward.Enabled = !x;
            dtpStart.Enabled = !x;
            dtpEnd.Enabled = !x;
        }

        void enableButton(bool x)
        {
            btnInsert.Enabled = x;
            btnSave.Enabled = !x;
            btnUpdate.Enabled = x;
            btnCancel.Enabled = !x;
        }

        void enableFieldAndButton(bool x)
        {
            enableField(!x);
            enableButton(!x);
        }
        void clearField()
        {
            tbProdukId.Clear();
            tbPromoT.Clear();
            tbBuyQty.Clear();
            tbReward.Clear();
            dtpStart.Value = DateTime.Now;
            dtpEnd.Value = DateTime.Now;
        }

        private void PromoForm_Load(object sender, EventArgs e)
        {
            tbProdukId.Enabled = false;
            showData();
            enableFieldAndButton(false);
        }

        void showData()
        {
            var query = db.Promos.Where(x => x.ProdukId.Contains(tbProdukId.Text) || x.Type.Contains(tbPromoT.Text)).ToList()
            .Select(x => new
            {
                x.PromoId,
                x.ProdukId,
                x.Type,
                x.BuyQty,
                x.Reward,
                x.StartDate,
                x.EndDate
            }).ToList();

            dgvData.DataSource = query;

        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                int id = Convert.ToInt32(dgvData.Rows[e.RowIndex].Cells["PromoId"].Value);
                var query = db.Promos.FirstOrDefault(x => x.PromoId == id);
                if (query != null)
                {
                    this.id = query.PromoId.ToString();
                    tbProdukId.Text = query.ProdukId;
                    tbBuyQty.Text = query.BuyQty.ToString();
                    tbPromoT.Text = query.Type;
                    tbReward.Text = query.Reward.ToString();

                    dtpStart.Value = query.StartDate ?? DateTime.Now;
                    dtpEnd.Value = query.EndDate ?? DateTime.Now;
                }
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            id = "";
            enableFieldAndButton(true);
            clearField();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (tbProdukId.Text == string.Empty || tbPromoT.Text == string.Empty
             || tbReward.Text == string.Empty)
            {
                MessageBox.Show("All fields must be filled");
                return;
            }
            if (!tbBuyQty.Text.All(char.IsDigit))
            {
                MessageBox.Show("Buy Quantity must be numeric");
                return;
            }

            if (id != "")
            {
                var queryUpdate = db.Promos.FirstOrDefault(x => x.ProdukId == id);

                if (queryUpdate != null)
                {
                    queryUpdate.ProdukId = tbProdukId.Text;
                    queryUpdate.Type = tbPromoT.Text;
                    queryUpdate.BuyQty = int.Parse(tbBuyQty.Text);
                    queryUpdate.Reward = int.Parse(tbReward.Text);

                    db.SubmitChanges();
                    MessageBox.Show("Update data successfully");
                    enableFieldAndButton(false);
                    clearField();
                    showData();
                    id = "";
                    return;
                }
            }

            var queryNew = new Promo();
            queryNew.ProdukId = tbProdukId.Text;
            queryNew.Type = tbPromoT.Text;
            queryNew.BuyQty = int.Parse(tbBuyQty.Text);
            queryNew.Reward = int.Parse(tbReward.Text);

            db.Promos.InsertOnSubmit(queryNew);
            db.SubmitChanges();
            MessageBox.Show("Insert data successfully");
            enableFieldAndButton(false);
            clearField();
            generateId();
            showData();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (id == "")
            {
                MessageBox.Show("Select data first");
                return;
            }

            enableFieldAndButton(true);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            enableFieldAndButton(false);
            clearField();
        }

        void generateId()
        {
            var query = db.Promos.OrderByDescending(x => x.ProdukId).FirstOrDefault()?.ProdukId;
            var substring = query != null ? (Convert.ToInt32(query.Substring(5)) + 1) : 1;
            var id = $"PR{DateTime.Now.Year}{substring.ToString().PadLeft(5, '0')}";

            tbProdukId.Text = id;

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
    }
}

