namespace Customer.SPC.Setting
{
    partial class SPC002010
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.gridFactory = new DevExpress.XtraGrid.GridControl();
            this.viewFactory = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblInform = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFactory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewFactory)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.gridFactory, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(751, 475);
            this.tableLayoutPanel1.TabIndex = 9;
            // 
            // gridFactory
            // 
            this.gridFactory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridFactory.Location = new System.Drawing.Point(3, 53);
            this.gridFactory.MainView = this.viewFactory;
            this.gridFactory.Name = "gridFactory";
            this.gridFactory.Size = new System.Drawing.Size(745, 419);
            this.gridFactory.TabIndex = 10;
            this.gridFactory.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewFactory});
            // 
            // viewFactory
            // 
            this.viewFactory.GridControl = this.gridFactory;
            this.viewFactory.Name = "viewFactory";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblInform);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(745, 44);
            this.panel1.TabIndex = 9;
            // 
            // lblInform
            // 
            this.lblInform.AutoSize = true;
            this.lblInform.BackColor = System.Drawing.Color.Transparent;
            this.lblInform.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblInform.ForeColor = System.Drawing.Color.Blue;
            this.lblInform.Location = new System.Drawing.Point(6, 13);
            this.lblInform.Name = "lblInform";
            this.lblInform.Size = new System.Drawing.Size(360, 17);
            this.lblInform.TabIndex = 2;
            this.lblInform.Text = "※표의 첫 줄(파란색)은 검색어 필터링이 가능한 부분입니다.";
            // 
            // SPC002010
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(751, 481);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "SPC002010";
            this.Text = "SPC002010";
            this.Load += new System.EventHandler(this.SPC002010_Load);
            this.Controls.SetChildIndex(this.tableLayoutPanel1, 0);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridFactory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewFactory)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private DevExpress.XtraGrid.GridControl gridFactory;
        private DevExpress.XtraGrid.Views.Grid.GridView viewFactory;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblInform;
    }
}