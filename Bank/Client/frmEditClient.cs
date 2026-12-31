using Bank__Bussiness;
using System;
using System.Collections;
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
    public partial class frmEditClient : Form
    {
        private int _ClientID;
        clsClient _Client;

        public frmEditClient()
        {
            InitializeComponent();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            _ClientID = Convert.ToInt32(txtClientID.Text);

            ctrlClientInfo1.LoadClientInfo(_ClientID);

            _LoadClientInfo(_ClientID);

        }

        private void _LoadClientInfo(int ClientID)
        {
            _Client = clsClient.GetInfoClientByClientID(ClientID);

            if (_Client == null)
            {
                MessageBox.Show("No Client With ID = " + ClientID, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); this.Close();

                return;
            }

            lblClientID.Text = _Client.CLIENTID.ToString();
            lblAccountNumber.Text = _Client.ACOUNTNUMBER.ToString();
            txtBalance.Text = _Client.BALANCE.ToString();
            txtEmail.Text =_Client.EMAIL.ToString();
            txtFirstName.Text =_Client.FIRSTNAME.ToString();
            txtLastName.Text =_Client.LASTNAME.ToString();
            txtPhone.Text = _Client.PHONE.ToString();
            txtPinCode.Text = _Client.PINCODE.ToString();
            txtAddress.Text = _Client.ADDRESS.ToString();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            _Client.ACOUNTNUMBER = lblAccountNumber.Text;
            _Client.BALANCE = Convert.ToDecimal(txtBalance.Text);
            _Client.EMAIL = txtEmail.Text;
            _Client.FIRSTNAME = txtFirstName.Text;
            _Client.LASTNAME = txtLastName.Text;
            _Client.PHONE = Convert.ToInt32(txtPhone.Text);
            _Client.PINCODE = txtPinCode.Text;
            _Client.ADDRESS = txtAddress.Text;

            if (_Client.Save())
            {             
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error Occurred: Couldn't Save", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void txtClientID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
