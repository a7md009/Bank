using Bank__Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank.Transaction
{
    public partial class frmTotalBalancies : Form
    {
        private void _LoadStudentInfoTable()
        {
            DataTable _dtAllClientBalanciesInfo = clsClient.GetAllClientsBalancies();

            DataTable _dtClientBalanciesInfo = _dtAllClientBalanciesInfo.DefaultView.ToTable(false, "ClientID", "FirstName",
               "Lastname", "AcountNumber", "Balance");


            dgvClientTotalBalancies.DataSource = _dtClientBalanciesInfo;

            if (dgvClientTotalBalancies.Rows.Count > 0)
            {
                dgvClientTotalBalancies.Columns[0].HeaderText = "ClientID";
                dgvClientTotalBalancies.Columns[0].Width = 110;

                dgvClientTotalBalancies.Columns[1].HeaderText = "Student Name";
                dgvClientTotalBalancies.Columns[1].Width = 110;

                dgvClientTotalBalancies.Columns[2].HeaderText = "Section Name";
                dgvClientTotalBalancies.Columns[2].Width = 110;

                dgvClientTotalBalancies.Columns[3].HeaderText = "Stage Name";
                dgvClientTotalBalancies.Columns[3].Width = 110;

                dgvClientTotalBalancies.Columns[3].HeaderText = "Division Name";
                dgvClientTotalBalancies.Columns[3].Width = 110;

                dgvClientTotalBalancies.Columns[3].HeaderText = "Gender Type";
                dgvClientTotalBalancies.Columns[3].Width = 110;

                dgvClientTotalBalancies.Columns[3].HeaderText = "YearOfBearth";
                dgvClientTotalBalancies.Columns[3].Width = 110;

            }
        }

        public frmTotalBalancies()
        {
            InitializeComponent();
        }

        int SumOfTotalClientBalancies = clsClient.GetTotalSumOfClientBalancies();


        
        private void frmTotalBalancies_Load(object sender, EventArgs e)
        {
            _LoadStudentInfoTable();

            lblTotalBalancies.Text = SumOfTotalClientBalancies.ToString();
        }


       
    }
}
