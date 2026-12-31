namespace Bank.Transaction
{
    partial class frmTransfer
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
            this.btnFindfromAccount = new System.Windows.Forms.Button();
            this.txtFromAccount = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnFindToAccount = new System.Windows.Forms.Button();
            this.txtToClient = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblTransferStatus = new System.Windows.Forms.Label();
            this.ctrlClientInfo2 = new Bank.Client.ctrlClientInfo();
            this.ctrlClientInfo1 = new Bank.Client.ctrlClientInfo();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnFindfromAccount
            // 
            this.btnFindfromAccount.Location = new System.Drawing.Point(324, 10);
            this.btnFindfromAccount.Name = "btnFindfromAccount";
            this.btnFindfromAccount.Size = new System.Drawing.Size(75, 23);
            this.btnFindfromAccount.TabIndex = 48;
            this.btnFindfromAccount.Text = "Find";
            this.btnFindfromAccount.UseVisualStyleBackColor = true;
            this.btnFindfromAccount.Click += new System.EventHandler(this.btnFindfromAccount_Click);
            // 
            // txtFromAccount
            // 
            this.txtFromAccount.Location = new System.Drawing.Point(203, 12);
            this.txtFromAccount.Name = "txtFromAccount";
            this.txtFromAccount.Size = new System.Drawing.Size(115, 20);
            this.txtFromAccount.TabIndex = 47;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 21);
            this.label1.TabIndex = 46;
            this.label1.Text = "transfer From ClientID";
            // 
            // btnFindToAccount
            // 
            this.btnFindToAccount.Location = new System.Drawing.Point(762, 16);
            this.btnFindToAccount.Name = "btnFindToAccount";
            this.btnFindToAccount.Size = new System.Drawing.Size(75, 23);
            this.btnFindToAccount.TabIndex = 51;
            this.btnFindToAccount.Text = "Find";
            this.btnFindToAccount.UseVisualStyleBackColor = true;
            this.btnFindToAccount.Click += new System.EventHandler(this.btnFindToAccount_Click);
            // 
            // txtToClient
            // 
            this.txtToClient.Location = new System.Drawing.Point(615, 16);
            this.txtToClient.Name = "txtToClient";
            this.txtToClient.Size = new System.Drawing.Size(115, 20);
            this.txtToClient.TabIndex = 50;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(433, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(159, 21);
            this.label2.TabIndex = 49;
            this.label2.Text = "transfer To ClientID";
            // 
            // btnTransfer
            // 
            this.btnTransfer.Location = new System.Drawing.Point(304, 500);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(107, 53);
            this.btnTransfer.TabIndex = 54;
            this.btnTransfer.Text = "Transfer";
            this.btnTransfer.UseVisualStyleBackColor = true;
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(120, 517);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(107, 20);
            this.txtAmount.TabIndex = 55;
            // 
            // lblTransferStatus
            // 
            this.lblTransferStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTransferStatus.Location = new System.Drawing.Point(476, 512);
            this.lblTransferStatus.Name = "lblTransferStatus";
            this.lblTransferStatus.Size = new System.Drawing.Size(154, 42);
            this.lblTransferStatus.TabIndex = 56;
            this.lblTransferStatus.Text = "Status";
            // 
            // ctrlClientInfo2
            // 
            this.ctrlClientInfo2.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ctrlClientInfo2.Location = new System.Drawing.Point(437, 52);
            this.ctrlClientInfo2.Name = "ctrlClientInfo2";
            this.ctrlClientInfo2.Size = new System.Drawing.Size(383, 430);
            this.ctrlClientInfo2.TabIndex = 53;
            // 
            // ctrlClientInfo1
            // 
            this.ctrlClientInfo1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ctrlClientInfo1.Location = new System.Drawing.Point(16, 52);
            this.ctrlClientInfo1.Name = "ctrlClientInfo1";
            this.ctrlClientInfo1.Size = new System.Drawing.Size(383, 430);
            this.ctrlClientInfo1.TabIndex = 52;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 514);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 21);
            this.label3.TabIndex = 57;
            this.label3.Text = "Amount";
            // 
            // frmTransfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(866, 571);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblTransferStatus);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnTransfer);
            this.Controls.Add(this.ctrlClientInfo2);
            this.Controls.Add(this.ctrlClientInfo1);
            this.Controls.Add(this.btnFindToAccount);
            this.Controls.Add(this.txtToClient);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnFindfromAccount);
            this.Controls.Add(this.txtFromAccount);
            this.Controls.Add(this.label1);
            this.Name = "frmTransfer";
            this.Text = "frmTransfer";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnFindfromAccount;
        private System.Windows.Forms.TextBox txtFromAccount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFindToAccount;
        private System.Windows.Forms.TextBox txtToClient;
        private System.Windows.Forms.Label label2;
        private Client.ctrlClientInfo ctrlClientInfo1;
        private Client.ctrlClientInfo ctrlClientInfo2;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblTransferStatus;
        private System.Windows.Forms.Label label3;
    }
}