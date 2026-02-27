using System;
using System.Windows.Forms;
using Customer.Framework.Data;
using Solva.Framework.Data;
using Solva.Framework.DB;

namespace Customer.Framework.Main
{
    public partial class ucToolBar : UserControl
    {
        // 툴버튼 클릭 이벤트
        public event ToolButtonClickEventHandler ToolButtonClick;

        public ucToolBar()
        {
            InitializeComponent();

            // 툴팁설정
            this.toolTip1.SetToolTip(btnQuery, MultiLanguageInfo.Info.GetTranslatedWord("조회"));
            this.toolTip1.SetToolTip(btnSave, MultiLanguageInfo.Info.GetTranslatedWord("저장"));
            this.toolTip1.SetToolTip(btnDelete, MultiLanguageInfo.Info.GetTranslatedWord("삭제"));
            this.toolTip1.SetToolTip(btnDownload, MultiLanguageInfo.Info.GetTranslatedWord("엑셀 다운로드"));
            this.toolTip1.SetToolTip(btnUpload, MultiLanguageInfo.Info.GetTranslatedWord("엑셀 업로드"));
            this.toolTip1.SetToolTip(btnPrint, MultiLanguageInfo.Info.GetTranslatedWord("프린트"));
            this.toolTip1.SetToolTip(picQuit, MultiLanguageInfo.Info.GetTranslatedWord("시스템 종료"));
        }

        // 툴버튼 OnOff 세팅
        public void setOnOff(string[] setData)
        {
            this.btnQuery.Enabled = setData[0] == "Y" ? true : false;
            this.btnSave.Enabled = setData[1] == "Y" ? true : false;
            this.btnDelete.Enabled = setData[2] == "Y" ? true : false;
            this.btnDownload.Enabled = setData[3] == "Y" ? true : false;
            this.btnUpload.Enabled = setData[4] == "Y" ? true : false;
            this.btnPrint.Enabled = setData[5] == "Y" ? true : false;
        }

        public void setOffSaveButton(bool enable)
        {
            this.btnSave.Enabled = enable;
        }

        // 개별 툴버튼의 OnOff
        public void setOnOff(ToolButtonType type, bool onOff)
        {
            switch (type)
            {
                case ToolButtonType.tbQuery:
                    this.btnQuery.Enabled = onOff;
                    break;
                case ToolButtonType.tbSave:
                    this.btnSave.Enabled = onOff;
                    break;
                case ToolButtonType.tbDelete:
                    this.btnDelete.Enabled = onOff;
                    break;
                case ToolButtonType.tbDownload:
                    this.btnDownload.Enabled = onOff;
                    break;
                case ToolButtonType.tbUpload:
                    this.btnUpload.Enabled = onOff;
                    break;
                case ToolButtonType.tbPrint:
                    this.btnPrint.Enabled = onOff;
                    break;
            }
        }

        // 조회클릭
        private void btnQuery_Click(object sender, EventArgs e)
        {
            if (ToolButtonClick != null)
            {
                ToolButtonClick(this, ToolButtonType.tbQuery);
            }
        }

        // 저장클릭
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ToolButtonClick != null)
            {
                ToolButtonClick(this, ToolButtonType.tbSave);
            }
        }

        // 삭제클릭
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (ToolButtonClick != null)
            {
                ToolButtonClick(this, ToolButtonType.tbDelete);
            }
        }

        // 다운로드클릭
        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (ToolButtonClick != null)
            {
                ToolButtonClick(this, ToolButtonType.tbDownload);
            }
        }

        // 업로드클릭
        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (ToolButtonClick != null)
            {
                ToolButtonClick(this, ToolButtonType.tbUpload);
            }
        }

        // 프린트클릭
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ToolButtonClick != null)
            {
                ToolButtonClick(this, ToolButtonType.tbPrint);
            }
        }

        // 종료
        private void btnQuit_Click(object sender, EventArgs e)
        {
            if (ToolButtonClick != null)
            {
                ToolButtonClick(this, ToolButtonType.tbQuit);
            }
        }

    }   // end of class

}   // end of namespace
