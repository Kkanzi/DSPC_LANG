using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Customer.Framework.Data
{
    public partial class BaseFormPop : Form
    {
        public BaseFormPop()
        {
            InitializeComponent();

            // 언어/명칭 설정
            this.Shown += delegate (object sender, EventArgs e)
            {
                SetLanguage(this);
            };
        }

        #region 다국어
        /// <summary>
        /// 전달받은 객체를 포함한 하위 객체 중 Text/Caption 지정되는 모든 객체리스트를 반환
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private static List<object> getControls(object item)
        {
            if (item == null) return null;

            List<object> itemList = new List<object>();
            itemList.Add(item);

            if (item is TabControl)
            {
                foreach (TabPage child in (item as TabControl).TabPages)
                {
                    itemList.Add(child);
                    itemList.AddRange(getControls(child));
                }
            }
            else if (item is DevExpress.XtraTab.XtraTabControl)
            {
                foreach (DevExpress.XtraTab.XtraTabPage child in (item as DevExpress.XtraTab.XtraTabControl).TabPages)
                {
                    itemList.Add(child);
                    itemList.AddRange(getControls(child));
                }
            }
            else if (item is TreeView)
            {
                foreach (TreeNode tn in (item as TreeView).Nodes)
                {
                    itemList.Add(tn);
                    itemList.AddRange(getControls(tn));
                }
            }
            else if (item is GridControl)
            {
                if ((item as GridControl).MainView is DevExpress.XtraGrid.Views.BandedGrid.BandedGridView)
                {
                    foreach (DevExpress.XtraGrid.Views.BandedGrid.GridBand child in ((item as GridControl).MainView as DevExpress.XtraGrid.Views.BandedGrid.BandedGridView).Bands)
                    {
                        //itemList.Add(child);
                        itemList.AddRange(getControls(child));
                    }
                }
                else if ((item as GridControl).MainView is GridView)
                {
                    itemList.AddRange(((item as GridControl).MainView as GridView).Columns.Cast<object>());
                }
            }
            else if (item is DevExpress.XtraGrid.Views.BandedGrid.GridBand)
            {
                itemList.AddRange((item as DevExpress.XtraGrid.Views.BandedGrid.GridBand).Columns.Cast<object>());
                foreach (DevExpress.XtraGrid.Views.BandedGrid.GridBand child in (item as DevExpress.XtraGrid.Views.BandedGrid.GridBand).Children)
                {
                    //itemList.Add(child);
                    itemList.AddRange(getControls(child));
                }
            }
            else if (item is Control)
            {
                foreach (Control child in (item as Control).Controls)
                {
                    //itemList.Add(child);
                    itemList.AddRange(getControls(child));
                }
            }

            return itemList;
        }

        /// <summary>
        /// 전달 받은 객체의 Text/Caption 값을 언어사전의 문자값으로 치환한다.
        /// </summary>
        /// <param name="control"></param>
        private void setLanguage(object control)
        {
            if ((control is DevExpress.XtraEditors.LabelControl)
                    || (control is DevExpress.XtraEditors.CheckEdit)
                    || (control is DevExpress.XtraTab.XtraTabPage)
                    || (control is DevExpress.XtraEditors.GroupControl)
                    || (control is DevExpress.XtraEditors.TextEdit)
                    || (control is DevExpress.XtraEditors.TextBoxMaskBox)
                    || (control is DevExpress.XtraEditors.SimpleButton)
                    || (control is GroupBox)
                    || (control is CheckBox)
                    || (control is Label)
                    || (control is Panel)
                    || (control is Button)
                    )
            {
                (control as Control).Text = MultiLanguageInfo.Info.GetTranslatedWord((control as Control).Text);
            }
            else if (control is DevExpress.XtraGrid.Views.BandedGrid.GridBand)
            {
                (control as DevExpress.XtraGrid.Views.BandedGrid.GridBand).Caption = MultiLanguageInfo.Info.GetTranslatedWord((control as DevExpress.XtraGrid.Views.BandedGrid.GridBand).Caption);
            }
            else if (control is GridColumn)
            {
                if (string.IsNullOrEmpty((control as GridColumn).Caption))
                {
                    (control as GridColumn).Caption = MultiLanguageInfo.Info.GetTranslatedWord((control as GridColumn).FieldName);
                }
                else
                {
                    (control as GridColumn).Caption = MultiLanguageInfo.Info.GetTranslatedWord((control as GridColumn).Caption);
                }
            }
            else if (control is TreeNode)
            {
                (control as TreeNode).Text = MultiLanguageInfo.Info.GetTranslatedWord((control as TreeNode).Text);
            }
        }


        /// <summary>
        /// 전달받은 객체를 포함한 하위 객체의 Text/Caption 값을 모두 언어사전의 문자값으로 치환한다.
        /// </summary>
        /// <param name="control"></param>
        public static void SetLanguageStatic(object control)
        {
            (new BaseFormPop()).SetLanguage(control);
        }
        /// <summary>
        /// 전달받은 객체를 포함한 하위 객체의 Text/Caption 값을 모두 언어사전의 문자값으로 치환한다.
        /// </summary>
        /// <param name="control"></param>
        public virtual void SetLanguage(object control)
        {
            foreach (object child in getControls(control))
            {
                setLanguage(child);
            }
        }

        #endregion
    }
}
