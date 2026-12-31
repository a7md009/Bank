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
    public partial class frmFindClient : Form
    {

        private int _ClientID;

        public frmFindClient()
        {
            InitializeComponent();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            _ClientID = Convert.ToInt32(txtClientID.Text);

            ctrlClientInfo1.LoadClientInfo(_ClientID);
        }
    }
}
