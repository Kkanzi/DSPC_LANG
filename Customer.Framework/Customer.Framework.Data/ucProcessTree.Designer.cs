namespace Customer.Framework.Data
{
    partial class ucProcessTree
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

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucProcessTree));
            this.imageProcess = new System.Windows.Forms.ImageList(this.components);
            this.treeProcess = new System.Windows.Forms.TreeView();
            this.SuspendLayout();
            // 
            // imageProcess
            // 
            this.imageProcess.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageProcess.ImageStream")));
            this.imageProcess.TransparentColor = System.Drawing.Color.Transparent;
            this.imageProcess.Images.SetKeyName(0, "FolderIcon.png");
            this.imageProcess.Images.SetKeyName(1, "FolderIcon_gray.png");
            // 
            // treeProcess
            // 
            this.treeProcess.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeProcess.ImageIndex = 0;
            this.treeProcess.ImageList = this.imageProcess;
            this.treeProcess.Location = new System.Drawing.Point(0, 0);
            this.treeProcess.Name = "treeProcess";
            this.treeProcess.SelectedImageIndex = 0;
            this.treeProcess.Size = new System.Drawing.Size(234, 344);
            this.treeProcess.TabIndex = 3;
            this.treeProcess.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeProcess_AfterSelect);
            // 
            // ucProcessTree
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.treeProcess);
            this.Name = "ucProcessTree";
            this.Size = new System.Drawing.Size(234, 344);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ImageList imageProcess;
        private System.Windows.Forms.TreeView treeProcess;
    }
}
