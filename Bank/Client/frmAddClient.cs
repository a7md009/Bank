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
    public partial class frmAddClient : Form
    {
        clsClient _Client;

        public frmAddClient()
        {
            InitializeComponent();
        }

        private void _ResetDefaultValues()
        {
            _Client = new clsClient();

            lblClientID.Text = "[????]";
            txtAccountNumber.Text = "";
            txtBalance.Text = "";
            txtEmail.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtPhone.Text = "";
            txtPinCode.Text = "";
            txtAddress.Text = "";
                
        }

        private void frmAddClient_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string AcountNumber = txtAccountNumber.Text;

            if (clsClient.IsAccountNumberExist(AcountNumber))
            {
                MessageBox.Show("Account Number Is Reapeted Please Choose Another One.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                return ;
            }

            _Client.ACOUNTNUMBER = txtAccountNumber.Text;
            _Client.BALANCE = Convert.ToDecimal(txtBalance.Text);
            _Client.EMAIL = txtEmail.Text;
            _Client.FIRSTNAME = txtFirstName.Text;
            _Client.LASTNAME = txtLastName.Text;
            _Client.PHONE = Convert.ToInt32(txtPhone.Text);
            _Client.PINCODE = txtPinCode.Text;
            _Client.ADDRESS = txtAddress.Text;

            if(_Client.Save())
            {
                lblClientID.Text = _Client.CLIENTID.ToString();

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error Occurred: Couldn't Save", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }
    }
}
