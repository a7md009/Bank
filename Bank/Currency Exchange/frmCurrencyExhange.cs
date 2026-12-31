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

namespace Bank.Currency_Exchange
{
    public partial class frmCurrencyExhange : Form
    {
        public frmCurrencyExhange()
        {
            InitializeComponent();
        }

        private static DataTable _dtAllCurrencyExhange = clsCurrencyExchange.GetAllCurrencyExchange();


        private DataTable _dtCurrencyExhange = _dtAllCurrencyExhange.DefaultView.ToTable(false, "RateID", "FromCurrencyCode",
            "FromCurrencyName", "ToCurrencyCode", "ToCurrencyName", "Rate", "RateDate");

        private void _LoadCurrencyExhangeTable()
        {
            dgvLoginRegisterList.DataSource = _dtCurrencyExhange;

            if (dgvLoginRegisterList.Rows.Count > 0)
            {
                dgvLoginRegisterList.Columns[0].HeaderText = "RateID";
                dgvLoginRegisterList.Columns[0].Width = 110;

                dgvLoginRegisterList.Columns[1].HeaderText = "FromCurrencyCode";
                dgvLoginRegisterList.Columns[1].Width = 110;

                dgvLoginRegisterList.Columns[2].HeaderText = "FromCurrencyName";
                dgvLoginRegisterList.Columns[2].Width = 110;

                dgvLoginRegisterList.Columns[3].HeaderText = "ToCurrencyCode";
                dgvLoginRegisterList.Columns[3].Width = 110;

                dgvLoginRegisterList.Columns[4].HeaderText = "ToCurrencyName";
                dgvLoginRegisterList.Columns[4].Width = 110;

                dgvLoginRegisterList.Columns[5].HeaderText = "Rate";
                dgvLoginRegisterList.Columns[5].Width = 110;

                dgvLoginRegisterList.Columns[6].HeaderText = "RateDate";
                dgvLoginRegisterList.Columns[6].Width = 110;

            }
        }


        private void frmCurrencyExhange_Load(object sender, EventArgs e)
        {
            _LoadCurrencyExhangeTable();
        }
    }
}
