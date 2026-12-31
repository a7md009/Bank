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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Bank.Login_LoginRegister
{
    public partial class frmLogin : Form
    {
        /*
          public bool ShowClientInfo { get; set; }
        public bool AddClient { get; set; }
        public bool UpdateClient { get; set; }
        public bool DeleteClient { get; set; }
        public bool FindClient { get; set; }
        public bool Transaction { get; set; }
        public bool ManageUsers { get; set; }
        public bool LoginRegister { get; set; }
         */
        int Trials = 3;
        clsLoginRegister _loginRegister;
        string UserName, Password;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _AddLoginRegister()
        {
            _loginRegister = new clsLoginRegister();

            _loginRegister.LoginDate = DateTime.Now;
            _loginRegister.UserName = UserName;
            _loginRegister.Password = Password;

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
             UserName = txtUserName.Text;
             Password = txtPassword.Text;

            if (clsUser.IsUserExistByUserNameandPassword(UserName, Password))
            {
                _AddLoginRegister();

                if (_loginRegister.Save())
                {
                    Form1 frm = new Form1(UserName);
                    frm.ShowDialog();
                    this.Hide();
                }
            }
            else
            {
                Trials--;

                if(Trials > 0)
                {
                    MessageBox.Show("Wrong Credential. You Still Have " + Trials  + "Trials" , "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Sorry you Have been Logged Out Of Sysytem Please Contact Your Admin", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }

            }
        }
    }
}
