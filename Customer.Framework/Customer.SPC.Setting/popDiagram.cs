using System;
using System.Data;
using System.Windows.Forms;
using Solva.Framework.DB;
using Customer.Framework.Data;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
using System.Threading.Tasks;

namespace Customer.SPC.Setting
{
    // 이상조치 등록 팝업 (WebView2 버전)
    public partial class popDiagram : Form
    {
        ControlDiagram controldiagram = new ControlDiagram();

        private string strFactoryName = string.Empty;

        // 생성자
        public popDiagram()
        {
            InitializeComponent();

            // WebView2 초기화 먼저!
            _ = InitializeWebView2Async();

            LoadFactoryName();

            this.Text = MultiLanguageInfo.Info.GetTranslatedWord(this.Text);
        }

        private async Task InitializeWebView2Async()
        {
            try
            {
                // Core 초기화(한 번만)
                if (webView2.CoreWebView2 == null)
                {
                    // (선택) 사용자 데이터 폴더 지정하고 싶으면 아래처럼
                    // webView2.CreationProperties = new CoreWebView2CreationProperties
                    // {
                    //     UserDataFolder = Path.Combine(Application.StartupPath, "WebView2Cache")
                    // };
                    await webView2.EnsureCoreWebView2Async(null);
                }

                // 배경 흰색(투명 픽셀 보정용)
                webView2.DefaultBackgroundColor = Color.White;
            }
            catch (Exception ex)
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("WebView2 초기화 실패: ") + ex.Message);
            }
        }

        private void LoadFactoryName()
        {
            DataTable dtFactory = Query.Instance.GetFactory();
            if (dtFactory != null && dtFactory.Rows.Count > 0)
            {
                strFactoryName = dtFactory.Rows[0]["FACT_NAME"].ToString();
            }
        }

        // 메시지가 써진 임시 BMP 생성 후 file:/// 로 네비게이트
        private string CreateNoImageWithText(string StrMessage, float x, float y)
        {
            // 리소스 이미지를 Bitmap으로 복사
            using (Bitmap src = new Bitmap(global::Customer.SPC.Setting.Properties.Resource1.no_image))
            {
                Bitmap img = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(img))
                {
                    g.Clear(Color.White);
                    g.DrawImage(src, 0, 0, src.Width, src.Height);

                    using (SolidBrush brush = new SolidBrush(Color.Black))
                    using (Font font = new Font("맑은 고딕", 11.25F, FontStyle.Bold))
                    {
                        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                        g.DrawString(StrMessage ?? string.Empty, font, brush, x, y);
                    }
                }

                string tmpFilePath = Path.Combine(Application.StartupPath, "tmpImage_popDiagram.bmp");
                TryDelete(tmpFilePath);
                img.Save(tmpFilePath, ImageFormat.Bmp);
                img.Dispose();
                return tmpFilePath;
            }
        }

        private void TryDelete(string file)
        {
            try { if (File.Exists(file)) File.Delete(file); } catch { /* ignore */ }
        }

        // UI 스레드에서 안전하게 Navigate
        private async Task NavigateFileAsync(string localPath)
        {
            if (string.IsNullOrWhiteSpace(localPath) || !File.Exists(localPath))
                throw new FileNotFoundException(MultiLanguageInfo.Info.GetTranslatedWord("파일을 찾을 수 없습니다."), localPath);

            if (webView2.InvokeRequired)
            {
                await (Task)webView2.Invoke(new Func<System.Threading.Tasks.Task>(() => NavigateFileAsync(localPath)));
                return;
            }

            await InitializeWebView2Async(); // Core 보장

        
            string uri = new Uri(localPath).AbsoluteUri;
            webView2.CoreWebView2.Navigate(uri);
        }

        private async System.Threading.Tasks.Task ShowNoImageAsync(string message, float x = 10, float y = 10)
        {
            string tmp = CreateNoImageWithText(message, x, y);
            await NavigateFileAsync(tmp);
        }

        public async void ShowDiagram(string strServerLocation, string strFileName, string strUserId, string strPassword)
        {
            try
            {
                string strLocalFilePath = controldiagram.DownloadDiagram(strServerLocation, strFileName, strUserId, strPassword);

                if (string.IsNullOrEmpty(strFileName) || !System.IO.File.Exists(strLocalFilePath))
                {
                    await ShowNoImageAsync(strFactoryName);
                }
                else
                {
                    await NavigateFileAsync(strLocalFilePath);
                }
            }
            catch (Exception ex)
            {
                await ShowNoImageAsync(strFactoryName);
                MessageBox.Show(ex.ToString());
            }
        }

        private void popDiagram_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 특별히 해줄 건 없음. 임시파일 정리 정도만 필요하면 추가.
            // TryDelete(Path.Combine(Application.StartupPath, "tmpImage_popDiagram.bmp"));
        }
    }   // end of class

}   // end of namespace
