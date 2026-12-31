using Bank.Client;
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
    public partial class frmWithdraw : Form
    {
        private int _ClientID;
        clsClient _Client;

        public frmWithdraw()
        {
            InitializeComponent();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            _ClientID = Convert.ToInt32(txtClientID.Text);

            ctrlClientInfo1.LoadClientInfo(_ClientID);
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {

            _Client = clsClient.GetInfoClientByClientID(_ClientID);

            decimal WithdrawAmount = Convert.ToDecimal(txtDepositAmount.Text);

            if(WithdrawAmount > _Client.BALANCE)
            {
                MessageBox.Show("Withdraw Amount Can't Exceed Balance ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            decimal NewBalance = _Client.BALANCE - WithdrawAmount;

            bool isUpdated = clsClient.UpdateClientBalance(_ClientID, NewBalance);

            if (isUpdated)
            {
                MessageBox.Show("Withdrawal completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ctrlClientInfo1.LoadClientInfo(_ClientID);
            }
            else
            {
                MessageBox.Show("Failed to update client balance.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
