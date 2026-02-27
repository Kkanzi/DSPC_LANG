namespace Customer.SPC.Setting
{
    partial class SPC002060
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
            this.gridProcess = new DevExpress.XtraGrid.GridControl();
            this.viewProcess = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblInform = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridProcess)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewProcess)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.gridProcess, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(751, 475);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // gridProcess
            // 
            this.gridProcess.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridProcess.Location = new System.Drawing.Point(3, 53);
            this.gridProcess.MainView = this.viewProcess;
            this.gridProcess.Name = "gridProcess";
            this.gridProcess.Size = new System.Drawing.Size(745, 419);
            this.gridProcess.TabIndex = 3;
            this.gridProcess.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewProcess});
            // 
            // viewProcess
            // 
            this.viewProcess.GridControl = this.gridProcess;
            this.viewProcess.Name = "viewProcess";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblInform);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(745, 44);
            this.panel1.TabIndex = 10;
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
            // SPC002060
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(751, 481);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "SPC002060";
            this.Text = "SPC002060";
            this.Load += new System.EventHandler(this.SPC002060_Load);
            this.Controls.SetChildIndex(this.tableLayoutPanel1, 0);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridProcess)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewProcess)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private DevExpress.XtraGrid.GridControl gridProcess;
        private DevExpress.XtraGrid.Views.Grid.GridView viewProcess;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblInform;
    }
}