namespace Bank.Transaction
{
    partial class frmTotalBalancies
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
            this.dgvClientTotalBalancies = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalBalancies = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientTotalBalancies)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvClientTotalBalancies
            // 
            this.dgvClientTotalBalancies.AllowUserToAddRows = false;
            this.dgvClientTotalBalancies.AllowUserToDeleteRows = false;
            this.dgvClientTotalBalancies.AllowUserToOrderColumns = true;
            this.dgvClientTotalBalancies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClientTotalBalancies.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvClientTotalBalancies.Location = new System.Drawing.Point(0, 0);
            this.dgvClientTotalBalancies.Name = "dgvClientTotalBalancies";
            this.dgvClientTotalBalancies.ReadOnly = true;
            this.dgvClientTotalBalancies.Size = new System.Drawing.Size(800, 241);
            this.dgvClientTotalBalancies.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(488, 347);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Total Balancies";
            // 
            // lblTotalBalancies
            // 
            this.lblTotalBalancies.AutoSize = true;
            this.lblTotalBalancies.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBalancies.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblTotalBalancies.Location = new System.Drawing.Point(701, 347);
            this.lblTotalBalancies.Name = "lblTotalBalancies";
            this.lblTotalBalancies.Size = new System.Drawing.Size(68, 25);
            this.lblTotalBalancies.TabIndex = 2;
            this.lblTotalBalancies.Text = "[$$$$]";
            // 
            // frmTotalBalancies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTotalBalancies);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvClientTotalBalancies);
            this.Name = "frmTotalBalancies";
            this.Text = "frmTotalBalancies";
            this.Load += new System.EventHandler(this.frmTotalBalancies_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientTotalBalancies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvClientTotalBalancies;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalBalancies;
    }
}