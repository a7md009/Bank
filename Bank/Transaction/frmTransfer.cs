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
    public partial class frmTransfer : Form
    {

        private int _FromAccountID;
        private int _ToAccountID;

        clsClient _FromClient;
        clsClient _ToClient;

        public frmTransfer()
        {
            InitializeComponent();
        }


        private void btnFindfromAccount_Click(object sender, EventArgs e)
        {
            _FromAccountID = Convert.ToInt32(txtFromAccount.Text);

            ctrlClientInfo1.LoadClientInfo(_FromAccountID);
        }

        private void btnFindToAccount_Click(object sender, EventArgs e)
        {
            _ToAccountID = Convert.ToInt32(txtToClient.Text);

            ctrlClientInfo2.LoadClientInfo(_ToAccountID);
        }
        private void btnTransfer_Click(object sender, EventArgs e)
        {
            _FromClient = clsClient.GetInfoClientByClientID(_FromAccountID);

            _ToClient = clsClient.GetInfoClientByClientID(_ToAccountID);

            if (_FromClient == null || _ToClient == null)
            {
                MessageBox.Show("Invalid account number(s).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_FromClient == _ToClient )
            {
                MessageBox.Show("You Must Choose 2 Diffrent Accounts.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Invalid amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal Amount = Convert.ToDecimal(txtAmount.Text);

            bool Result = clstransfer.Transfer(_FromAccountID, _ToAccountID, Amount);

            if (Result)
            {
                lblTransferStatus.Text = "✅ Transfer completed successfully.";

                MessageBox.Show("✅ Transfer successful.");

                // ✴️ تحديث بيانات العميلين بعد التحويل
                ctrlClientInfo1.LoadClientInfo(_FromAccountID);
                ctrlClientInfo2.LoadClientInfo(_ToAccountID);
            }
            else
            {
                lblTransferStatus.Text = "❌ Transfer failed.";
            }
        }


    }
}
