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
    public partial class MemberForm : Form
    {

    DataEsemkaMartDataContext db = new DataEsemkaMartDataContext();
        string id = "";
        public MemberForm()
        {
            InitializeComponent();
        }


        private void MemberForm_Load(object sender, EventArgs e)
        {
            tbMemberId.Enabled = false;
            showData();
            enableFieldAndButton(false);
            generateId();

        }

        void showData()
        {
            var query = db.Members.Where(x => x.Name.Contains(tbName.Text) || x.MemberId.Contains(tbMemberId.Text) || x.Email.Contains(tbEmail.Text))
               .Select(x => new
               {
                     MemberID = x.MemberId,
                     x.Name,
                     x.Email,
                     x.Handphone,
                     x.Expired
               })   .ToList();

            dgvData.DataSource = query;
        }

        void generateId()
        {
            var query = db.Members.OrderByDescending(x => x.MemberId).FirstOrDefault()?.MemberId;
            var substring = query != null ? (Convert.ToInt32(query.Substring(5)) + 1) : 1;
            var id = $"M{DateTime.Now.Year}{substring.ToString().PadLeft(5, '0')}";

            tbMemberId.Text = id;

        }

        void enableField(bool x)
        {
            tbMemberId.Enabled = !x;
            tbEmail.Enabled = !x;
            tbHP.Enabled = !x;
            tbName.Enabled = !x;
            dtpExp.Enabled = !x;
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
            tbName.Clear();
            tbEmail.Clear();
            tbHP.Clear();

        }


        private void btnInsert_Click(object sender, EventArgs e)
        {
            id = "";
            enableFieldAndButton(true);
            clearField();
            generateId();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (tbName.Text == string.Empty || tbEmail.Text == string.Empty
              || tbHP.Text == string.Empty)
            {
                MessageBox.Show("All fields must be filled");
                return;
            }

            if (!tbEmail.Text.Contains("@"))
            {
                MessageBox.Show("Email must be valid format");
                return;
            }

            if (!tbHP.Text.All(char.IsDigit) || tbHP.Text.Length < 10 || tbHP.Text.Length > 12)
            {
                MessageBox.Show("Phone must be numeric and between 10-12 digits");
                return;
            }

            if (id != "")
            {
                var queryUpdate = db.Members.FirstOrDefault(x => x.MemberId == id);

                if (queryUpdate != null)
                {
                    queryUpdate.Name = tbName.Text;
                    queryUpdate.Email = tbEmail.Text;
                    queryUpdate.Handphone = tbHP.Text;

                    db.SubmitChanges();
                    MessageBox.Show("Update data successfully");
                    enableFieldAndButton(false);
                    clearField();
                    generateId();
                    showData();
                    id = "";
                    return;
                }
            }

            var queryNew = new Member();
            queryNew.MemberId = tbMemberId.Text;
            queryNew.Name = tbName.Text;
            queryNew.Email = tbEmail.Text;
            queryNew.Handphone = tbHP.Text;

            db.Members.InsertOnSubmit(queryNew);
            db.SubmitChanges();
            MessageBox.Show("Insert data successfully");
            enableFieldAndButton(false);
            clearField();
            generateId();
            showData();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = dgvData.Rows[e.RowIndex].Cells["MemberID"].Value.ToString();
                var query = db.Members.FirstOrDefault(x => x.MemberId == id);

                if (query != null)
                {
                    tbMemberId.Text = query.MemberId;
                    tbName.Text = query.Name;
                    tbEmail.Text = query.Email;
                    tbHP.Text = query.Handphone;
                    dtpExp.Value = query.Expired??DateTime.Now;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            enableFieldAndButton(false);
            clearField();
        }
     
    }
}