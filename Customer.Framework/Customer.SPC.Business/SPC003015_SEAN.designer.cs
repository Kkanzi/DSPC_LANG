namespace Customer.SPC.Business
{
    partial class SPC003015_SEAN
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
            this.pnlHead = new System.Windows.Forms.Panel();
            this.cboHQUNIT = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboHQ = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboQuaType = new System.Windows.Forms.ComboBox();
            this.lblQua = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboDate = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboInspect = new System.Windows.Forms.ComboBox();
            this.cboGodsId = new System.Windows.Forms.ComboBox();
            this.cboLineId = new System.Windows.Forms.ComboBox();
            this.cboProcId = new System.Windows.Forms.ComboBox();
            this.cboFactory = new System.Windows.Forms.ComboBox();
            this.lblGodsName = new System.Windows.Forms.Label();
            this.lblGodsId = new System.Windows.Forms.Label();
            this.lblLine = new System.Windows.Forms.Label();
            this.lblProc = new System.Windows.Forms.Label();
            this.lblFact = new System.Windows.Forms.Label();
            this.gridData = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.dtpFrom = new DevExpress.XtraEditors.DateEdit();
            this.dtpTo = new DevExpress.XtraEditors.DateEdit();
            this.pnlHead.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFrom.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFrom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTo.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTo.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHead
            // 
            this.pnlHead.BackColor = System.Drawing.SystemColors.Control;
            this.pnlHead.Controls.Add(this.dtpTo);
            this.pnlHead.Controls.Add(this.dtpFrom);
            this.pnlHead.Controls.Add(this.cboHQUNIT);
            this.pnlHead.Controls.Add(this.label4);
            this.pnlHead.Controls.Add(this.cboHQ);
            this.pnlHead.Controls.Add(this.label3);
            this.pnlHead.Controls.Add(this.cboQuaType);
            this.pnlHead.Controls.Add(this.lblQua);
            this.pnlHead.Controls.Add(this.label2);
            this.pnlHead.Controls.Add(this.cboDate);
            this.pnlHead.Controls.Add(this.label1);
            this.pnlHead.Controls.Add(this.cboInspect);
            this.pnlHead.Controls.Add(this.cboGodsId);
            this.pnlHead.Controls.Add(this.cboLineId);
            this.pnlHead.Controls.Add(this.cboProcId);
            this.pnlHead.Controls.Add(this.cboFactory);
            this.pnlHead.Controls.Add(this.lblGodsName);
            this.pnlHead.Controls.Add(this.lblGodsId);
            this.pnlHead.Controls.Add(this.lblLine);
            this.pnlHead.Controls.Add(this.lblProc);
            this.pnlHead.Controls.Add(this.lblFact);
            this.pnlHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHead.Location = new System.Drawing.Point(0, 3);
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Size = new System.Drawing.Size(1144, 74);
            this.pnlHead.TabIndex = 2;
            // 
            // cboHQUNIT
            // 
            this.cboHQUNIT.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboHQUNIT.FormattingEnabled = true;
            this.cboHQUNIT.Location = new System.Drawing.Point(296, 9);
            this.cboHQUNIT.Name = "cboHQUNIT";
            this.cboHQUNIT.Size = new System.Drawing.Size(177, 20);
            this.cboHQUNIT.TabIndex = 40;
            this.cboHQUNIT.SelectedIndexChanged += new System.EventHandler(this.cboHQUNIT_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(261, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 12);
            this.label4.TabIndex = 39;
            this.label4.Text = "본부";
            // 
            // cboHQ
            // 
            this.cboHQ.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboHQ.FormattingEnabled = true;
            this.cboHQ.Location = new System.Drawing.Point(52, 10);
            this.cboHQ.Name = "cboHQ";
            this.cboHQ.Size = new System.Drawing.Size(177, 20);
            this.cboHQ.TabIndex = 38;
            this.cboHQ.SelectedIndexChanged += new System.EventHandler(this.cboHQ_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 37;
            this.label3.Text = "회사";
            // 
            // cboQuaType
            // 
            this.cboQuaType.FormattingEnabled = true;
            this.cboQuaType.Location = new System.Drawing.Point(937, 41);
            this.cboQuaType.Name = "cboQuaType";
            this.cboQuaType.Size = new System.Drawing.Size(177, 20);
            this.cboQuaType.TabIndex = 36;
            // 
            // lblQua
            // 
            this.lblQua.AutoSize = true;
            this.lblQua.Location = new System.Drawing.Point(871, 45);
            this.lblQua.Name = "lblQua";
            this.lblQua.Size = new System.Drawing.Size(59, 12);
            this.lblQua.TabIndex = 35;
            this.lblQua.Text = "정량/정성";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(994, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 12);
            this.label2.TabIndex = 34;
            this.label2.Text = "~";
            // 
            // cboDate
            // 
            this.cboDate.FormattingEnabled = true;
            this.cboDate.Location = new System.Drawing.Point(820, 7);
            this.cboDate.Name = "cboDate";
            this.cboDate.Size = new System.Drawing.Size(62, 20);
            this.cboDate.TabIndex = 31;
            this.cboDate.SelectedIndexChanged += new System.EventHandler(this.cboDate_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(782, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 30;
            this.label1.Text = "일자";
            // 
            // cboInspect
            // 
            this.cboInspect.FormattingEnabled = true;
            this.cboInspect.Location = new System.Drawing.Point(688, 41);
            this.cboInspect.Name = "cboInspect";
            this.cboInspect.Size = new System.Drawing.Size(166, 20);
            this.cboInspect.TabIndex = 29;
            // 
            // cboGodsId
            // 
            this.cboGodsId.FormattingEnabled = true;
            this.cboGodsId.Location = new System.Drawing.Point(478, 41);
            this.cboGodsId.Name = "cboGodsId";
            this.cboGodsId.Size = new System.Drawing.Size(159, 20);
            this.cboGodsId.TabIndex = 28;
            this.cboGodsId.SelectedIndexChanged += new System.EventHandler(this.cboGodsId_SelectedIndexChanged);
            // 
            // cboLineId
            // 
            this.cboLineId.FormattingEnabled = true;
            this.cboLineId.Location = new System.Drawing.Point(48, 41);
            this.cboLineId.Name = "cboLineId";
            this.cboLineId.Size = new System.Drawing.Size(163, 20);
            this.cboLineId.TabIndex = 27;
            this.cboLineId.SelectedIndexChanged += new System.EventHandler(this.cboLineId_SelectedIndexChanged);
            // 
            // cboProcId
            // 
            this.cboProcId.FormattingEnabled = true;
            this.cboProcId.Location = new System.Drawing.Point(263, 41);
            this.cboProcId.Name = "cboProcId";
            this.cboProcId.Size = new System.Drawing.Size(165, 20);
            this.cboProcId.TabIndex = 26;
            this.cboProcId.SelectedIndexChanged += new System.EventHandler(this.cboProcId_SelectedIndexChanged);
            // 
            // cboFactory
            // 
            this.cboFactory.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboFactory.FormattingEnabled = true;
            this.cboFactory.Location = new System.Drawing.Point(541, 10);
            this.cboFactory.Name = "cboFactory";
            this.cboFactory.Size = new System.Drawing.Size(177, 20);
            this.cboFactory.TabIndex = 25;
            this.cboFactory.SelectedIndexChanged += new System.EventHandler(this.cboFactory_SelectedIndexChanged);
            // 
            // lblGodsName
            // 
            this.lblGodsName.AutoSize = true;
            this.lblGodsName.Location = new System.Drawing.Point(653, 44);
            this.lblGodsName.Name = "lblGodsName";
            this.lblGodsName.Size = new System.Drawing.Size(29, 12);
            this.lblGodsName.TabIndex = 9;
            this.lblGodsName.Text = "항목";
            // 
            // lblGodsId
            // 
            this.lblGodsId.AutoSize = true;
            this.lblGodsId.Location = new System.Drawing.Point(443, 44);
            this.lblGodsId.Name = "lblGodsId";
            this.lblGodsId.Size = new System.Drawing.Size(29, 12);
            this.lblGodsId.TabIndex = 7;
            this.lblGodsId.Text = "품번";
            // 
            // lblLine
            // 
            this.lblLine.AutoSize = true;
            this.lblLine.Location = new System.Drawing.Point(17, 45);
            this.lblLine.Name = "lblLine";
            this.lblLine.Size = new System.Drawing.Size(29, 12);
            this.lblLine.TabIndex = 3;
            this.lblLine.Text = "설비";
            // 
            // lblProc
            // 
            this.lblProc.AutoSize = true;
            this.lblProc.Location = new System.Drawing.Point(228, 44);
            this.lblProc.Name = "lblProc";
            this.lblProc.Size = new System.Drawing.Size(29, 12);
            this.lblProc.TabIndex = 3;
            this.lblProc.Text = "공정";
            // 
            // lblFact
            // 
            this.lblFact.AutoSize = true;
            this.lblFact.Location = new System.Drawing.Point(506, 14);
            this.lblFact.Name = "lblFact";
            this.lblFact.Size = new System.Drawing.Size(29, 12);
            this.lblFact.TabIndex = 1;
            this.lblFact.Text = "공장";
            // 
            // gridData
            // 
            this.gridData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridData.Location = new System.Drawing.Point(0, 77);
            this.gridData.MainView = this.gridView1;
            this.gridData.Name = "gridData";
            this.gridData.Size = new System.Drawing.Size(1144, 551);
            this.gridData.TabIndex = 3;
            this.gridData.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.GridControl = this.gridData;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.RowHeight = 25;
            // 
            // dtpFrom
            // 
            this.dtpFrom.EditValue = null;
            this.dtpFrom.Location = new System.Drawing.Point(888, 7);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpFrom.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpFrom.Size = new System.Drawing.Size(100, 20);
            this.dtpFrom.TabIndex = 41;
            // 
            // dtpTo
            // 
            this.dtpTo.EditValue = null;
            this.dtpTo.Location = new System.Drawing.Point(1014, 7);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpTo.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpTo.Size = new System.Drawing.Size(100, 20);
            this.dtpTo.TabIndex = 41;
            // 
            // SPC003015_SEAN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1144, 631);
            this.Controls.Add(this.gridData);
            this.Controls.Add(this.pnlHead);
            this.Name = "SPC003015_SEAN";
            this.Text = "SPC003010";
            this.Load += new System.EventHandler(this.SPC003010_Load);
            this.Controls.SetChildIndex(this.pnlHead, 0);
            this.Controls.SetChildIndex(this.gridData, 0);
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFrom.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFrom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTo.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTo.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHead;
        private System.Windows.Forms.Label lblGodsName;
        private System.Windows.Forms.Label lblGodsId;
        private System.Windows.Forms.Label lblProc;
        private System.Windows.Forms.Label lblFact;
        private System.Windows.Forms.Label lblLine;
        private DevExpress.XtraGrid.GridControl gridData;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.ComboBox cboFactory;
        private System.Windows.Forms.ComboBox cboGodsId;
        private System.Windows.Forms.ComboBox cboLineId;
        private System.Windows.Forms.ComboBox cboProcId;
        private System.Windows.Forms.ComboBox cboInspect;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboDate;
        private System.Windows.Forms.ComboBox cboQuaType;
        private System.Windows.Forms.Label lblQua;
        private System.Windows.Forms.ComboBox cboHQUNIT;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboHQ;
        private System.Windows.Forms.Label label3;
        private DevExpress.XtraEditors.DateEdit dtpTo;
        private DevExpress.XtraEditors.DateEdit dtpFrom;
    }
}