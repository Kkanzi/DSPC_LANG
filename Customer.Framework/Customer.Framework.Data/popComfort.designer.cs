namespace Customer.Framework.Data
{
    partial class popComfort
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
            this.comboBox_port = new System.Windows.Forms.ComboBox();
            this.SbAdd = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // comboBox_port
            // 
            this.comboBox_port.Font = new System.Drawing.Font("굴림", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.comboBox_port.FormattingEnabled = true;
            this.comboBox_port.Location = new System.Drawing.Point(62, 76);
            this.comboBox_port.Name = "comboBox_port";
            this.comboBox_port.Size = new System.Drawing.Size(189, 35);
            this.comboBox_port.TabIndex = 0;
            // 
            // SbAdd
            // 
            this.SbAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.SbAdd.Appearance.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.SbAdd.Appearance.Options.UseFont = true;
            this.SbAdd.Location = new System.Drawing.Point(62, 142);
            this.SbAdd.Name = "SbAdd";
            this.SbAdd.Size = new System.Drawing.Size(189, 40);
            this.SbAdd.TabIndex = 233;
            this.SbAdd.Text = "연결";
            this.SbAdd.Click += new System.EventHandler(this.SbAdd_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(58, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 21);
            this.label1.TabIndex = 234;
            this.label1.Text = "COM 포트 설정";
            // 
            // COMFORT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(325, 217);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SbAdd);
            this.Controls.Add(this.comboBox_port);
            this.Name = "COMFORT";
            this.Text = "COMFORT";
            this.Load += new System.EventHandler(this.COMFORT_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox_port;
        private DevExpress.XtraEditors.SimpleButton SbAdd;
        private System.Windows.Forms.Label label1;
    }
}