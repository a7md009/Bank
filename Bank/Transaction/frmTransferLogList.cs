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

namespace Bank.Transaction
{
    public partial class frmTransferLogList : Form
    {
        public frmTransferLogList()
        {
            InitializeComponent();
        }

        private void _LoadStudentInfoTable()
        {
            DataTable _dtAllTransferLogList = clstransfer.GetAllTransferLog();

            DataTable _dtStudentInfo = _dtAllTransferLogList.DefaultView.ToTable(false, "TransferID", "Date",
               "SourceAccount", "DestinationAccount", "Amount", "SourceBalance", "DestinationBalance");

            dgvTransferLogList.DataSource = _dtStudentInfo;

            if (dgvTransferLogList.Rows.Count > 0)
            {
                dgvTransferLogList.Columns[0].HeaderText = "TransferID";
                dgvTransferLogList.Columns[0].Width = 110;

                dgvTransferLogList.Columns[1].HeaderText = "Date";
                dgvTransferLogList.Columns[1].Width = 110;

                dgvTransferLogList.Columns[2].HeaderText = "Source Account";
                dgvTransferLogList.Columns[2].Width = 110;

                dgvTransferLogList.Columns[3].HeaderText = "Destination Account";
                dgvTransferLogList.Columns[3].Width = 110;

                dgvTransferLogList.Columns[3].HeaderText = "Amount";
                dgvTransferLogList.Columns[3].Width = 110;

                dgvTransferLogList.Columns[3].HeaderText = "Source Balance";
                dgvTransferLogList.Columns[3].Width = 110;

                dgvTransferLogList.Columns[3].HeaderText = "Destination Balance";
                dgvTransferLogList.Columns[3].Width = 110;

            }
        }

        private void frmTransferLogList_Load(object sender, EventArgs e)
        {
            _LoadStudentInfoTable();
        }
    }
}
