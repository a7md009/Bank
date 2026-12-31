namespace Bank.Login_LoginRegister
{
    partial class frmLoginRegisterList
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
            this.dgvLoginRegisterList = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoginRegisterList)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvLoginRegisterList
            // 
            this.dgvLoginRegisterList.AllowUserToAddRows = false;
            this.dgvLoginRegisterList.AllowUserToDeleteRows = false;
            this.dgvLoginRegisterList.AllowUserToOrderColumns = true;
            this.dgvLoginRegisterList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoginRegisterList.Location = new System.Drawing.Point(1, 34);
            this.dgvLoginRegisterList.Name = "dgvLoginRegisterList";
            this.dgvLoginRegisterList.ReadOnly = true;
            this.dgvLoginRegisterList.Size = new System.Drawing.Size(839, 252);
            this.dgvLoginRegisterList.TabIndex = 0;
            // 
            // frmLoginRegisterList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(841, 450);
            this.Controls.Add(this.dgvLoginRegisterList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmLoginRegisterList";
            this.Text = "frmLoginRegisterList";
            this.Load += new System.EventHandler(this.frmLoginRegisterList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoginRegisterList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLoginRegisterList;
    }
}