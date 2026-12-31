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

namespace Bank.User
{
    public partial class frmDeleteUser : Form
    {
        public frmDeleteUser()
        {
            InitializeComponent();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int UserID = ctrlUserInfo1.UserID;

            if (MessageBox.Show("Are You Sure You Want To Delete That User", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsUser.DeleteUser(UserID))
                    MessageBox.Show("Deleted Succefully", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Error Occured : Couldn't Delete", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

    }
}

