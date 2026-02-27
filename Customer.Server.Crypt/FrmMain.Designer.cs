namespace Customer.Server.Crypt
{
    partial class FrmMain
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.tlpBase = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtDecryptResult = new System.Windows.Forms.TextBox();
            this.txDecryptOrg = new System.Windows.Forms.TextBox();
            this.btnDecrypt = new System.Windows.Forms.Button();
            this.btnEncrypt = new System.Windows.Forms.Button();
            this.tlpEncrypt = new System.Windows.Forms.TableLayoutPanel();
            this.txtEncryptResult = new System.Windows.Forms.TextBox();
            this.txtEncryptOrg = new System.Windows.Forms.TextBox();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.rbRSA = new System.Windows.Forms.RadioButton();
            this.rbDES = new System.Windows.Forms.RadioButton();
            this.tlpBase.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tlpEncrypt.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpBase
            // 
            this.tlpBase.ColumnCount = 2;
            this.tlpBase.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBase.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpBase.Controls.Add(this.tableLayoutPanel1, 0, 2);
            this.tlpBase.Controls.Add(this.btnDecrypt, 1, 2);
            this.tlpBase.Controls.Add(this.btnEncrypt, 1, 1);
            this.tlpBase.Controls.Add(this.tlpEncrypt, 0, 1);
            this.tlpBase.Controls.Add(this.pnlTop, 0, 0);
            this.tlpBase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBase.Location = new System.Drawing.Point(0, 0);
            this.tlpBase.Name = "tlpBase";
            this.tlpBase.RowCount = 3;
            this.tlpBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBase.Size = new System.Drawing.Size(695, 427);
            this.tlpBase.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.txtDecryptResult, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txDecryptOrg, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 241);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(539, 183);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // txtDecryptResult
            // 
            this.txtDecryptResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDecryptResult.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtDecryptResult.Location = new System.Drawing.Point(3, 94);
            this.txtDecryptResult.Multiline = true;
            this.txtDecryptResult.Name = "txtDecryptResult";
            this.txtDecryptResult.ReadOnly = true;
            this.txtDecryptResult.Size = new System.Drawing.Size(533, 86);
            this.txtDecryptResult.TabIndex = 2;
            // 
            // txDecryptOrg
            // 
            this.txDecryptOrg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txDecryptOrg.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txDecryptOrg.Location = new System.Drawing.Point(3, 3);
            this.txDecryptOrg.Multiline = true;
            this.txDecryptOrg.Name = "txDecryptOrg";
            this.txDecryptOrg.Size = new System.Drawing.Size(533, 85);
            this.txDecryptOrg.TabIndex = 1;
            // 
            // btnDecrypt
            // 
            this.btnDecrypt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDecrypt.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnDecrypt.Location = new System.Drawing.Point(548, 241);
            this.btnDecrypt.Name = "btnDecrypt";
            this.btnDecrypt.Size = new System.Drawing.Size(144, 183);
            this.btnDecrypt.TabIndex = 5;
            this.btnDecrypt.Text = "복호화";
            this.btnDecrypt.UseVisualStyleBackColor = true;
            this.btnDecrypt.Click += new System.EventHandler(this.btnDecrypt_Click);
            // 
            // btnEncrypt
            // 
            this.btnEncrypt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEncrypt.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnEncrypt.Location = new System.Drawing.Point(548, 53);
            this.btnEncrypt.Name = "btnEncrypt";
            this.btnEncrypt.Size = new System.Drawing.Size(144, 182);
            this.btnEncrypt.TabIndex = 4;
            this.btnEncrypt.Text = "암호화";
            this.btnEncrypt.UseVisualStyleBackColor = true;
            this.btnEncrypt.Click += new System.EventHandler(this.btnEncrypt_Click);
            // 
            // tlpEncrypt
            // 
            this.tlpEncrypt.ColumnCount = 1;
            this.tlpEncrypt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpEncrypt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpEncrypt.Controls.Add(this.txtEncryptResult, 0, 1);
            this.tlpEncrypt.Controls.Add(this.txtEncryptOrg, 0, 0);
            this.tlpEncrypt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpEncrypt.Location = new System.Drawing.Point(3, 53);
            this.tlpEncrypt.Name = "tlpEncrypt";
            this.tlpEncrypt.RowCount = 2;
            this.tlpEncrypt.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpEncrypt.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpEncrypt.Size = new System.Drawing.Size(539, 182);
            this.tlpEncrypt.TabIndex = 6;
            // 
            // txtEncryptResult
            // 
            this.txtEncryptResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEncryptResult.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtEncryptResult.Location = new System.Drawing.Point(3, 94);
            this.txtEncryptResult.Multiline = true;
            this.txtEncryptResult.Name = "txtEncryptResult";
            this.txtEncryptResult.ReadOnly = true;
            this.txtEncryptResult.Size = new System.Drawing.Size(533, 85);
            this.txtEncryptResult.TabIndex = 1;
            // 
            // txtEncryptOrg
            // 
            this.txtEncryptOrg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEncryptOrg.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtEncryptOrg.Location = new System.Drawing.Point(3, 3);
            this.txtEncryptOrg.Multiline = true;
            this.txtEncryptOrg.Name = "txtEncryptOrg";
            this.txtEncryptOrg.Size = new System.Drawing.Size(533, 85);
            this.txtEncryptOrg.TabIndex = 0;
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.rbDES);
            this.pnlTop.Controls.Add(this.rbRSA);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTop.Location = new System.Drawing.Point(3, 3);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(539, 44);
            this.pnlTop.TabIndex = 8;
            // 
            // rbRSA
            // 
            this.rbRSA.AutoSize = true;
            this.rbRSA.Checked = true;
            this.rbRSA.Location = new System.Drawing.Point(9, 13);
            this.rbRSA.Name = "rbRSA";
            this.rbRSA.Size = new System.Drawing.Size(87, 16);
            this.rbRSA.TabIndex = 0;
            this.rbRSA.TabStop = true;
            this.rbRSA.Text = "RSA 암호화";
            this.rbRSA.UseVisualStyleBackColor = true;
            // 
            // rbDES
            // 
            this.rbDES.AutoSize = true;
            this.rbDES.Location = new System.Drawing.Point(107, 13);
            this.rbDES.Name = "rbDES";
            this.rbDES.Size = new System.Drawing.Size(87, 16);
            this.rbDES.TabIndex = 0;
            this.rbDES.Text = "DES 암호화";
            this.rbDES.UseVisualStyleBackColor = true;
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(695, 427);
            this.Controls.Add(this.tlpBase);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "문자열 암, 복호화";
            this.tlpBase.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tlpEncrypt.ResumeLayout(false);
            this.tlpEncrypt.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpBase;
        private System.Windows.Forms.Button btnDecrypt;
        private System.Windows.Forms.Button btnEncrypt;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox txtDecryptResult;
        private System.Windows.Forms.TextBox txDecryptOrg;
        private System.Windows.Forms.TableLayoutPanel tlpEncrypt;
        private System.Windows.Forms.TextBox txtEncryptResult;
        private System.Windows.Forms.TextBox txtEncryptOrg;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.RadioButton rbDES;
        private System.Windows.Forms.RadioButton rbRSA;
    }
}

