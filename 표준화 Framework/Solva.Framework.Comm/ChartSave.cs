using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraCharts;

namespace Solva.Framework.Comm
{
    public class ChartSave
    {
        // 차트를 ClipBoard에 저장
        public static void saveToClipBoard(ChartControl devChart)
        {
            using (Stream ms = new MemoryStream())
            {
                try
                {
                    devChart.ExportToImage(ms, System.Drawing.Imaging.ImageFormat.Png);
                    ms.Seek(0, SeekOrigin.Begin);
                    Bitmap bm = new Bitmap(ms);
                    Clipboard.SetImage(bm);
                }
                catch
                {
                }
            }
        }

        // 차트를 파일로 저장
        public static void saveToFile(ChartControl devChart, string fileName)
        {
            using (FileStream fs = new FileStream(fileName, FileMode.Create))
            {
                devChart.ExportToImage(fs, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

    }   // end of class

}   // end of namespace
