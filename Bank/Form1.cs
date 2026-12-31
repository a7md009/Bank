using Bank.Client;
using Bank.Currency_Exchange;
using Bank.Login_LoginRegister;
using Bank.Transaction;
using Bank.User;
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

namespace Bank
{
    public partial class Form1 : Form
    {
        clsUser _User;

        public Form1(string UserName)
        {
            InitializeComponent();

            _User = clsUser.Find(UserName);
        }

        private void OpenFormInMDIMaximized(Form form)
        {
            // إغلاق كل الفورمات المفتوحة داخل الـ MDI
            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }

            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }


       
        bool isExpanded = false;
        private void button7_Click(object sender, EventArgs e)
        {
            if (_User.Transaction == true)
            {
                isExpanded = !isExpanded;

                btnDeposit.Visible = isExpanded;
                btnWithdraw.Visible = isExpanded;
                btnTotalBalancies.Visible = isExpanded;
                btnTransfer.Visible = isExpanded;
                btnTransferLogList.Visible = isExpanded;

                btnDeposit.Top = btnTransaction.Bottom + 5;
                btnWithdraw.Top = btnDeposit.Bottom + 5;
                btnTotalBalancies.Top = btnWithdraw.Bottom + 5;
                btnTransfer.Top = btnTransferLogList.Top + 5;
                btnTransferLogList.Top = btnTransferLogList.Top + 5;
            }
            else
            {
                MessageBox.Show("Sorry you don't Have Access for This Action", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

 

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            if (_User.ManageUsers == true)
            {
                isExpanded = !isExpanded;

                btnShowUserList.Visible = isExpanded;
                btnAddNewUser.Visible = isExpanded;
                btnDeleteUser.Visible = isExpanded;
                btnUpdateUser.Visible = isExpanded;
                btnFindUser.Visible = isExpanded;

                btnShowUserList.Top = btnShowUserList.Bottom + 5;
                btnAddNewUser.Top = btnAddNewUser.Bottom + 5;
                btnDeleteUser.Top = btnDeleteUser.Bottom + 5;
                btnUpdateUser.Top = btnUpdateUser.Bottom + 5;
                btnFindUser.Top = btnFindUser.Bottom + 5;
            }
            else
            {
                MessageBox.Show("Sorry you don't Have Access for This Action", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        frmAddClient AddClient;
        private void btnAddNewClient_Click(object sender, EventArgs e)
        {
            if (_User.AddClient == true)
            {
                AddClient = new frmAddClient();
                OpenFormInMDIMaximized(AddClient);
            }
            else
            {
                MessageBox.Show("Sorry you don't Have Access for This Action", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        frmListClient ListClient;
        private void btnShowClientList_Click(object sender, EventArgs e)
        {
            if(_User.ShowClientInfo == true)
            {
                ListClient = new frmListClient();
                OpenFormInMDIMaximized(ListClient);
            }
            else
            {
                MessageBox.Show("Sorry you don't Have Access for This Action", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        frmDeleteClient DeleteClient;
        private void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (_User.DeleteClient == true)
            {
                DeleteClient = new frmDeleteClient();
                OpenFormInMDIMaximized(DeleteClient);
            }
            else
            {
                MessageBox.Show("Sorry you don't Have Access for This Action", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        frmEditClient EditClient;
        private void btnUpdateClient_Click(object sender, EventArgs e)
        {
            if (_User.UpdateClient == true)
            {
                EditClient = new frmEditClient();
                OpenFormInMDIMaximized(EditClient);
            }
            else
            {
                MessageBox.Show("Sorry you don't Have Access for This Action", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        frmFindClient FindClient;
        private void btnFindClient_Click(object sender, EventArgs e)
        {
            if (_User.FindClient == true) 
            {
                FindClient = new frmFindClient();
                OpenFormInMDIMaximized(FindClient);
            }
            else
            {
                MessageBox.Show("Sorry you don't Have Access for This Action", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        frmDeposit Deposit;
        private void btnDeposit_Click(object sender, EventArgs e)
        {
            Deposit = new frmDeposit();
            OpenFormInMDIMaximized(Deposit);
        }

        frmWithdraw Withdraw;
        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            Withdraw = new frmWithdraw();
           OpenFormInMDIMaximized(Withdraw);
        }

        frmTotalBalancies TotalBalancies;
        private void btnTotalBalancies_Click(object sender, EventArgs e)
        {
            TotalBalancies = new frmTotalBalancies();
            OpenFormInMDIMaximized(TotalBalancies);
        }

        frmTransfer Transfer;
        private void btnTransfer_Click(object sender, EventArgs e)
        {
           Transfer = new frmTransfer();
           OpenFormInMDIMaximized (Transfer);
        }

        frmTransferLogList TransferLogList;
        private void btnTransferLogList_Click(object sender, EventArgs e)
        {
            TransferLogList = new frmTransferLogList();
            OpenFormInMDIMaximized(TransferLogList);
        }

        frmAddUser AddUser;
        void btnAddNewUser_Click(object sender, EventArgs e)
        {
            AddUser = new frmAddUser();
            OpenFormInMDIMaximized(AddUser);
        }

        frmUpdateUser UpdateUser;
        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            UpdateUser = new frmUpdateUser();
            OpenFormInMDIMaximized(UpdateUser);
        }

        frmListUser ListUser;
        private void btnShowUserList_Click(object sender, EventArgs e)
        {
            ListUser = new frmListUser();
            OpenFormInMDIMaximized(ListUser);
        }

        frmDeleteUser DeleteUser;
        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            DeleteUser = new frmDeleteUser();
            OpenFormInMDIMaximized(DeleteUser);
        }

        frmUserInfo UserInfo;
        private void btnFindUser_Click(object sender, EventArgs e)
        {
            UserInfo = new frmUserInfo();
            OpenFormInMDIMaximized(UserInfo);
        }

        frmLoginRegisterList LoginRegisterList;
        private void btnoginRegister_Click(object sender, EventArgs e)
        {
            if(_User.LoginRegister == true)
            {
                LoginRegisterList = new frmLoginRegisterList();
                OpenFormInMDIMaximized(LoginRegisterList);
            }
            else
            {
                MessageBox.Show("Sorry you don't Have Access for This Action", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        frmCurrencyExhange currencyExhange;
        private void btnCurrencyExchange_Click(object sender, EventArgs e)
        {
            currencyExhange = new frmCurrencyExhange();
            OpenFormInMDIMaximized(currencyExhange);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
