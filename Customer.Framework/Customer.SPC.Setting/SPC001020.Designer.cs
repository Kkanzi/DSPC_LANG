namespace Customer.SPC.Setting
{
    partial class SPC001020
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
            this.gridMenu = new DevExpress.XtraGrid.GridControl();
            this.viewMenu = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // gridMenu
            // 
            this.gridMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMenu.Location = new System.Drawing.Point(0, 3);
            this.gridMenu.MainView = this.viewMenu;
            this.gridMenu.Name = "gridMenu";
            this.gridMenu.Size = new System.Drawing.Size(744, 458);
            this.gridMenu.TabIndex = 2;
            this.gridMenu.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewMenu});
            // 
            // viewMenu
            // 
            this.viewMenu.GridControl = this.gridMenu;
            this.viewMenu.Name = "viewMenu";
            // 
            // SPC001020
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(744, 464);
            this.Controls.Add(this.gridMenu);
            this.Name = "SPC001020";
            this.Text = "SPC001020";
            this.Load += new System.EventHandler(this.SPC001020_Load);
            this.Controls.SetChildIndex(this.gridMenu, 0);
            ((System.ComponentModel.ISupportInitialize)(this.gridMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewMenu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridMenu;
        private DevExpress.XtraGrid.Views.Grid.GridView viewMenu;


    }
}