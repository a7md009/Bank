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

namespace Bank.Login_LoginRegister
{
    public partial class frmLoginRegisterList : Form
    {
        public frmLoginRegisterList()
        {
            InitializeComponent();
        }

        private static DataTable _dtAllLoginRegister = clsLoginRegister.GetAllLoginRegister();

        private DataTable _dtLoginRegister = _dtAllLoginRegister.DefaultView.ToTable(false, "LoginID", "LoginDate",
            "UserName", "Password");


        private void _LoadLoginRegisterInfoTable()
        {
            dgvLoginRegisterList.DataSource = _dtLoginRegister;

            if (dgvLoginRegisterList.Rows.Count > 0)
            {
                dgvLoginRegisterList.Columns[0].HeaderText = "LoginID";
                dgvLoginRegisterList.Columns[0].Width = 110;

                dgvLoginRegisterList.Columns[1].HeaderText = "LoginDate";
                dgvLoginRegisterList.Columns[1].Width = 110;

                dgvLoginRegisterList.Columns[2].HeaderText = "User Name";
                dgvLoginRegisterList.Columns[2].Width = 110;

                dgvLoginRegisterList.Columns[3].HeaderText = "Password";
                dgvLoginRegisterList.Columns[3].Width = 110;


            }
        }
        private void frmLoginRegisterList_Load(object sender, EventArgs e)
        {
            _LoadLoginRegisterInfoTable();
        }
    }
}
