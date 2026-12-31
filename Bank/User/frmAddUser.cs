using Bank__Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank.User
{
    public partial class frmAddUser : Form
    {
        clsUser _User;

        public frmAddUser()
        {
            InitializeComponent();
        }

        private void _ResetDefaultValues()
        {
            txtFullName.Text = "";
            txtPassword.Text = "";
            txtPhone.Text = "";
            txtUserName.Text = "";

            chkAll.Checked = false;
            chkAddClient.Checked = false;
            chkUpdateClient.Checked = false;
            chkDeleteClient.Checked = false;
            chkFindClient.Checked = false;
            chkShowClientInfo.Checked = false;
            chkTransaction.Checked = false;
            chkManageUsers.Checked = false;
            chkLoginRegister.Checked = false;

            _User = new clsUser();
        }

        private void frmAddUser_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            _User.UserName = txtUserName.Text;
            _User.Password = txtPassword.Text;
            _User.FullName = txtFullName.Text;
            _User.PhoneNumber = Convert.ToInt32(txtPhone.Text);

            _User.ShowClientInfo = chkShowClientInfo.Checked;
            _User.AddClient = chkAddClient.Checked;
            _User.UpdateClient = chkUpdateClient.Checked;
            _User.DeleteClient = chkDeleteClient.Checked;
            _User.FindClient = chkFindClient.Checked;
            _User.Transaction = chkTransaction.Checked;
            _User.ManageUsers = chkManageUsers.Checked;
            _User.LoginRegister = chkLoginRegister.Checked;

            if(_User.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblUserID.Text = _User.UserID.ToString();

            }
            else
            {
                MessageBox.Show("Error Occurred: Couldn't Save", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = chkAll.Checked;

            chkAll.Checked = isChecked;
            chkAddClient.Checked = isChecked;
            chkUpdateClient.Checked = isChecked;
            chkDeleteClient.Checked = isChecked;
            chkFindClient.Checked = isChecked;
            chkShowClientInfo.Checked = isChecked;
            chkTransaction.Checked = isChecked;
            chkManageUsers.Checked = isChecked;
            chkLoginRegister.Checked = isChecked;
        }
    }
}
