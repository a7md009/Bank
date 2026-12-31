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
    public partial class frmDeposit : Form
    {
        private int _ClientID;
        clsClient _Client;

        public frmDeposit()
        {
            InitializeComponent();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            _ClientID = Convert.ToInt32(txtClientID.Text);

            ctrlClientInfo1.LoadClientInfo(_ClientID);
        }

        private void btnDeposit_Click_1(object sender, EventArgs e)
        {
            _Client = clsClient.GetInfoClientByClientID(_ClientID);

            decimal AddedAmount = Convert.ToDecimal(txtDepositAmount.Text);

            decimal NewBalance = _Client.BALANCE + AddedAmount;

            bool result = clsClient.UpdateClientBalance(_ClientID, NewBalance);

            if (result)
                MessageBox.Show("Balance updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Failed to update balance.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


            ctrlClientInfo1.LoadClientInfo(_ClientID);

        }

        private void txtClientID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
