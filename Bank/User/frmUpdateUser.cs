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
    public partial class frmUpdateUser : Form
    {

        int _UserID = -1;
        clsUser _User;

        public frmUpdateUser()
        {
            InitializeComponent();

        }

        private  void frmUpdateUser_Load(object sender, EventArgs e)
        {
            ctrlUserInfo1.OnUserFound += ctrlUserInfo1_OnUserFound;
        }

        private void LoadInfo()
        {

            _User = clsUser.Find(_UserID);

            if (_User == null)
            {
                MessageBox.Show("No Person With ID = " + _UserID, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                return;
            }

            lblUserID.Text = _User.UserID.ToString();
            txtFullName.Text = _User.FullName;
            txtPassword.Text = _User.Password;
            txtPhone.Text = Convert.ToString(_User.PhoneNumber);
            txtUserName.Text = _User.UserName;

            chkAddClient.Checked = _User.AddClient;
            chkUpdateClient.Checked = _User.UpdateClient;
            chkDeleteClient.Checked = _User.DeleteClient;
            chkFindClient.Checked = _User.FindClient;
            chkShowClientInfo.Checked = _User.ShowClientInfo;
            chkTransaction.Checked = _User.Transaction;
            chkManageUsers.Checked = _User.ManageUsers;
            chkLoginRegister.Checked = _User.LoginRegister;

        }
        private void btnUpdate_Click(object sender, EventArgs e)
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

            if (_User.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblUserID.Text = _User.UserID.ToString();

            }
            else
            {
                MessageBox.Show("Error Occurred: Couldn't Save", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void ctrlUserInfo1_OnUserFound(int UserID)
        {
            _UserID = UserID;

            LoadInfo();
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
