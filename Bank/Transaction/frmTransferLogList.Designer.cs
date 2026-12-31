namespace Bank.Transaction
{
    partial class frmTransferLogList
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
            this.dgvTransferLogList = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransferLogList)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTransferLogList
            // 
            this.dgvTransferLogList.AllowUserToAddRows = false;
            this.dgvTransferLogList.AllowUserToDeleteRows = false;
            this.dgvTransferLogList.AllowUserToOrderColumns = true;
            this.dgvTransferLogList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransferLogList.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvTransferLogList.Location = new System.Drawing.Point(0, 0);
            this.dgvTransferLogList.Name = "dgvTransferLogList";
            this.dgvTransferLogList.ReadOnly = true;
            this.dgvTransferLogList.Size = new System.Drawing.Size(800, 234);
            this.dgvTransferLogList.TabIndex = 0;
            // 
            // frmTransferLogList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvTransferLogList);
            this.Name = "frmTransferLogList";
            this.Text = "frmTransferLogList";
            this.Load += new System.EventHandler(this.frmTransferLogList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransferLogList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTransferLogList;
    }
}