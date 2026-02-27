using System;
using System.Windows.Forms;

namespace Customer.SPC.Business
{
    partial class InputMeasureData_SEAN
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
            this.components = new System.ComponentModel.Container();
            this.tlpBase = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBaseTop = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.lblBaseTopTitle = new System.Windows.Forms.Label();
            this.dtDate = new System.Windows.Forms.DateTimePicker();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tlpSubLeft = new System.Windows.Forms.TableLayoutPanel();
            this.label9 = new System.Windows.Forms.Label();
            this.cboHQUNIT = new Customer.SPC.Business.ucComboBoxGrid2();
            this.pnlSubLeftTop = new System.Windows.Forms.Panel();
            this.chkChartView = new System.Windows.Forms.CheckBox();
            this.chkIsCas = new System.Windows.Forms.CheckBox();
            this.chkCursorDirect = new System.Windows.Forms.CheckBox();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.btnClearItem = new System.Windows.Forms.Button();
            this.chkShowSpecInfo = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cboHQ = new Customer.SPC.Business.ucComboBoxGrid2();
            this.webView2 = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.tlpSubRightMain = new System.Windows.Forms.TableLayoutPanel();
            this.tblSubRightBottom = new System.Windows.Forms.TableLayoutPanel();
            this.tlpSearchItem = new System.Windows.Forms.TableLayoutPanel();
            this.cboUserId = new Customer.SPC.Business.ucComboBoxGrid2();
            this.cboLineId = new Customer.SPC.Business.ucComboBoxGrid2();
            this.cboGodsId = new Customer.SPC.Business.ucComboBoxGrid2();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.cboProcId = new Customer.SPC.Business.ucComboBoxGrid2();
            this.cboFactory = new Customer.SPC.Business.ucComboBoxGrid2();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSaveSelectState = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.txtHogi = new System.Windows.Forms.TextBox();
            this.gdInputData = new DevExpress.XtraGrid.GridControl();
            this.gvInputData = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.timerInput = new System.Windows.Forms.Timer(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timerDbRead = new System.Windows.Forms.Timer(this.components);
            this.tlpBase.SuspendLayout();
            this.pnlBaseTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tlpSubLeft.SuspendLayout();
            this.pnlSubLeftTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webView2)).BeginInit();
            this.tlpSubRightMain.SuspendLayout();
            this.tblSubRightBottom.SuspendLayout();
            this.tlpSearchItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gdInputData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvInputData)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpBase
            // 
            this.tlpBase.ColumnCount = 1;
            this.tlpBase.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBase.Controls.Add(this.pnlBaseTop, 0, 0);
            this.tlpBase.Controls.Add(this.splitContainer1, 0, 1);
            this.tlpBase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBase.Location = new System.Drawing.Point(0, 3);
            this.tlpBase.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBase.Name = "tlpBase";
            this.tlpBase.RowCount = 2;
            this.tlpBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBase.Size = new System.Drawing.Size(1264, 824);
            this.tlpBase.TabIndex = 2;
            // 
            // pnlBaseTop
            // 
            this.pnlBaseTop.BackColor = System.Drawing.Color.White;
            this.pnlBaseTop.Controls.Add(this.label7);
            this.pnlBaseTop.Controls.Add(this.lblBaseTopTitle);
            this.pnlBaseTop.Controls.Add(this.dtDate);
            this.pnlBaseTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBaseTop.Location = new System.Drawing.Point(6, 6);
            this.pnlBaseTop.Margin = new System.Windows.Forms.Padding(6);
            this.pnlBaseTop.Name = "pnlBaseTop";
            this.pnlBaseTop.Size = new System.Drawing.Size(1252, 38);
            this.pnlBaseTop.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(1035, 4);
            this.label7.Margin = new System.Windows.Forms.Padding(5);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 28);
            this.label7.TabIndex = 31;
            this.label7.Text = "등록일";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBaseTopTitle
            // 
            this.lblBaseTopTitle.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblBaseTopTitle.Location = new System.Drawing.Point(8, 8);
            this.lblBaseTopTitle.Name = "lblBaseTopTitle";
            this.lblBaseTopTitle.Size = new System.Drawing.Size(295, 23);
            this.lblBaseTopTitle.TabIndex = 0;
            this.lblBaseTopTitle.Text = "계량형 DATA 입력";
            // 
            // dtDate
            // 
            this.dtDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtDate.CustomFormat = "yyyy-MM-dd";
            this.dtDate.Enabled = false;
            this.dtDate.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtDate.Location = new System.Drawing.Point(1106, 3);
            this.dtDate.Margin = new System.Windows.Forms.Padding(5);
            this.dtDate.MinimumSize = new System.Drawing.Size(4, 30);
            this.dtDate.Name = "dtDate";
            this.dtDate.Size = new System.Drawing.Size(141, 32);
            this.dtDate.TabIndex = 30;
            this.dtDate.TabStop = false;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(6, 56);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(6);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel1.Controls.Add(this.tlpSubLeft);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tlpSubRightMain);
            this.splitContainer1.Size = new System.Drawing.Size(1252, 762);
            this.splitContainer1.SplitterDistance = 608;
            this.splitContainer1.TabIndex = 1;
            // 
            // tlpSubLeft
            // 
            this.tlpSubLeft.ColumnCount = 6;
            this.tlpSubLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tlpSubLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpSubLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpSubLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tlpSubLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpSubLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpSubLeft.Controls.Add(this.label9, 0, 0);
            this.tlpSubLeft.Controls.Add(this.cboHQUNIT, 4, 1);
            this.tlpSubLeft.Controls.Add(this.pnlSubLeftTop, 0, 2);
            this.tlpSubLeft.Controls.Add(this.label6, 0, 1);
            this.tlpSubLeft.Controls.Add(this.label8, 3, 1);
            this.tlpSubLeft.Controls.Add(this.cboHQ, 1, 1);
            this.tlpSubLeft.Controls.Add(this.webView2, 0, 3);
            this.tlpSubLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSubLeft.Location = new System.Drawing.Point(0, 0);
            this.tlpSubLeft.Name = "tlpSubLeft";
            this.tlpSubLeft.RowCount = 4;
            this.tlpSubLeft.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSubLeft.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSubLeft.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSubLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpSubLeft.Size = new System.Drawing.Size(608, 762);
            this.tlpSubLeft.TabIndex = 5;
            // 
            // label9
            // 
            this.tlpSubLeft.SetColumnSpan(this.label9, 6);
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label9.Location = new System.Drawing.Point(5, 5);
            this.label9.Margin = new System.Windows.Forms.Padding(5);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(598, 27);
            this.label9.TabIndex = 52;
            this.label9.Text = "“※ 회사 / 본부 입력 오류 시 데이터가 타사로 전송될 수 있으며, 데이터 수정은 불가합니다.”";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboHQUNIT
            // 
            this.cboHQUNIT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cboHQUNIT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboHQUNIT.DropDownFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboHQUNIT.EditValue = null;
            this.cboHQUNIT.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboHQUNIT.Location = new System.Drawing.Point(389, 42);
            this.cboHQUNIT.MainFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboHQUNIT.Margin = new System.Windows.Forms.Padding(5);
            this.cboHQUNIT.Name = "cboHQUNIT";
            this.cboHQUNIT.PopupFormMinSize = new System.Drawing.Size(400, 500);
            this.cboHQUNIT.ShowHeader = true;
            this.cboHQUNIT.Size = new System.Drawing.Size(186, 45);
            this.cboHQUNIT.TabIndex = 33;
            this.cboHQUNIT.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.cboHQUNIT.EditValueChanged += new System.EventHandler(this.cboHQUNIT_EditValueChanged);
            // 
            // pnlSubLeftTop
            // 
            this.tlpSubLeft.SetColumnSpan(this.pnlSubLeftTop, 6);
            this.pnlSubLeftTop.Controls.Add(this.chkChartView);
            this.pnlSubLeftTop.Controls.Add(this.chkIsCas);
            this.pnlSubLeftTop.Controls.Add(this.chkCursorDirect);
            this.pnlSubLeftTop.Controls.Add(this.btnClearAll);
            this.pnlSubLeftTop.Controls.Add(this.btnClearItem);
            this.pnlSubLeftTop.Controls.Add(this.chkShowSpecInfo);
            this.pnlSubLeftTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSubLeftTop.Location = new System.Drawing.Point(3, 95);
            this.pnlSubLeftTop.Name = "pnlSubLeftTop";
            this.pnlSubLeftTop.Size = new System.Drawing.Size(602, 67);
            this.pnlSubLeftTop.TabIndex = 5;
            // 
            // chkChartView
            // 
            this.chkChartView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkChartView.AutoSize = true;
            this.chkChartView.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.chkChartView.Location = new System.Drawing.Point(365, 33);
            this.chkChartView.Name = "chkChartView";
            this.chkChartView.Size = new System.Drawing.Size(118, 25);
            this.chkChartView.TabIndex = 3;
            this.chkChartView.Text = "관리도 View";
            this.chkChartView.UseVisualStyleBackColor = true;
            // 
            // chkIsCas
            // 
            this.chkIsCas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCas.AutoSize = true;
            this.chkIsCas.Checked = true;
            this.chkIsCas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsCas.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.chkIsCas.Location = new System.Drawing.Point(222, 5);
            this.chkIsCas.Name = "chkIsCas";
            this.chkIsCas.Size = new System.Drawing.Size(122, 25);
            this.chkIsCas.TabIndex = 2;
            this.chkIsCas.Text = "QC Manager";
            this.chkIsCas.UseVisualStyleBackColor = true;
            this.chkIsCas.CheckedChanged += new System.EventHandler(this.chkIsCas_CheckedChanged);
            // 
            // chkCursorDirect
            // 
            this.chkCursorDirect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkCursorDirect.AutoSize = true;
            this.chkCursorDirect.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.chkCursorDirect.Location = new System.Drawing.Point(222, 33);
            this.chkCursorDirect.Name = "chkCursorDirect";
            this.chkCursorDirect.Size = new System.Drawing.Size(137, 25);
            this.chkCursorDirect.TabIndex = 2;
            this.chkCursorDirect.Text = "커서 우측 이동";
            this.chkCursorDirect.UseVisualStyleBackColor = true;
            // 
            // btnClearAll
            // 
            this.btnClearAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearAll.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnClearAll.Location = new System.Drawing.Point(508, 33);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(90, 27);
            this.btnClearAll.TabIndex = 1;
            this.btnClearAll.Text = "전체초기화";
            this.btnClearAll.UseVisualStyleBackColor = true;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // btnClearItem
            // 
            this.btnClearItem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearItem.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnClearItem.Location = new System.Drawing.Point(508, 3);
            this.btnClearItem.Name = "btnClearItem";
            this.btnClearItem.Size = new System.Drawing.Size(90, 27);
            this.btnClearItem.TabIndex = 1;
            this.btnClearItem.Text = "한줄초기화";
            this.btnClearItem.UseVisualStyleBackColor = true;
            this.btnClearItem.Click += new System.EventHandler(this.btnClearItem_Click);
            // 
            // chkShowSpecInfo
            // 
            this.chkShowSpecInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowSpecInfo.AutoSize = true;
            this.chkShowSpecInfo.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.chkShowSpecInfo.Location = new System.Drawing.Point(365, 5);
            this.chkShowSpecInfo.Name = "chkShowSpecInfo";
            this.chkShowSpecInfo.Size = new System.Drawing.Size(137, 25);
            this.chkShowSpecInfo.TabIndex = 0;
            this.chkShowSpecInfo.Text = "규격 정보 보기";
            this.chkShowSpecInfo.UseVisualStyleBackColor = true;
            this.chkShowSpecInfo.CheckedChanged += new System.EventHandler(this.chkShowSpecInfo_CheckedChanged);
            // 
            // label6
            // 
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(5, 42);
            this.label6.Margin = new System.Windows.Forms.Padding(5);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 45);
            this.label6.TabIndex = 50;
            this.label6.Text = "회사";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.Location = new System.Drawing.Point(305, 42);
            this.label8.Margin = new System.Windows.Forms.Padding(5);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 45);
            this.label8.TabIndex = 51;
            this.label8.Text = "본부";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboHQ
            // 
            this.cboHQ.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cboHQ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboHQ.DropDownFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboHQ.EditValue = null;
            this.cboHQ.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboHQ.Location = new System.Drawing.Point(89, 42);
            this.cboHQ.MainFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboHQ.Margin = new System.Windows.Forms.Padding(5);
            this.cboHQ.Name = "cboHQ";
            this.cboHQ.PopupFormMinSize = new System.Drawing.Size(400, 500);
            this.cboHQ.ShowHeader = true;
            this.cboHQ.Size = new System.Drawing.Size(186, 45);
            this.cboHQ.TabIndex = 32;
            this.cboHQ.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.cboHQ.EditValueChanged += new System.EventHandler(this.cboHQ_EditValueChanged);
            // 
            // webView2
            // 
            this.webView2.AllowExternalDrop = true;
            this.tlpSubLeft.SetColumnSpan(this.webView2, 6);
            this.webView2.CreationProperties = null;
            this.webView2.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webView2.Location = new System.Drawing.Point(3, 168);
            this.webView2.Name = "webView2";
            this.webView2.Size = new System.Drawing.Size(602, 591);
            this.webView2.TabIndex = 53;
            this.webView2.ZoomFactor = 1D;
            // 
            // tlpSubRightMain
            // 
            this.tlpSubRightMain.ColumnCount = 1;
            this.tlpSubRightMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubRightMain.Controls.Add(this.tblSubRightBottom, 0, 1);
            this.tlpSubRightMain.Controls.Add(this.btnSave, 0, 0);
            this.tlpSubRightMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSubRightMain.Location = new System.Drawing.Point(0, 0);
            this.tlpSubRightMain.Name = "tlpSubRightMain";
            this.tlpSubRightMain.RowCount = 2;
            this.tlpSubRightMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpSubRightMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubRightMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpSubRightMain.Size = new System.Drawing.Size(640, 762);
            this.tlpSubRightMain.TabIndex = 1;
            // 
            // tblSubRightBottom
            // 
            this.tblSubRightBottom.BackColor = System.Drawing.Color.White;
            this.tblSubRightBottom.ColumnCount = 1;
            this.tblSubRightBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSubRightBottom.Controls.Add(this.tlpSearchItem, 0, 0);
            this.tblSubRightBottom.Controls.Add(this.gdInputData, 0, 1);
            this.tblSubRightBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSubRightBottom.Location = new System.Drawing.Point(6, 106);
            this.tblSubRightBottom.Margin = new System.Windows.Forms.Padding(6);
            this.tblSubRightBottom.Name = "tblSubRightBottom";
            this.tblSubRightBottom.RowCount = 2;
            this.tblSubRightBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.84615F));
            this.tblSubRightBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 74.15385F));
            this.tblSubRightBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblSubRightBottom.Size = new System.Drawing.Size(628, 650);
            this.tblSubRightBottom.TabIndex = 2;
            // 
            // tlpSearchItem
            // 
            this.tlpSearchItem.ColumnCount = 9;
            this.tlpSearchItem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpSearchItem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpSearchItem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tlpSearchItem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tlpSearchItem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tlpSearchItem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpSearchItem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpSearchItem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpSearchItem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSearchItem.Controls.Add(this.cboUserId, 1, 2);
            this.tlpSearchItem.Controls.Add(this.cboLineId, 1, 1);
            this.tlpSearchItem.Controls.Add(this.cboGodsId, 7, 1);
            this.tlpSearchItem.Controls.Add(this.label5, 0, 2);
            this.tlpSearchItem.Controls.Add(this.label4, 0, 1);
            this.tlpSearchItem.Controls.Add(this.label3, 6, 1);
            this.tlpSearchItem.Controls.Add(this.label1, 0, 0);
            this.tlpSearchItem.Controls.Add(this.lblUserName, 3, 2);
            this.tlpSearchItem.Controls.Add(this.cboProcId, 7, 0);
            this.tlpSearchItem.Controls.Add(this.cboFactory, 1, 0);
            this.tlpSearchItem.Controls.Add(this.label2, 6, 0);
            this.tlpSearchItem.Controls.Add(this.btnSaveSelectState, 6, 3);
            this.tlpSearchItem.Controls.Add(this.label10, 6, 2);
            this.tlpSearchItem.Controls.Add(this.txtHogi, 7, 2);
            this.tlpSearchItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSearchItem.Location = new System.Drawing.Point(3, 3);
            this.tlpSearchItem.Name = "tlpSearchItem";
            this.tlpSearchItem.RowCount = 4;
            this.tlpSearchItem.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSearchItem.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSearchItem.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSearchItem.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSearchItem.Size = new System.Drawing.Size(622, 161);
            this.tlpSearchItem.TabIndex = 7;
            // 
            // cboUserId
            // 
            this.cboUserId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpSearchItem.SetColumnSpan(this.cboUserId, 2);
            this.cboUserId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboUserId.DropDownFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold);
            this.cboUserId.EditValue = null;
            this.cboUserId.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold);
            this.cboUserId.Location = new System.Drawing.Point(80, 85);
            this.cboUserId.MainFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold);
            this.cboUserId.Margin = new System.Windows.Forms.Padding(5);
            this.cboUserId.Name = "cboUserId";
            this.cboUserId.PopupFormMinSize = new System.Drawing.Size(400, 500);
            this.cboUserId.ShowHeader = true;
            this.cboUserId.Size = new System.Drawing.Size(95, 30);
            this.cboUserId.TabIndex = 10;
            this.cboUserId.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.cboUserId.EditValueChanged += new System.EventHandler(this.cboUserId_EditValueChanged);
            this.cboUserId.ucKeyDown += new System.Windows.Forms.KeyEventHandler(this.cboUserId_ucKeyDown);
            // 
            // cboLineId
            // 
            this.cboLineId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpSearchItem.SetColumnSpan(this.cboLineId, 4);
            this.cboLineId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboLineId.DropDownFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboLineId.EditValue = null;
            this.cboLineId.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboLineId.Location = new System.Drawing.Point(80, 45);
            this.cboLineId.MainFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboLineId.Margin = new System.Windows.Forms.Padding(5);
            this.cboLineId.Name = "cboLineId";
            this.cboLineId.PopupFormMinSize = new System.Drawing.Size(400, 500);
            this.cboLineId.ShowHeader = true;
            this.cboLineId.Size = new System.Drawing.Size(215, 30);
            this.cboLineId.TabIndex = 7;
            this.cboLineId.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.cboLineId.EditValueChanged += new System.EventHandler(this.cboLineId_EditValueChanged);
            // 
            // cboGodsId
            // 
            this.cboGodsId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpSearchItem.SetColumnSpan(this.cboGodsId, 2);
            this.cboGodsId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboGodsId.DropDownFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboGodsId.EditValue = null;
            this.cboGodsId.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboGodsId.Location = new System.Drawing.Point(400, 45);
            this.cboGodsId.MainFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboGodsId.Margin = new System.Windows.Forms.Padding(5);
            this.cboGodsId.Name = "cboGodsId";
            this.cboGodsId.PopupFormMinSize = new System.Drawing.Size(400, 500);
            this.cboGodsId.ShowHeader = true;
            this.cboGodsId.Size = new System.Drawing.Size(217, 30);
            this.cboGodsId.TabIndex = 8;
            this.cboGodsId.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.cboGodsId.EditValueChanged += new System.EventHandler(this.cboGodsId_EditValueChanged);
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(5, 85);
            this.label5.Margin = new System.Windows.Forms.Padding(5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 30);
            this.label5.TabIndex = 5;
            this.label5.Text = "검사자";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(5, 45);
            this.label4.Margin = new System.Windows.Forms.Padding(5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 30);
            this.label4.TabIndex = 4;
            this.label4.Text = "설비";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(325, 45);
            this.label3.Margin = new System.Windows.Forms.Padding(5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 30);
            this.label3.TabIndex = 3;
            this.label3.Text = "품번";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(5, 5);
            this.label1.Margin = new System.Windows.Forms.Padding(5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "공장";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUserName
            // 
            this.lblUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpSearchItem.SetColumnSpan(this.lblUserName, 2);
            this.lblUserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUserName.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblUserName.Location = new System.Drawing.Point(185, 85);
            this.lblUserName.Margin = new System.Windows.Forms.Padding(5);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(110, 30);
            this.lblUserName.TabIndex = 49;
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboProcId
            // 
            this.cboProcId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpSearchItem.SetColumnSpan(this.cboProcId, 2);
            this.cboProcId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboProcId.DropDownFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboProcId.EditValue = null;
            this.cboProcId.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboProcId.Location = new System.Drawing.Point(400, 5);
            this.cboProcId.MainFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboProcId.Margin = new System.Windows.Forms.Padding(5);
            this.cboProcId.Name = "cboProcId";
            this.cboProcId.PopupFormMinSize = new System.Drawing.Size(400, 500);
            this.cboProcId.ShowHeader = true;
            this.cboProcId.Size = new System.Drawing.Size(217, 30);
            this.cboProcId.TabIndex = 6;
            this.cboProcId.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.cboProcId.EditValueChanged += new System.EventHandler(this.cboProcId_EditValueChanged);
            // 
            // cboFactory
            // 
            this.cboFactory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpSearchItem.SetColumnSpan(this.cboFactory, 4);
            this.cboFactory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboFactory.DropDownFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboFactory.EditValue = null;
            this.cboFactory.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboFactory.Location = new System.Drawing.Point(80, 5);
            this.cboFactory.MainFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboFactory.Margin = new System.Windows.Forms.Padding(5);
            this.cboFactory.Name = "cboFactory";
            this.cboFactory.PopupFormMinSize = new System.Drawing.Size(400, 500);
            this.cboFactory.ShowHeader = true;
            this.cboFactory.Size = new System.Drawing.Size(215, 30);
            this.cboFactory.TabIndex = 1;
            this.cboFactory.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.cboFactory.EditValueChanged += new System.EventHandler(this.cboFactory_EditValueChanged);
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(325, 5);
            this.label2.Margin = new System.Windows.Forms.Padding(5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 30);
            this.label2.TabIndex = 2;
            this.label2.Text = "공정";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSaveSelectState
            // 
            this.tlpSearchItem.SetColumnSpan(this.btnSaveSelectState, 3);
            this.btnSaveSelectState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveSelectState.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnSaveSelectState.Location = new System.Drawing.Point(323, 123);
            this.btnSaveSelectState.Name = "btnSaveSelectState";
            this.btnSaveSelectState.Size = new System.Drawing.Size(296, 35);
            this.btnSaveSelectState.TabIndex = 32;
            this.btnSaveSelectState.Text = "선택 설정 저장";
            this.btnSaveSelectState.UseVisualStyleBackColor = true;
            this.btnSaveSelectState.Click += new System.EventHandler(this.btnSaveSelectState_Click);
            // 
            // label10
            // 
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.label10.Location = new System.Drawing.Point(325, 85);
            this.label10.Margin = new System.Windows.Forms.Padding(5);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 30);
            this.label10.TabIndex = 5;
            this.label10.Text = "차대No";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtHogi
            // 
            this.txtHogi.BackColor = System.Drawing.Color.White;
            this.txtHogi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpSearchItem.SetColumnSpan(this.txtHogi, 2);
            this.txtHogi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHogi.Font = new System.Drawing.Font("맑은 고딕", 14F);
            this.txtHogi.Location = new System.Drawing.Point(400, 85);
            this.txtHogi.Margin = new System.Windows.Forms.Padding(5);
            this.txtHogi.Name = "txtHogi";
            this.txtHogi.Size = new System.Drawing.Size(217, 32);
            this.txtHogi.TabIndex = 50;
            this.txtHogi.Click += new System.EventHandler(this.txtHogi_Click);
            // 
            // gdInputData
            // 
            this.gdInputData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gdInputData.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gdInputData.Location = new System.Drawing.Point(8, 175);
            this.gdInputData.LookAndFeel.SkinName = "DevExpress Dark Style";
            this.gdInputData.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.gdInputData.LookAndFeel.UseDefaultLookAndFeel = false;
            this.gdInputData.MainView = this.gvInputData;
            this.gdInputData.Margin = new System.Windows.Forms.Padding(8);
            this.gdInputData.Name = "gdInputData";
            this.gdInputData.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.gdInputData.Size = new System.Drawing.Size(612, 467);
            this.gdInputData.TabIndex = 49;
            this.gdInputData.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvInputData});
            this.gdInputData.ProcessGridKey += new System.Windows.Forms.KeyEventHandler(this.gdInputData_ProcessGridKey);
            // 
            // gvInputData
            // 
            this.gvInputData.Appearance.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.gvInputData.Appearance.HeaderPanel.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.gvInputData.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(83)))), ((int)(((byte)(132)))));
            this.gvInputData.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gvInputData.Appearance.HeaderPanel.Options.UseFont = true;
            this.gvInputData.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.gvInputData.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.gvInputData.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gvInputData.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.gvInputData.Appearance.Row.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.gvInputData.Appearance.Row.Options.UseFont = true;
            this.gvInputData.Appearance.Row.Options.UseTextOptions = true;
            this.gvInputData.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gvInputData.ColumnPanelRowHeight = 50;
            this.gvInputData.GridControl = this.gdInputData;
            this.gvInputData.Name = "gvInputData";
            this.gvInputData.OptionsBehavior.ReadOnly = true;
            this.gvInputData.OptionsCustomization.AllowFilter = false;
            this.gvInputData.OptionsCustomization.AllowSort = false;
            this.gvInputData.OptionsFind.AllowFindPanel = false;
            this.gvInputData.OptionsFind.ShowFindButton = false;
            this.gvInputData.OptionsLayout.Columns.StoreAllOptions = true;
            this.gvInputData.OptionsMenu.EnableColumnMenu = false;
            this.gvInputData.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gvInputData.OptionsSelection.EnableAppearanceHideSelection = false;
            this.gvInputData.OptionsView.ColumnAutoWidth = false;
            this.gvInputData.OptionsView.ShowGroupPanel = false;
            this.gvInputData.RowHeight = 49;
            this.gvInputData.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.gvInputData_RowCellStyle);
            this.gvInputData.CustomRowCellEdit += new DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventHandler(this.gvInputData_CustomRowCellEdit);
            this.gvInputData.CustomRowCellEditForEditing += new DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventHandler(this.gvInputData_CustomRowCellEditForEditing);
            this.gvInputData.ShowingEditor += new System.ComponentModel.CancelEventHandler(this.gvInputData_ShowingEditor);
            this.gvInputData.HiddenEditor += new System.EventHandler(this.gvInputData_HiddenEditor);
            this.gvInputData.ShownEditor += new System.EventHandler(this.gvInputData_ShownEditor);
            this.gvInputData.CellValueChanging += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gvInputData_CellValueChanging);
            this.gvInputData.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.gvInputData_CustomColumnDisplayText);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.SystemColors.Control;
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.Font = new System.Drawing.Font("맑은 고딕", 50F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(3, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(634, 94);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "-";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // timerInput
            // 
            this.timerInput.Enabled = true;
            this.timerInput.Interval = 1000;
            this.timerInput.Tick += new System.EventHandler(this.timerInput_Tick);
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timerDbRead
            // 
            this.timerDbRead.Interval = 2000;
            this.timerDbRead.Tick += new System.EventHandler(this.timerDbRead_Tick);
            // 
            // InputMeasureData_V2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 830);
            this.Controls.Add(this.tlpBase);
            this.Name = "InputMeasureData_V2";
            this.Text = "SPC003010";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.InputMeasureData_FormClosing);
            this.Load += new System.EventHandler(this.SPC003010_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.InputMeasureData_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.InputMeasureData_KeyPress);
            this.Controls.SetChildIndex(this.tlpBase, 0);
            this.tlpBase.ResumeLayout(false);
            this.pnlBaseTop.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tlpSubLeft.ResumeLayout(false);
            this.pnlSubLeftTop.ResumeLayout(false);
            this.pnlSubLeftTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webView2)).EndInit();
            this.tlpSubRightMain.ResumeLayout(false);
            this.tblSubRightBottom.ResumeLayout(false);
            this.tlpSearchItem.ResumeLayout(false);
            this.tlpSearchItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gdInputData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvInputData)).EndInit();
            this.ResumeLayout(false);

        }

        

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpBase;
        private System.Windows.Forms.Panel pnlBaseTop;
        private System.Windows.Forms.Label lblBaseTopTitle;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tlpSubLeft;
        private System.Windows.Forms.Panel pnlSubLeftTop;
        private System.Windows.Forms.CheckBox chkShowSpecInfo;
        private System.Windows.Forms.Timer timerInput;
        private System.Windows.Forms.TableLayoutPanel tlpSubRightMain;
        private System.Windows.Forms.TableLayoutPanel tblSubRightBottom;
        private System.Windows.Forms.TableLayoutPanel tlpSearchItem;
        private System.Windows.Forms.DateTimePicker dtDate;
        private ucComboBoxGrid2 cboUserId;
        private ucComboBoxGrid2 cboLineId;
        private ucComboBoxGrid2 cboGodsId;
        private ucComboBoxGrid2 cboProcId;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private ucComboBoxGrid2 cboFactory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblUserName;
        private DevExpress.XtraGrid.GridControl gdInputData;
        private DevExpress.XtraGrid.Views.Grid.GridView gvInputData;
        private System.Windows.Forms.Button btnSave;
        private Button btnClearAll;
        private Button btnClearItem;
        private CheckBox chkCursorDirect;
        private CheckBox chkIsCas;
        private CheckBox chkChartView;
        private Label label7;
        private Button btnSaveSelectState;
        private Timer timer1;
        private Timer timerDbRead;
        private ucComboBoxGrid2 cboHQUNIT;
        private Label label6;
        private Label label8;
        private ucComboBoxGrid2 cboHQ;
        private Label label9;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView2;
        private Label label10;
        private TextBox txtHogi;
    }
}