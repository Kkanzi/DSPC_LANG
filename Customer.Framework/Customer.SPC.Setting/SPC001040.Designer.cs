namespace Customer.SPC.Setting
{
    partial class SPC001040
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
            this.gridMember = new DevExpress.XtraGrid.GridControl();
            this.viewMember = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridMember)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewMember)).BeginInit();
            this.SuspendLayout();
            // 
            // gridMember
            // 
            this.gridMember.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMember.Location = new System.Drawing.Point(0, 3);
            this.gridMember.MainView = this.viewMember;
            this.gridMember.Name = "gridMember";
            this.gridMember.Size = new System.Drawing.Size(751, 475);
            this.gridMember.TabIndex = 6;
            this.gridMember.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewMember});
            // 
            // viewMember
            // 
            this.viewMember.GridControl = this.gridMember;
            this.viewMember.Name = "viewMember";
            // 
            // SPC001040
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(751, 481);
            this.Controls.Add(this.gridMember);
            this.Name = "SPC001040";
            this.Text = "SPC001040";
            this.Load += new System.EventHandler(this.SPC001040_Load);
            this.Controls.SetChildIndex(this.gridMember, 0);
            ((System.ComponentModel.ISupportInitialize)(this.gridMember)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewMember)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridMember;
        private DevExpress.XtraGrid.Views.Grid.GridView viewMember;

    }
}