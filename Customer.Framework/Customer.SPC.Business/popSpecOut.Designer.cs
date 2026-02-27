namespace Customer.SPC.Business
{
    partial class popSpecOut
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
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtType = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.txtLotId = new System.Windows.Forms.TextBox();
            this.lblLotId = new System.Windows.Forms.Label();
            this.txtInsp = new System.Windows.Forms.TextBox();
            this.lblInsp = new System.Windows.Forms.Label();
            this.txtGodsNAME = new System.Windows.Forms.TextBox();
            this.lblGods = new System.Windows.Forms.Label();
            this.txtProcess = new System.Windows.Forms.TextBox();
            this.lblProc = new System.Windows.Forms.Label();
            this.txtLine = new System.Windows.Forms.TextBox();
            this.lblLine = new System.Windows.Forms.Label();
            this.txtInspDt = new System.Windows.Forms.TextBox();
            this.lblInspDt = new System.Windows.Forms.Label();
            this.lblFactory = new System.Windows.Forms.Label();
            this.txtFactory = new System.Windows.Forms.TextBox();
            this.lblCheckCode = new System.Windows.Forms.Label();
            this.cboCheckCode = new System.Windows.Forms.ComboBox();
            this.cboTreatYN = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtHQ = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtHQUNIT = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnSave.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSave.Location = new System.Drawing.Point(425, 5);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 35);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "저 장";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.SystemColors.Control;
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Controls.Add(this.btnSave);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 451);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(584, 45);
            this.pnlBottom.TabIndex = 21;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.Location = new System.Drawing.Point(503, 5);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 35);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "취 소";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(60, -17);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(29, 12);
            this.label11.TabIndex = 24;
            this.label11.Text = "설비";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, -55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 12);
            this.label1.TabIndex = 22;
            this.label1.Text = "이상 발생일자";
            // 
            // txtType
            // 
            this.txtType.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtType.Location = new System.Drawing.Point(378, 266);
            this.txtType.Name = "txtType";
            this.txtType.ReadOnly = true;
            this.txtType.Size = new System.Drawing.Size(170, 33);
            this.txtType.TabIndex = 41;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblType.Location = new System.Drawing.Point(319, 270);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(50, 25);
            this.lblType.TabIndex = 40;
            this.lblType.Text = "유형";
            // 
            // txtLotId
            // 
            this.txtLotId.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtLotId.Location = new System.Drawing.Point(118, 325);
            this.txtLotId.Name = "txtLotId";
            this.txtLotId.ReadOnly = true;
            this.txtLotId.Size = new System.Drawing.Size(170, 33);
            this.txtLotId.TabIndex = 38;
            // 
            // lblLotId
            // 
            this.lblLotId.AutoSize = true;
            this.lblLotId.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLotId.Location = new System.Drawing.Point(44, 329);
            this.lblLotId.Name = "lblLotId";
            this.lblLotId.Size = new System.Drawing.Size(65, 25);
            this.lblLotId.TabIndex = 36;
            this.lblLotId.Text = "Lot ID";
            // 
            // txtInsp
            // 
            this.txtInsp.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtInsp.Location = new System.Drawing.Point(118, 266);
            this.txtInsp.Name = "txtInsp";
            this.txtInsp.ReadOnly = true;
            this.txtInsp.Size = new System.Drawing.Size(170, 33);
            this.txtInsp.TabIndex = 39;
            // 
            // lblInsp
            // 
            this.lblInsp.AutoSize = true;
            this.lblInsp.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblInsp.Location = new System.Drawing.Point(59, 270);
            this.lblInsp.Name = "lblInsp";
            this.lblInsp.Size = new System.Drawing.Size(50, 25);
            this.lblInsp.TabIndex = 37;
            this.lblInsp.Text = "항목";
            // 
            // txtGodsNAME
            // 
            this.txtGodsNAME.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtGodsNAME.Location = new System.Drawing.Point(118, 207);
            this.txtGodsNAME.Name = "txtGodsNAME";
            this.txtGodsNAME.ReadOnly = true;
            this.txtGodsNAME.Size = new System.Drawing.Size(170, 33);
            this.txtGodsNAME.TabIndex = 33;
            // 
            // lblGods
            // 
            this.lblGods.AutoSize = true;
            this.lblGods.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblGods.Location = new System.Drawing.Point(59, 211);
            this.lblGods.Name = "lblGods";
            this.lblGods.Size = new System.Drawing.Size(50, 25);
            this.lblGods.TabIndex = 32;
            this.lblGods.Text = "품명";
            // 
            // txtProcess
            // 
            this.txtProcess.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtProcess.Location = new System.Drawing.Point(378, 207);
            this.txtProcess.Name = "txtProcess";
            this.txtProcess.ReadOnly = true;
            this.txtProcess.Size = new System.Drawing.Size(170, 33);
            this.txtProcess.TabIndex = 31;
            // 
            // lblProc
            // 
            this.lblProc.AutoSize = true;
            this.lblProc.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblProc.Location = new System.Drawing.Point(319, 211);
            this.lblProc.Name = "lblProc";
            this.lblProc.Size = new System.Drawing.Size(50, 25);
            this.lblProc.TabIndex = 30;
            this.lblProc.Text = "공정";
            // 
            // txtLine
            // 
            this.txtLine.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtLine.Location = new System.Drawing.Point(378, 150);
            this.txtLine.Name = "txtLine";
            this.txtLine.ReadOnly = true;
            this.txtLine.Size = new System.Drawing.Size(170, 33);
            this.txtLine.TabIndex = 29;
            // 
            // lblLine
            // 
            this.lblLine.AutoSize = true;
            this.lblLine.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLine.Location = new System.Drawing.Point(319, 154);
            this.lblLine.Name = "lblLine";
            this.lblLine.Size = new System.Drawing.Size(50, 25);
            this.lblLine.TabIndex = 28;
            this.lblLine.Text = "설비";
            // 
            // txtInspDt
            // 
            this.txtInspDt.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtInspDt.Location = new System.Drawing.Point(118, 30);
            this.txtInspDt.Name = "txtInspDt";
            this.txtInspDt.ReadOnly = true;
            this.txtInspDt.Size = new System.Drawing.Size(430, 33);
            this.txtInspDt.TabIndex = 27;
            // 
            // lblInspDt
            // 
            this.lblInspDt.AutoSize = true;
            this.lblInspDt.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblInspDt.Location = new System.Drawing.Point(21, 34);
            this.lblInspDt.Name = "lblInspDt";
            this.lblInspDt.Size = new System.Drawing.Size(88, 25);
            this.lblInspDt.TabIndex = 26;
            this.lblInspDt.Text = "발생일자";
            // 
            // lblFactory
            // 
            this.lblFactory.AutoSize = true;
            this.lblFactory.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblFactory.Location = new System.Drawing.Point(59, 154);
            this.lblFactory.Name = "lblFactory";
            this.lblFactory.Size = new System.Drawing.Size(50, 25);
            this.lblFactory.TabIndex = 28;
            this.lblFactory.Text = "공장";
            // 
            // txtFactory
            // 
            this.txtFactory.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtFactory.Location = new System.Drawing.Point(118, 150);
            this.txtFactory.Name = "txtFactory";
            this.txtFactory.ReadOnly = true;
            this.txtFactory.Size = new System.Drawing.Size(170, 33);
            this.txtFactory.TabIndex = 29;
            // 
            // lblCheckCode
            // 
            this.lblCheckCode.AutoSize = true;
            this.lblCheckCode.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCheckCode.Location = new System.Drawing.Point(21, 388);
            this.lblCheckCode.Name = "lblCheckCode";
            this.lblCheckCode.Size = new System.Drawing.Size(88, 25);
            this.lblCheckCode.TabIndex = 36;
            this.lblCheckCode.Text = "조치방안";
            // 
            // cboCheckCode
            // 
            this.cboCheckCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCheckCode.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboCheckCode.FormattingEnabled = true;
            this.cboCheckCode.Location = new System.Drawing.Point(118, 384);
            this.cboCheckCode.Name = "cboCheckCode";
            this.cboCheckCode.Size = new System.Drawing.Size(430, 33);
            this.cboCheckCode.TabIndex = 42;
            // 
            // cboTreatYN
            // 
            this.cboTreatYN.AutoSize = true;
            this.cboTreatYN.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cboTreatYN.Location = new System.Drawing.Point(324, 327);
            this.cboTreatYN.Name = "cboTreatYN";
            this.cboTreatYN.Size = new System.Drawing.Size(107, 29);
            this.cboTreatYN.TabIndex = 43;
            this.cboTreatYN.Text = "조치완료";
            this.cboTreatYN.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(239, 420);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(309, 17);
            this.label2.TabIndex = 44;
            this.label2.Text = "조치방안은 공통코드중 불량조치유형을 등록하세요";
            // 
            // txtHQ
            // 
            this.txtHQ.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtHQ.Location = new System.Drawing.Point(118, 96);
            this.txtHQ.Name = "txtHQ";
            this.txtHQ.ReadOnly = true;
            this.txtHQ.Size = new System.Drawing.Size(170, 33);
            this.txtHQ.TabIndex = 47;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(59, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 25);
            this.label3.TabIndex = 45;
            this.label3.Text = "회사";
            // 
            // txtHQUNIT
            // 
            this.txtHQUNIT.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtHQUNIT.Location = new System.Drawing.Point(378, 96);
            this.txtHQUNIT.Name = "txtHQUNIT";
            this.txtHQUNIT.ReadOnly = true;
            this.txtHQUNIT.Size = new System.Drawing.Size(170, 33);
            this.txtHQUNIT.TabIndex = 48;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(319, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 25);
            this.label4.TabIndex = 46;
            this.label4.Text = "본부";
            // 
            // popSpecOut
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(584, 496);
            this.Controls.Add(this.txtHQ);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtHQUNIT);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cboTreatYN);
            this.Controls.Add(this.cboCheckCode);
            this.Controls.Add(this.txtType);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.txtLotId);
            this.Controls.Add(this.lblCheckCode);
            this.Controls.Add(this.lblLotId);
            this.Controls.Add(this.txtInsp);
            this.Controls.Add(this.lblInsp);
            this.Controls.Add(this.txtGodsNAME);
            this.Controls.Add(this.lblGods);
            this.Controls.Add(this.txtProcess);
            this.Controls.Add(this.lblProc);
            this.Controls.Add(this.txtFactory);
            this.Controls.Add(this.lblFactory);
            this.Controls.Add(this.txtLine);
            this.Controls.Add(this.lblLine);
            this.Controls.Add(this.txtInspDt);
            this.Controls.Add(this.lblInspDt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.pnlBottom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "popSpecOut";
            this.Text = " [ 불량 등록 ]";
            this.Load += new System.EventHandler(this.popSpecOut_Load);
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.TextBox txtLotId;
        private System.Windows.Forms.Label lblLotId;
        private System.Windows.Forms.TextBox txtInsp;
        private System.Windows.Forms.Label lblInsp;
        private System.Windows.Forms.TextBox txtGodsNAME;
        private System.Windows.Forms.Label lblGods;
        private System.Windows.Forms.TextBox txtProcess;
        private System.Windows.Forms.Label lblProc;
        private System.Windows.Forms.TextBox txtLine;
        private System.Windows.Forms.Label lblLine;
        private System.Windows.Forms.TextBox txtInspDt;
        private System.Windows.Forms.Label lblInspDt;
        private System.Windows.Forms.Label lblFactory;
        private System.Windows.Forms.TextBox txtFactory;
        private System.Windows.Forms.Label lblCheckCode;
        private System.Windows.Forms.ComboBox cboCheckCode;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.CheckBox cboTreatYN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtHQ;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtHQUNIT;
        private System.Windows.Forms.Label label4;
    }
}