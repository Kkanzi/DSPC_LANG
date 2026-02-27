namespace Customer.SPC.Setting
{
    partial class RegisterDrawing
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
            this.gridGodsInsp = new DevExpress.XtraGrid.GridControl();
            this.viewGodsInsp = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridGodsInsp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewGodsInsp)).BeginInit();
            this.SuspendLayout();
            // 
            // gridGodsInsp
            // 
            this.gridGodsInsp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridGodsInsp.Location = new System.Drawing.Point(0, 3);
            this.gridGodsInsp.MainView = this.viewGodsInsp;
            this.gridGodsInsp.Name = "gridGodsInsp";
            this.gridGodsInsp.Size = new System.Drawing.Size(945, 547);
            this.gridGodsInsp.TabIndex = 4;
            this.gridGodsInsp.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewGodsInsp});
            // 
            // viewGodsInsp
            // 
            this.viewGodsInsp.GridControl = this.gridGodsInsp;
            this.viewGodsInsp.Name = "viewGodsInsp";
            // 
            // RegisterDrawing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 553);
            this.Controls.Add(this.gridGodsInsp);
            this.Name = "RegisterDrawing";
            this.Text = "SPC002100";
            this.Load += new System.EventHandler(this.SPC002100_Load);
            this.Controls.SetChildIndex(this.gridGodsInsp, 0);
            ((System.ComponentModel.ISupportInitialize)(this.gridGodsInsp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewGodsInsp)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridGodsInsp;
        private DevExpress.XtraGrid.Views.Grid.GridView viewGodsInsp;
    }
}