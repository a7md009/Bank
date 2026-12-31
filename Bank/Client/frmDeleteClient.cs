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
    public partial class frmDeleteClient : Form
    {

        private int _ClientID;

        public frmDeleteClient()
        {
            InitializeComponent();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
             _ClientID = Convert.ToInt32(txtClientID.Text);

            ctrlClientInfo1.LoadClientInfo(_ClientID);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Delete That Client", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsClient.DeleteClient(_ClientID))
                    MessageBox.Show("Deleted Succefully", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Error Occured : Couldn't Delete", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }


        }
    }
}
