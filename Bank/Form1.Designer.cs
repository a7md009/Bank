namespace Bank
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnShowClientList = new System.Windows.Forms.Button();
            this.btnAddNewClient = new System.Windows.Forms.Button();
            this.btnDeleteClient = new System.Windows.Forms.Button();
            this.btnUpdateClient = new System.Windows.Forms.Button();
            this.btnFindClient = new System.Windows.Forms.Button();
            this.btnTransaction = new System.Windows.Forms.Button();
            this.btnDeposit = new System.Windows.Forms.Button();
            this.btnWithdraw = new System.Windows.Forms.Button();
            this.btnTotalBalancies = new System.Windows.Forms.Button();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.btnTransferLogList = new System.Windows.Forms.Button();
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.btnShowUserList = new System.Windows.Forms.Button();
            this.btnAddNewUser = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.btnUpdateUser = new System.Windows.Forms.Button();
            this.btnFindUser = new System.Windows.Forms.Button();
            this.btnoginRegister = new System.Windows.Forms.Button();
            this.btnCurrencyExchange = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.pictureBox1);
            this.flowLayoutPanel1.Controls.Add(this.btnShowClientList);
            this.flowLayoutPanel1.Controls.Add(this.btnAddNewClient);
            this.flowLayoutPanel1.Controls.Add(this.btnDeleteClient);
            this.flowLayoutPanel1.Controls.Add(this.btnUpdateClient);
            this.flowLayoutPanel1.Controls.Add(this.btnFindClient);
            this.flowLayoutPanel1.Controls.Add(this.btnTransaction);
            this.flowLayoutPanel1.Controls.Add(this.btnDeposit);
            this.flowLayoutPanel1.Controls.Add(this.btnWithdraw);
            this.flowLayoutPanel1.Controls.Add(this.btnTotalBalancies);
            this.flowLayoutPanel1.Controls.Add(this.btnTransfer);
            this.flowLayoutPanel1.Controls.Add(this.btnTransferLogList);
            this.flowLayoutPanel1.Controls.Add(this.btnManageUsers);
            this.flowLayoutPanel1.Controls.Add(this.btnShowUserList);
            this.flowLayoutPanel1.Controls.Add(this.btnAddNewUser);
            this.flowLayoutPanel1.Controls.Add(this.btnDeleteUser);
            this.flowLayoutPanel1.Controls.Add(this.btnUpdateUser);
            this.flowLayoutPanel1.Controls.Add(this.btnFindUser);
            this.flowLayoutPanel1.Controls.Add(this.btnoginRegister);
            this.flowLayoutPanel1.Controls.Add(this.btnCurrencyExchange);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(160, 577);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Bank.Properties.Resources.bank33;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(152, 83);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // btnShowClientList
            // 
            this.btnShowClientList.Location = new System.Drawing.Point(3, 92);
            this.btnShowClientList.Name = "btnShowClientList";
            this.btnShowClientList.Size = new System.Drawing.Size(155, 34);
            this.btnShowClientList.TabIndex = 2;
            this.btnShowClientList.Text = "Show Client List";
            this.btnShowClientList.UseVisualStyleBackColor = true;
            this.btnShowClientList.Click += new System.EventHandler(this.btnShowClientList_Click);
            // 
            // btnAddNewClient
            // 
            this.btnAddNewClient.Location = new System.Drawing.Point(3, 132);
            this.btnAddNewClient.Name = "btnAddNewClient";
            this.btnAddNewClient.Size = new System.Drawing.Size(155, 34);
            this.btnAddNewClient.TabIndex = 3;
            this.btnAddNewClient.Text = "Add New Client";
            this.btnAddNewClient.UseVisualStyleBackColor = true;
            this.btnAddNewClient.Click += new System.EventHandler(this.btnAddNewClient_Click);
            // 
            // btnDeleteClient
            // 
            this.btnDeleteClient.Location = new System.Drawing.Point(3, 172);
            this.btnDeleteClient.Name = "btnDeleteClient";
            this.btnDeleteClient.Size = new System.Drawing.Size(155, 34);
            this.btnDeleteClient.TabIndex = 4;
            this.btnDeleteClient.Text = "Delete Client";
            this.btnDeleteClient.UseVisualStyleBackColor = true;
            this.btnDeleteClient.Click += new System.EventHandler(this.btnDeleteClient_Click);
            // 
            // btnUpdateClient
            // 
            this.btnUpdateClient.Location = new System.Drawing.Point(3, 212);
            this.btnUpdateClient.Name = "btnUpdateClient";
            this.btnUpdateClient.Size = new System.Drawing.Size(155, 34);
            this.btnUpdateClient.TabIndex = 5;
            this.btnUpdateClient.Text = "Update Client";
            this.btnUpdateClient.UseVisualStyleBackColor = true;
            this.btnUpdateClient.Click += new System.EventHandler(this.btnUpdateClient_Click);
            // 
            // btnFindClient
            // 
            this.btnFindClient.Location = new System.Drawing.Point(3, 252);
            this.btnFindClient.Name = "btnFindClient";
            this.btnFindClient.Size = new System.Drawing.Size(155, 34);
            this.btnFindClient.TabIndex = 6;
            this.btnFindClient.Text = "Find Client";
            this.btnFindClient.UseVisualStyleBackColor = true;
            this.btnFindClient.Click += new System.EventHandler(this.btnFindClient_Click);
            // 
            // btnTransaction
            // 
            this.btnTransaction.Location = new System.Drawing.Point(3, 292);
            this.btnTransaction.Name = "btnTransaction";
            this.btnTransaction.Size = new System.Drawing.Size(155, 34);
            this.btnTransaction.TabIndex = 7;
            this.btnTransaction.Text = "Transaction";
            this.btnTransaction.UseVisualStyleBackColor = true;
            this.btnTransaction.Click += new System.EventHandler(this.button7_Click);
            // 
            // btnDeposit
            // 
            this.btnDeposit.BackColor = System.Drawing.Color.DarkGray;
            this.btnDeposit.Location = new System.Drawing.Point(3, 332);
            this.btnDeposit.Name = "btnDeposit";
            this.btnDeposit.Size = new System.Drawing.Size(152, 31);
            this.btnDeposit.TabIndex = 14;
            this.btnDeposit.Text = "Deposit";
            this.btnDeposit.UseVisualStyleBackColor = false;
            this.btnDeposit.Visible = false;
            this.btnDeposit.Click += new System.EventHandler(this.btnDeposit_Click);
            // 
            // btnWithdraw
            // 
            this.btnWithdraw.BackColor = System.Drawing.Color.DarkGray;
            this.btnWithdraw.Location = new System.Drawing.Point(3, 369);
            this.btnWithdraw.Name = "btnWithdraw";
            this.btnWithdraw.Size = new System.Drawing.Size(152, 31);
            this.btnWithdraw.TabIndex = 15;
            this.btnWithdraw.Text = "Withdraw";
            this.btnWithdraw.UseVisualStyleBackColor = false;
            this.btnWithdraw.Visible = false;
            this.btnWithdraw.Click += new System.EventHandler(this.btnWithdraw_Click);
            // 
            // btnTotalBalancies
            // 
            this.btnTotalBalancies.BackColor = System.Drawing.Color.DarkGray;
            this.btnTotalBalancies.Location = new System.Drawing.Point(3, 406);
            this.btnTotalBalancies.Name = "btnTotalBalancies";
            this.btnTotalBalancies.Size = new System.Drawing.Size(152, 31);
            this.btnTotalBalancies.TabIndex = 16;
            this.btnTotalBalancies.Text = "TotalBalancies";
            this.btnTotalBalancies.UseVisualStyleBackColor = false;
            this.btnTotalBalancies.Visible = false;
            this.btnTotalBalancies.Click += new System.EventHandler(this.btnTotalBalancies_Click);
            // 
            // btnTransfer
            // 
            this.btnTransfer.BackColor = System.Drawing.Color.DarkGray;
            this.btnTransfer.Location = new System.Drawing.Point(3, 443);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(152, 31);
            this.btnTransfer.TabIndex = 25;
            this.btnTransfer.Text = "Transfer";
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Visible = false;
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);
            // 
            // btnTransferLogList
            // 
            this.btnTransferLogList.BackColor = System.Drawing.Color.DarkGray;
            this.btnTransferLogList.Location = new System.Drawing.Point(3, 480);
            this.btnTransferLogList.Name = "btnTransferLogList";
            this.btnTransferLogList.Size = new System.Drawing.Size(152, 31);
            this.btnTransferLogList.TabIndex = 26;
            this.btnTransferLogList.Text = "Transfer Log List";
            this.btnTransferLogList.UseVisualStyleBackColor = false;
            this.btnTransferLogList.Visible = false;
            this.btnTransferLogList.Click += new System.EventHandler(this.btnTransferLogList_Click);
            // 
            // btnManageUsers
            // 
            this.btnManageUsers.Location = new System.Drawing.Point(3, 517);
            this.btnManageUsers.Name = "btnManageUsers";
            this.btnManageUsers.Size = new System.Drawing.Size(152, 31);
            this.btnManageUsers.TabIndex = 17;
            this.btnManageUsers.Text = "Manage Users";
            this.btnManageUsers.UseVisualStyleBackColor = true;
            this.btnManageUsers.Click += new System.EventHandler(this.btnManageUsers_Click);
            // 
            // btnShowUserList
            // 
            this.btnShowUserList.BackColor = System.Drawing.Color.DarkGray;
            this.btnShowUserList.Location = new System.Drawing.Point(3, 554);
            this.btnShowUserList.Name = "btnShowUserList";
            this.btnShowUserList.Size = new System.Drawing.Size(152, 31);
            this.btnShowUserList.TabIndex = 18;
            this.btnShowUserList.Text = "Show User List";
            this.btnShowUserList.UseVisualStyleBackColor = false;
            this.btnShowUserList.Visible = false;
            this.btnShowUserList.Click += new System.EventHandler(this.btnShowUserList_Click);
            // 
            // btnAddNewUser
            // 
            this.btnAddNewUser.BackColor = System.Drawing.Color.DarkGray;
            this.btnAddNewUser.Location = new System.Drawing.Point(3, 591);
            this.btnAddNewUser.Name = "btnAddNewUser";
            this.btnAddNewUser.Size = new System.Drawing.Size(152, 31);
            this.btnAddNewUser.TabIndex = 19;
            this.btnAddNewUser.Text = "Add New User";
            this.btnAddNewUser.UseVisualStyleBackColor = false;
            this.btnAddNewUser.Visible = false;
            this.btnAddNewUser.Click += new System.EventHandler(this.btnAddNewUser_Click);
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.BackColor = System.Drawing.Color.DarkGray;
            this.btnDeleteUser.Location = new System.Drawing.Point(3, 628);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(152, 31);
            this.btnDeleteUser.TabIndex = 20;
            this.btnDeleteUser.Text = "Delete User";
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            this.btnDeleteUser.Visible = false;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // btnUpdateUser
            // 
            this.btnUpdateUser.BackColor = System.Drawing.Color.DarkGray;
            this.btnUpdateUser.Location = new System.Drawing.Point(3, 665);
            this.btnUpdateUser.Name = "btnUpdateUser";
            this.btnUpdateUser.Size = new System.Drawing.Size(152, 31);
            this.btnUpdateUser.TabIndex = 21;
            this.btnUpdateUser.Text = "Update User";
            this.btnUpdateUser.UseVisualStyleBackColor = false;
            this.btnUpdateUser.Visible = false;
            this.btnUpdateUser.Click += new System.EventHandler(this.btnUpdateUser_Click);
            // 
            // btnFindUser
            // 
            this.btnFindUser.BackColor = System.Drawing.Color.DarkGray;
            this.btnFindUser.Location = new System.Drawing.Point(3, 702);
            this.btnFindUser.Name = "btnFindUser";
            this.btnFindUser.Size = new System.Drawing.Size(152, 31);
            this.btnFindUser.TabIndex = 22;
            this.btnFindUser.Text = "Find User";
            this.btnFindUser.UseVisualStyleBackColor = false;
            this.btnFindUser.Visible = false;
            this.btnFindUser.Click += new System.EventHandler(this.btnFindUser_Click);
            // 
            // btnoginRegister
            // 
            this.btnoginRegister.Location = new System.Drawing.Point(3, 739);
            this.btnoginRegister.Name = "btnoginRegister";
            this.btnoginRegister.Size = new System.Drawing.Size(152, 31);
            this.btnoginRegister.TabIndex = 23;
            this.btnoginRegister.Text = "Login Register";
            this.btnoginRegister.UseVisualStyleBackColor = true;
            this.btnoginRegister.Click += new System.EventHandler(this.btnoginRegister_Click);
            // 
            // btnCurrencyExchange
            // 
            this.btnCurrencyExchange.Location = new System.Drawing.Point(3, 776);
            this.btnCurrencyExchange.Name = "btnCurrencyExchange";
            this.btnCurrencyExchange.Size = new System.Drawing.Size(152, 31);
            this.btnCurrencyExchange.TabIndex = 27;
            this.btnCurrencyExchange.Text = "Currency Exchange";
            this.btnCurrencyExchange.UseVisualStyleBackColor = true;
            this.btnCurrencyExchange.Click += new System.EventHandler(this.btnCurrencyExchange_Click);
            // 
            // button1
            // 
            this.button1.Image = global::Bank.Properties.Resources.external_close_button_it_and_computer_inkubators_basic_outline_inkubators;
            this.button1.Location = new System.Drawing.Point(1051, 453);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(88, 77);
            this.button1.TabIndex = 27;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.ClientSize = new System.Drawing.Size(1151, 577);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnShowClientList;
        private System.Windows.Forms.Button btnAddNewClient;
        private System.Windows.Forms.Button btnDeleteClient;
        private System.Windows.Forms.Button btnUpdateClient;
        private System.Windows.Forms.Button btnFindClient;
        private System.Windows.Forms.Button btnTransaction;
        private System.Windows.Forms.Button btnDeposit;
        private System.Windows.Forms.Button btnWithdraw;
        private System.Windows.Forms.Button btnTotalBalancies;
        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnShowUserList;
        private System.Windows.Forms.Button btnAddNewUser;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Button btnUpdateUser;
        private System.Windows.Forms.Button btnFindUser;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.Button btnTransferLogList;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnoginRegister;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnCurrencyExchange;
    }
}

