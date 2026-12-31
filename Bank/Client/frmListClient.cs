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

namespace Bank.Client
{
    public partial class frmListClient : Form
    {




        public frmListClient()
        {
            InitializeComponent();
        }

        private void _LoadClientInfoTable()
        {
            DataTable dtAllStudentInfo = clsClient.GetAllClient();

            DataTable dtStudentInfo = dtAllStudentInfo.DefaultView.ToTable(false,
                "ClientID", "FirstName", "Lastname", "Balance", "PinCode",
                "Email", "AcountNumber", "Phone", "Address");

            dgvListClient.DataSource = dtStudentInfo;

            if (dgvListClient.Rows.Count > 0)
            {
                dgvListClient.Columns[0].HeaderText = "ClientID";
                dgvListClient.Columns[0].Width = 100;

                dgvListClient.Columns[1].HeaderText = "FirstName";
                dgvListClient.Columns[1].Width = 100;

                dgvListClient.Columns[2].HeaderText = "Lastname";
                dgvListClient.Columns[2].Width = 100;

                dgvListClient.Columns[3].HeaderText = "Balance";
                dgvListClient.Columns[3].Width = 100;

                dgvListClient.Columns[4].HeaderText = "PinCode";
                dgvListClient.Columns[4].Width = 100;

                dgvListClient.Columns[5].HeaderText = "Email";
                dgvListClient.Columns[5].Width = 100;

                dgvListClient.Columns[6].HeaderText = "AcountNumber";
                dgvListClient.Columns[6].Width = 100;

                dgvListClient.Columns[7].HeaderText = "Phone";
                dgvListClient.Columns[7].Width = 100;

                dgvListClient.Columns[8].HeaderText = "Address";
                dgvListClient.Columns[8].Width = 100;
            }

        }
        

        private void frmListClient_Load(object sender, EventArgs e)
        {
            _LoadClientInfoTable();

            
        }
    }
}
