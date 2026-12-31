using Bank__Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank.User
{
    public partial class frmListUser : Form
    {
        public frmListUser()
        {
            InitializeComponent();
        }

        private void frmListUser_Load(object sender, EventArgs e)
        {
            DataTable _dtAllUserInfo = clsUser.GetAllUser();

            DataTable _dtUserInfo = _dtAllUserInfo.DefaultView.ToTable(false, "UserID", "UserName",
            "FullName", "PhoneNumber", "Password", "ShowClientInfo", "AddClient", "UpdateClient", "DeleteClient", "FindClient", "Transaction",
            "Manage Users", "LoginRegister");


            dgvListUser.DataSource = _dtUserInfo;

            if (dgvListUser.Rows.Count > 0)
            {
                dgvListUser.Columns[0].HeaderText = "User ID";
                dgvListUser.Columns[0].Width = 70;

                dgvListUser.Columns[1].HeaderText = "Username";
                dgvListUser.Columns[1].Width = 100;

                dgvListUser.Columns[2].HeaderText = "Full Name";
                dgvListUser.Columns[2].Width = 130;

                dgvListUser.Columns[3].HeaderText = "Phone Number";
                dgvListUser.Columns[3].Width = 110;

                dgvListUser.Columns[4].HeaderText = "Password";
                dgvListUser.Columns[4].Width = 100;

                dgvListUser.Columns[5].HeaderText = "Show Client Info";
                dgvListUser.Columns[5].Width = 70;

                dgvListUser.Columns[6].HeaderText = "Add Client";
                dgvListUser.Columns[6].Width = 70;

                dgvListUser.Columns[7].HeaderText = "Update Client";
                dgvListUser.Columns[7].Width = 70;

                dgvListUser.Columns[8].HeaderText = "Delete Client";
                dgvListUser.Columns[8].Width = 70;

                dgvListUser.Columns[9].HeaderText = "Find Client";
                dgvListUser.Columns[9].Width = 70;

                dgvListUser.Columns[10].HeaderText = "Transaction";
                dgvListUser.Columns[10].Width = 70;

                dgvListUser.Columns[11].HeaderText = "Manage Users";
                dgvListUser.Columns[11].Width = 70;

                dgvListUser.Columns[12].HeaderText = "Login Register";
                dgvListUser.Columns[12].Width = 70;


            }
        }
    }
}

