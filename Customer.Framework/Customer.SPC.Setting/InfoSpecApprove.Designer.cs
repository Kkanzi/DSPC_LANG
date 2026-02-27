namespace Customer.SPC.Setting
{
    partial class InfoSpecApprove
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
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblProcessTitle = new System.Windows.Forms.Label();
            this.ucProcessTree1 = new Customer.Framework.Data.ucProcessTree();
            this.gridGodsInsp = new DevExpress.XtraGrid.GridControl();
            this.viewGodsInsp = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridGodsInsp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewGodsInsp)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Controls.Add(this.lblProcessTitle);
            this.pnlLeft.Controls.Add(this.ucProcessTree1);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 3);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(208, 547);
            this.pnlLeft.TabIndex = 2;
            this.pnlLeft.Visible = false;
            // 
            // lblProcessTitle
            // 
            this.lblProcessTitle.AutoSize = true;
            this.lblProcessTitle.Location = new System.Drawing.Point(12, 18);
            this.lblProcessTitle.Name = "lblProcessTitle";
            this.lblProcessTitle.Size = new System.Drawing.Size(57, 12);
            this.lblProcessTitle.TabIndex = 10;
            this.lblProcessTitle.Text = "공정 구성";
            // 
            // ucProcessTree1
            // 
            this.ucProcessTree1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.ucProcessTree1.DbHelper = null;
            this.ucProcessTree1.DtProcessPath = null;
            this.ucProcessTree1.Location = new System.Drawing.Point(12, 36);
            this.ucProcessTree1.Name = "ucProcessTree1";
            this.ucProcessTree1.ProdGroupID = "";
            this.ucProcessTree1.Size = new System.Drawing.Size(183, 493);
            this.ucProcessTree1.TabIndex = 3;
            this.ucProcessTree1.AfterSelect += new Customer.Framework.Data.ProcessTreeNodeClickEventHandler(this.ucProcessTree1_AfterSelect);
            // 
            // gridGodsInsp
            // 
            this.gridGodsInsp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridGodsInsp.Location = new System.Drawing.Point(208, 3);
            this.gridGodsInsp.MainView = this.viewGodsInsp;
            this.gridGodsInsp.Name = "gridGodsInsp";
            this.gridGodsInsp.Size = new System.Drawing.Size(737, 547);
            this.gridGodsInsp.TabIndex = 3;
            this.gridGodsInsp.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewGodsInsp});
            // 
            // viewGodsInsp
            // 
            this.viewGodsInsp.GridControl = this.gridGodsInsp;
            this.viewGodsInsp.Name = "viewGodsInsp";
            // 
            // SPC002100
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 553);
            this.Controls.Add(this.gridGodsInsp);
            this.Controls.Add(this.pnlLeft);
            this.Name = "SPC002100";
            this.Text = "SPC002100";
            this.Load += new System.EventHandler(this.SPC002100_Load);
            this.Controls.SetChildIndex(this.pnlLeft, 0);
            this.Controls.SetChildIndex(this.gridGodsInsp, 0);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridGodsInsp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewGodsInsp)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private DevExpress.XtraGrid.GridControl gridGodsInsp;
        private DevExpress.XtraGrid.Views.Grid.GridView viewGodsInsp;
        private System.Windows.Forms.Label lblProcessTitle;
        private Framework.Data.ucProcessTree ucProcessTree1;
    }
}