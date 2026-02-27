namespace Customer.SPC.Setting
{
    partial class SPC001050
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
            this.gbChangePw = new System.Windows.Forms.GroupBox();
            this.btnChangePw = new System.Windows.Forms.Button();
            this.lblPwConfirm = new System.Windows.Forms.Label();
            this.lblPw = new System.Windows.Forms.Label();
            this.txtPwConfirm = new System.Windows.Forms.TextBox();
            this.txtPw = new System.Windows.Forms.TextBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.gbChangeInfo = new System.Windows.Forms.GroupBox();
            this.cboFavorite = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnChangeInfo = new System.Windows.Forms.Button();
            this.cboArea = new System.Windows.Forms.ComboBox();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblMobile = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.chkPw = new System.Windows.Forms.CheckBox();
            this.txtVisiblePw = new System.Windows.Forms.TextBox();
            this.lblInform = new System.Windows.Forms.Label();
            this.txtVisiblePwConfirm = new System.Windows.Forms.TextBox();
            this.chkPwConfirm = new System.Windows.Forms.CheckBox();
            this.gbChangePw.SuspendLayout();
            this.gbChangeInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbChangePw
            // 
            this.gbChangePw.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbChangePw.Controls.Add(this.chkPwConfirm);
            this.gbChangePw.Controls.Add(this.chkPw);
            this.gbChangePw.Controls.Add(this.txtVisiblePwConfirm);
            this.gbChangePw.Controls.Add(this.lblInform);
            this.gbChangePw.Controls.Add(this.txtVisiblePw);
            this.gbChangePw.Controls.Add(this.btnChangePw);
            this.gbChangePw.Controls.Add(this.lblPwConfirm);
            this.gbChangePw.Controls.Add(this.lblPw);
            this.gbChangePw.Controls.Add(this.txtPwConfirm);
            this.gbChangePw.Controls.Add(this.txtPw);
            this.gbChangePw.Location = new System.Drawing.Point(12, 44);
            this.gbChangePw.Name = "gbChangePw";
            this.gbChangePw.Size = new System.Drawing.Size(810, 68);
            this.gbChangePw.TabIndex = 2;
            this.gbChangePw.TabStop = false;
            this.gbChangePw.Text = "암호 변경";
            // 
            // btnChangePw
            // 
            this.btnChangePw.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnChangePw.Location = new System.Drawing.Point(418, 18);
            this.btnChangePw.Name = "btnChangePw";
            this.btnChangePw.Size = new System.Drawing.Size(123, 39);
            this.btnChangePw.TabIndex = 4;
            this.btnChangePw.Text = "암호 변경";
            this.btnChangePw.UseVisualStyleBackColor = true;
            this.btnChangePw.Click += new System.EventHandler(this.btnChangePw_Click);
            // 
            // lblPwConfirm
            // 
            this.lblPwConfirm.AutoSize = true;
            this.lblPwConfirm.Location = new System.Drawing.Point(205, 24);
            this.lblPwConfirm.Name = "lblPwConfirm";
            this.lblPwConfirm.Size = new System.Drawing.Size(57, 12);
            this.lblPwConfirm.TabIndex = 3;
            this.lblPwConfirm.Text = "암호 확인";
            // 
            // lblPw
            // 
            this.lblPw.AutoSize = true;
            this.lblPw.Location = new System.Drawing.Point(22, 24);
            this.lblPw.Name = "lblPw";
            this.lblPw.Size = new System.Drawing.Size(69, 12);
            this.lblPw.TabIndex = 2;
            this.lblPw.Text = "변경할 암호";
            // 
            // txtPwConfirm
            // 
            this.txtPwConfirm.Location = new System.Drawing.Point(203, 39);
            this.txtPwConfirm.Name = "txtPwConfirm";
            this.txtPwConfirm.PasswordChar = '*';
            this.txtPwConfirm.Size = new System.Drawing.Size(164, 21);
            this.txtPwConfirm.TabIndex = 1;
            // 
            // txtPw
            // 
            this.txtPw.Location = new System.Drawing.Point(22, 39);
            this.txtPw.Name = "txtPw";
            this.txtPw.PasswordChar = '*';
            this.txtPw.Size = new System.Drawing.Size(164, 21);
            this.txtPw.TabIndex = 0;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblInfo.Location = new System.Drawing.Point(12, 16);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(115, 16);
            this.lblInfo.TabIndex = 3;
            this.lblInfo.Text = "{0} 님의 정보";
            // 
            // gbChangeInfo
            // 
            this.gbChangeInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbChangeInfo.BackColor = System.Drawing.Color.White;
            this.gbChangeInfo.Controls.Add(this.cboFavorite);
            this.gbChangeInfo.Controls.Add(this.label1);
            this.gbChangeInfo.Controls.Add(this.btnChangeInfo);
            this.gbChangeInfo.Controls.Add(this.cboArea);
            this.gbChangeInfo.Controls.Add(this.cboDepartment);
            this.gbChangeInfo.Controls.Add(this.txtEmail);
            this.gbChangeInfo.Controls.Add(this.txtMobile);
            this.gbChangeInfo.Controls.Add(this.txtPhone);
            this.gbChangeInfo.Controls.Add(this.txtName);
            this.gbChangeInfo.Controls.Add(this.lblArea);
            this.gbChangeInfo.Controls.Add(this.lblDepartment);
            this.gbChangeInfo.Controls.Add(this.lblEmail);
            this.gbChangeInfo.Controls.Add(this.lblMobile);
            this.gbChangeInfo.Controls.Add(this.lblPhone);
            this.gbChangeInfo.Controls.Add(this.lblName);
            this.gbChangeInfo.Location = new System.Drawing.Point(12, 131);
            this.gbChangeInfo.Name = "gbChangeInfo";
            this.gbChangeInfo.Size = new System.Drawing.Size(810, 316);
            this.gbChangeInfo.TabIndex = 4;
            this.gbChangeInfo.TabStop = false;
            this.gbChangeInfo.Text = "정보 변경";
            // 
            // cboFavorite
            // 
            this.cboFavorite.FormattingEnabled = true;
            this.cboFavorite.Location = new System.Drawing.Point(86, 270);
            this.cboFavorite.Name = "cboFavorite";
            this.cboFavorite.Size = new System.Drawing.Size(220, 20);
            this.cboFavorite.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 273);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 13;
            this.label1.Text = "시작메뉴";
            // 
            // btnChangeInfo
            // 
            this.btnChangeInfo.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnChangeInfo.Location = new System.Drawing.Point(418, 20);
            this.btnChangeInfo.Name = "btnChangeInfo";
            this.btnChangeInfo.Size = new System.Drawing.Size(123, 39);
            this.btnChangeInfo.TabIndex = 12;
            this.btnChangeInfo.Text = "정보 변경";
            this.btnChangeInfo.UseVisualStyleBackColor = true;
            this.btnChangeInfo.Click += new System.EventHandler(this.btnChangeInfo_Click);
            // 
            // cboArea
            // 
            this.cboArea.FormattingEnabled = true;
            this.cboArea.Location = new System.Drawing.Point(86, 232);
            this.cboArea.Name = "cboArea";
            this.cboArea.Size = new System.Drawing.Size(220, 20);
            this.cboArea.TabIndex = 11;
            // 
            // cboDepartment
            // 
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(86, 191);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(220, 20);
            this.cboDepartment.TabIndex = 10;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(86, 151);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(220, 21);
            this.txtEmail.TabIndex = 9;
            // 
            // txtMobile
            // 
            this.txtMobile.Location = new System.Drawing.Point(86, 107);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Size = new System.Drawing.Size(220, 21);
            this.txtMobile.TabIndex = 8;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(86, 67);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(220, 21);
            this.txtPhone.TabIndex = 7;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(86, 28);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(220, 21);
            this.txtName.TabIndex = 6;
            // 
            // lblArea
            // 
            this.lblArea.AutoSize = true;
            this.lblArea.Location = new System.Drawing.Point(20, 235);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(29, 12);
            this.lblArea.TabIndex = 5;
            this.lblArea.Text = "지역";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Location = new System.Drawing.Point(20, 194);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(29, 12);
            this.lblDepartment.TabIndex = 4;
            this.lblDepartment.Text = "부서";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(22, 154);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(41, 12);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "이메일";
            // 
            // lblMobile
            // 
            this.lblMobile.AutoSize = true;
            this.lblMobile.Location = new System.Drawing.Point(20, 110);
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.Size = new System.Drawing.Size(53, 12);
            this.lblMobile.TabIndex = 2;
            this.lblMobile.Text = "모바일폰";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(20, 70);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(29, 12);
            this.lblPhone.TabIndex = 1;
            this.lblPhone.Text = "전화";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(21, 31);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(29, 12);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "이름";
            // 
            // chkPw
            // 
            this.chkPw.AutoSize = true;
            this.chkPw.Location = new System.Drawing.Point(170, 43);
            this.chkPw.Name = "chkPw";
            this.chkPw.Size = new System.Drawing.Size(15, 14);
            this.chkPw.TabIndex = 5;
            this.chkPw.UseVisualStyleBackColor = true;
            this.chkPw.CheckedChanged += new System.EventHandler(this.chkPw_CheckedChanged);
            // 
            // txtVisiblePw
            // 
            this.txtVisiblePw.Location = new System.Drawing.Point(22, 39);
            this.txtVisiblePw.Name = "txtVisiblePw";
            this.txtVisiblePw.ReadOnly = true;
            this.txtVisiblePw.Size = new System.Drawing.Size(164, 21);
            this.txtVisiblePw.TabIndex = 6;
            this.txtVisiblePw.Visible = false;
            // 
            // lblInform
            // 
            this.lblInform.AutoSize = true;
            this.lblInform.BackColor = System.Drawing.Color.Transparent;
            this.lblInform.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblInform.ForeColor = System.Drawing.Color.Blue;
            this.lblInform.Location = new System.Drawing.Point(547, 28);
            this.lblInform.Name = "lblInform";
            this.lblInform.Size = new System.Drawing.Size(349, 17);
            this.lblInform.TabIndex = 7;
            this.lblInform.Text = " 영문 대/소문자, 숫자, 특수기호 조합 사용할 수 있습니다.";
            // 
            // txtVisiblePwConfirm
            // 
            this.txtVisiblePwConfirm.Location = new System.Drawing.Point(203, 39);
            this.txtVisiblePwConfirm.Name = "txtVisiblePwConfirm";
            this.txtVisiblePwConfirm.ReadOnly = true;
            this.txtVisiblePwConfirm.Size = new System.Drawing.Size(164, 21);
            this.txtVisiblePwConfirm.TabIndex = 8;
            this.txtVisiblePwConfirm.Visible = false;
            // 
            // chkPwConfirm
            // 
            this.chkPwConfirm.AutoSize = true;
            this.chkPwConfirm.Location = new System.Drawing.Point(351, 43);
            this.chkPwConfirm.Name = "chkPwConfirm";
            this.chkPwConfirm.Size = new System.Drawing.Size(15, 14);
            this.chkPwConfirm.TabIndex = 9;
            this.chkPwConfirm.UseVisualStyleBackColor = true;
            this.chkPwConfirm.CheckedChanged += new System.EventHandler(this.chkPwConfirm_CheckedChanged);
            // 
            // SPC001050
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(834, 544);
            this.Controls.Add(this.gbChangeInfo);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.gbChangePw);
            this.Name = "SPC001050";
            this.Text = "SPC001050";
            this.Load += new System.EventHandler(this.SPC001050_Load);
            this.Controls.SetChildIndex(this.gbChangePw, 0);
            this.Controls.SetChildIndex(this.lblInfo, 0);
            this.Controls.SetChildIndex(this.gbChangeInfo, 0);
            this.gbChangePw.ResumeLayout(false);
            this.gbChangePw.PerformLayout();
            this.gbChangeInfo.ResumeLayout(false);
            this.gbChangeInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbChangePw;
        private System.Windows.Forms.Label lblPwConfirm;
        private System.Windows.Forms.Label lblPw;
        private System.Windows.Forms.TextBox txtPwConfirm;
        private System.Windows.Forms.TextBox txtPw;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnChangePw;
        private System.Windows.Forms.GroupBox gbChangeInfo;
        private System.Windows.Forms.Button btnChangeInfo;
        private System.Windows.Forms.ComboBox cboArea;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.ComboBox cboFavorite;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkPw;
        private System.Windows.Forms.TextBox txtVisiblePw;
        private System.Windows.Forms.Label lblInform;
        private System.Windows.Forms.CheckBox chkPwConfirm;
        private System.Windows.Forms.TextBox txtVisiblePwConfirm;
    }
}