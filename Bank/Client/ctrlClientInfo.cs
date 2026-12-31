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
    public partial class ctrlClientInfo : UserControl
    {
        clsClient _client;

        public ctrlClientInfo()
        {
            InitializeComponent();
        }

        public void LoadClientInfo(int ClientID)
        {
            _client = clsClient.GetInfoClientByClientID(ClientID);

            if( _client == null )
            {
                MessageBox.Show("No Client With ID = " + ClientID, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            lblClientID.Text = _client.CLIENTID.ToString();
            lblAccountNumber.Text = _client.ACOUNTNUMBER.ToString();
            lblAddress.Text = _client.ADDRESS.ToString();
            lblBalance.Text = _client.BALANCE.ToString();
            lblEmail.Text = _client.EMAIL.ToString();
            lblFirstName.Text = _client.FIRSTNAME.ToString();
            lblLastName.Text = _client.LASTNAME.ToString();
            lblPhone.Text = _client.PHONE.ToString();
            lblPinCode.Text = _client.PINCODE.ToString();

        }

    }
}
