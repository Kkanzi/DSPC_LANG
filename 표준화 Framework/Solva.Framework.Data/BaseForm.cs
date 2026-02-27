using System.Windows.Forms;
using System.Collections.Generic;
using System;
using DevExpress.XtraGrid.Views.Grid;
using System.ComponentModel;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Solva.Framework.DB;
using System.Linq;
using Customer.Framework.Data;

namespace Solva.Framework.Data
{
    public partial class BaseForm : Form, IToolBar
    {
        // 메인폼에 대한 인터페이스 
        public IMainForm MainForm = null;

        // DB Helper 클래스
        public MsSqlHelper DbHelper = null;

        // 메뉴정보 클래스
        public MenuData MenuData = null;

        public delegate void MyEventHandler();

        public MyEventHandler showWaitForm;
        public MyEventHandler closeWiatForm;

        public string SetForcedButton = "__FORCED_BUTTON__";

        public bool EditableMenu = true;

        //SetColorReadOnlyColumn = true 설정하면 그리드에서 읽기 컬럼은 색칼 회색으로 표시
        public bool SetColorReadOnlyColumn = false;

        // 생성자
        public BaseForm()
        {
            this.KeyPreview = true;
            InitializeComponent();

            // 컨텍스트 메뉴추가
            createMenuStrip();

            // 언어/명칭 설정
            this.Shown += delegate (object sender, EventArgs e)
            {
                SetLanguage(this);
            };
        }

        #region 툴바버튼 인터페이스 구현

        public virtual void doQuery()
        {
        }

        public virtual void doSave()
        {
        }

        public virtual void doDelete()
        {
        }

        public virtual void doDownload()
        {
        }

        public virtual void doUpload()
        {
        }

        public virtual void doPrint()
        {
        }

        #endregion

        #region 그리드 이벤트

        // 그리드 초기화
        public virtual void InitGrid(DevExpress.XtraGrid.GridControl xGrid, string cud_char, bool _SetColorReadOnlyColumn = false)
        {
            xGrid.Enter += new EventHandler(xGrid_Enter);
            XGridRowInfo xRowInfo = new XGridRowInfo(xGrid, _SetColorReadOnlyColumn);
            ListOfxGridRowInfoObjects.Add(xRowInfo);


            SetColorReadOnlyColumn = _SetColorReadOnlyColumn;


            GridView gView = xGrid.MainView as GridView;
            gView.ShowingEditor += new CancelEventHandler(gView_ShowingEditor);
            gView.RowCellStyle += new RowCellStyleEventHandler(xRowInfo._View_RowCellStyle);
            gView.Click += new EventHandler(gView_Click);
            gView.DoubleClick += new EventHandler(gView_DoubleClick);
            xGrid.EditorKeyDown += new KeyEventHandler(DevGrid_EditorKeyDown);
            gView.CellValueChanging += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(gView_CellValueChanging);
            gView.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(gView_CustomColumnDisplayText);

            // EditFilter 보이게
            gView.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Default;

            // 그룹판넬 안보이고, 필터 row 보이게, 포커스셀 색상
            gView.OptionsView.ShowGroupPanel = false;
            gView.OptionsView.ShowAutoFilterRow = true;
            gView.Appearance.FocusedCell.BackColor = System.Drawing.Color.Lavender;
            gView.RowHeight = 25;

            // 그리드폰트
            System.Drawing.Font gridFont9 = new System.Drawing.Font("맑은 고딕", 9F);
            System.Drawing.Font gridFont8 = new System.Drawing.Font("맑은 고딕", 8F);
            gView.Appearance.ColumnFilterButton.Font = gridFont9;
            gView.Appearance.ColumnFilterButton.Options.UseFont = true;
            gView.Appearance.ColumnFilterButtonActive.Font = gridFont9;
            gView.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            gView.Appearance.FilterPanel.Font = gridFont8;
            gView.Appearance.FilterPanel.Options.UseFont = true;

            gView.Appearance.HeaderPanel.Font = gridFont9;
            gView.Appearance.HeaderPanel.Options.UseFont = true;
            gView.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            foreach (GridColumn col in gView.Columns)
            {
                // 셀폰트
                col.AppearanceCell.Font = gridFont9;
                col.AppearanceCell.Options.UseFont = true;

                if (col.ColumnEdit.EditorTypeName == "ButtonEdit")
                {
                    RepositoryItemButtonEdit btnEdit = new RepositoryItemButtonEdit();
                    btnEdit = (RepositoryItemButtonEdit)(col.ColumnEdit);
                    btnEdit.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(DevGrid_ButtonEdit_Click);
                }

                if(SetColorReadOnlyColumn)
                {
                    if(col.OptionsColumn.AllowEdit == false)
                    {
                        col.AppearanceCell.BackColor = System.Drawing.Color.LightGray;
                        col.AppearanceCell.Options.UseBackColor = true;
                    }
                }
            }

            XGridUtils.SetDevGridCrud(ListOfxGridRowInfoObjects, xGrid.Name, cud_char);
        }

        // 그리드 활성화
        public virtual void xGrid_Enter(object sender, EventArgs e)
        {
            DevExpress.XtraGrid.GridControl xGrid = ((DevExpress.XtraGrid.GridControl)(sender));
            xGrid.ContextMenuStrip = rMnu;
        }

        // crud에 따라 에디팅 설정 변경처리
        public virtual void gView_ShowingEditor(object sender, CancelEventArgs e)
        {
            string Cud_Char = string.Empty;
            GridView gView = (GridView)sender;
            string sCud_Char = gView.GetFocusedRowCellValue("CUD_CHAR").ToString();
            if (sCud_Char == "")
                sCud_Char = " ";

            string filedName = "";

            try
            {
                filedName = gView.FocusedColumn.FieldName;
            }
            catch(Exception ex)
            {

            }

            if ("CU".IndexOf(sCud_Char) >= 0)
            {
                e.Cancel = false;
            }
            else if (!string.IsNullOrEmpty(filedName) && filedName.Contains(SetForcedButton)) //컬럼 필드 네임에 이렇게 집어 넣은 건 Edit Mode 아니어도 바로 버튼클릭 되도록 추가
            {
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
            }
        }

        // crud에 따라 에디팅 설정 변경처리
        public virtual void gView_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            
        }

        public virtual void gView_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {

        }

        // 클릭
        public virtual void gView_Click(object sender, EventArgs e)
        {
            // DevGridView Click
        }

        // 더블클릭
        public virtual void gView_DoubleClick(object sender, EventArgs e)
        {
            // DevGridView DoubleClick
        }

        // DevExpressGrid KeyDown Events
        public void DevGrid_EditorKeyDown(object sender, KeyEventArgs e)
        {
            GridView gView = ((GridControl)(sender)).MainView as GridView;
            GridColumn Col = gView.FocusedColumn;

            switch (e.KeyCode)
            {
                case Keys.F1:
                    if (Col != null)
                        gView_ButtonEditedF1(gView, gView.FocusedRowHandle, gView.FocusedColumn);
                    break;
                case Keys.Up:
                case Keys.Down:
                case Keys.Left:
                case Keys.Right:
                case Keys.Enter:
                case Keys.Tab:
                    if (Col != null)
                        gView_ButtonEditEntered(gView, gView.FocusedRowHandle, gView.FocusedColumn, e.KeyCode);
                    break;
            }
        }

        public virtual void gView_ButtonEditedF1(GridView gView, int FocusedRow, GridColumn col)
        {
        }

        public virtual void gView_ButtonEditEntered(GridView gView, int FocusedRow, GridColumn col, System.Windows.Forms.Keys pKey)
        {
        }

        public virtual void DevGrid_ButtonEdit_Click(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            DevExpress.XtraEditors.ButtonEdit btnEdit = (DevExpress.XtraEditors.ButtonEdit)(sender);
            if (btnEdit.Parent is DevExpress.XtraGrid.GridControl)
            {
                GridControl gList = btnEdit.Parent as GridControl;
                GridView gView = gList.MainView as GridView;
                GridColumn Col = gView.FocusedColumn;
                if (Col != null)
                    gView_ButtonEditedF1(gView, gView.FocusedRowHandle, gView.FocusedColumn);
            }
        }
        #endregion

        #region 컨텍스트메뉴 선언

        // XtraGrid에서 사용하는 컨텍스트 메뉴
        ContextMenuStrip rMnu = new ContextMenuStrip();
        public ToolStripMenuItem mnuCopy = new ToolStripMenuItem("Copy");
        public ToolStripMenuItem mnuCut = new ToolStripMenuItem("Cut");
        public ToolStripMenuItem mnuPaste = new ToolStripMenuItem("Paste");
        public ToolStripMenuItem mnuInsertRow = new ToolStripMenuItem("Insert Row");
        public ToolStripMenuItem mnuEditRow = new ToolStripMenuItem("Edit Row");
        public ToolStripMenuItem mnuDelRow = new ToolStripMenuItem("Delete");
        public ToolStripMenuItem mnuAddRow = new ToolStripMenuItem("New Row");
        public ToolStripMenuItem mnuInsertRows = new ToolStripMenuItem("Insert Rows");
        public ToolStripMenuItem mnuAddRows = new ToolStripMenuItem("New Rows");
        public ToolStripMenuItem mnuCancelRow = new ToolStripMenuItem("Cancel");
        public ToolStripMenuItem mnuGridInfoSave = new ToolStripMenuItem("Save");
        public ToolStripMenuItem mnuGridInfoInit = new ToolStripMenuItem("Initialize");

        // XtraGrid의 한 행에 대한 자료구조
        public List<XGridRowInfo> ListOfxGridRowInfoObjects = new List<XGridRowInfo>();

        // Focusing Controle을 돌려줌.
        // 현재 사용중인 컨트롤에 대한 정보를 캐내기 위해 사용
        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Winapi)]
        internal static extern IntPtr GetFocus();
        protected Control GetFocusControl()
        {
            Control focusControl = null;
            IntPtr focusHandle = GetFocus();
            if (focusHandle != IntPtr.Zero) // returns null if handle is not to a .NET control 
                focusControl = Control.FromHandle(focusHandle);
            return focusControl;
        }

        #endregion

        #region 컨텍스트메뉴 메서드

        // 컨텍스트 메뉴 추가
        //private void createMenuStrip()
        //{
        //    cMenuAdd(new ToolStripItem[] { mnuCopy, mnuCut, mnuPaste, mnuAddRow, mnuInsertRow, mnuEditRow, mnuDelRow, mnuAddRows, mnuInsertRows, mnuCancelRow, mnuGridInfoSave, mnuGridInfoInit });
        //}

        //삭제기능 삭제
        private void createMenuStrip()
        {
            cMenuAdd(new ToolStripItem[] { mnuCopy, mnuPaste, mnuAddRow, mnuInsertRow, mnuEditRow, mnuAddRows, mnuInsertRows, mnuCancelRow, mnuGridInfoSave, mnuGridInfoInit });
        }

        public void clearContextMenu()
        {
            for (int i = 0; i < rMnu.Items.Count; i++)
            {
                switch (rMnu.Items[i].ToString())
                {
                    case "Copy":
                        mnuCopy.Click -= new EventHandler(mnuCopy_Click);
                        break;
                    case "Cut":
                        mnuCut.Click -= new EventHandler(mnuCut_Click);
                        break;
                    case "Paste":
                        mnuPaste.Click -= new EventHandler(mnuPaste_Click);
                        break;
                    case "Delete":
                        mnuDelRow.Click -= new EventHandler(mnuDelRow_Click);
                        break;
                    case "Edit Row":
                        mnuEditRow.Click -= new EventHandler(mnuEditRow_Click);
                        break;
                    case "New Row":
                        mnuAddRow.Click -= new EventHandler(mnuAddRow_Click);
                        break;
                    case "New Rows":
                        mnuAddRows.Click -= new EventHandler(mnuAddRows_Click);
                        break;
                    case "Insert Row":
                        mnuInsertRow.Click -= new EventHandler(mnuInsertRow_Click);
                        break;
                    case "Insert Rows":
                        mnuInsertRows.Click -= new EventHandler(mnuInsertRows_Click);
                        break;
                    case "Cancel":
                        mnuCancelRow.Click -= new EventHandler(mnuCancelRow_Click);
                        break;
                    case "Save":
                        mnuGridInfoSave.Click -= new EventHandler(mnuGridInfoSave_Click);
                        break;
                    case "Initialize":
                        mnuGridInfoInit.Click -= new EventHandler(mnuGridInfoInit_Click);
                        break;
                }
            }
            rMnu.Items.Clear();
        }

        public virtual void cMenuAdd(ToolStripItem[] mnuItem)
        {
            clearContextMenu();
            rMnu.Items.AddRange(mnuItem);

            foreach (ToolStripMenuItem t in mnuItem)
            {
                switch (t.ToString())
                {

                    case "Copy":
                        mnuCopy.Click += new EventHandler(mnuCopy_Click);
                        break;
                    case "Cut":
                        mnuCut.Click += new EventHandler(mnuCut_Click);
                        break;
                    case "Paste":
                        mnuPaste.Click += new EventHandler(mnuPaste_Click);
                        break;
                    case "Delete":
                        mnuDelRow.Click += new EventHandler(mnuDelRow_Click);
                        break;
                    case "Edit Row":
                        mnuEditRow.Click += new EventHandler(mnuEditRow_Click);
                        break;
                    case "New Row":
                        mnuAddRow.Click += new EventHandler(mnuAddRow_Click);
                        break;
                    case "New Rows":
                        mnuAddRows.Click += new EventHandler(mnuAddRows_Click);
                        break;
                    case "Insert Row":
                        mnuInsertRow.Click += new EventHandler(mnuInsertRow_Click);
                        break;
                    case "Insert Rows":
                        mnuInsertRows.Click += new EventHandler(mnuInsertRows_Click);
                        break;
                    case "Cancel":
                        mnuCancelRow.Click += new EventHandler(mnuCancelRow_Click);
                        break;
                    case "Save":
                        mnuGridInfoSave.Click += new EventHandler(mnuGridInfoSave_Click);
                        break;
                    case "Initialize":
                        mnuGridInfoInit.Click += new EventHandler(mnuGridInfoInit_Click);
                        break;
                }
            }
        }

        public virtual void cMenuAddEdit()
        {
            clearContextMenu();
            rMnu.Items.Add(mnuEditRow);
            mnuEditRow.Click += new EventHandler(mnuEditRow_Click);
        }

        public virtual void cMenuDelete()
        {
            clearContextMenu();
            rMnu.Items.Add(mnuDelRow);
            mnuDelRow.Click += new EventHandler(mnuDelRow_Click);
        }

        // ContextMenuStrip의 필요에 따른 disable
        public virtual void cMenuStripDisble(int[] mnu)
        {
            for (int i = 0; i < rMnu.Items.Count; i++)
            {
                rMnu.Items[0].Enabled = true;
            }

            for (int iMnu = 0; iMnu < mnu.Length; iMnu++)
            {
                rMnu.Items[mnu[iMnu]].Enabled = false;
            }
        }

        // ContextMenuStrip의 필요에 따른 enable
        public virtual void cMenuStripEnable(int[] mnu)
        {
            for (int i = 0; i < rMnu.Items.Count; i++)
            {
                rMnu.Items[0].Enabled = false;
            }

            for (int iMnu = 0; iMnu < mnu.Length; iMnu++)
            {
                rMnu.Items[mnu[iMnu]].Enabled = true;
            }

            rMnu.Update();
            rMnu.Refresh();
        }

        // 마지막 ROW 추가
        public virtual void mnuAddRow_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                XGridUtils.DevGrid_AddRow(xGrid, 1, XGridUtils.GetDevGridxGridRowInfo(ListOfxGridRowInfoObjects, xGrid.Name));
            }
        }

        // 마지막Row에 여러 줄 추가
        public virtual void mnuAddRows_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();

            string RowCnt = Interaction.InputBox("Add Rows ? ", "Add Rows", "1", 300, 200);
            if (RowCnt == "") return;
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                XGridUtils.DevGrid_AddRow(xGrid, int.Parse(RowCnt), XGridUtils.GetDevGridxGridRowInfo(ListOfxGridRowInfoObjects, xGrid.Name));
            }
        }

        // Row에 Insert
        public virtual void mnuInsertRow_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                XGridUtils.DevGrid_InsertRow(xGrid, XGridUtils.GetDevGridxGridRowInfo(ListOfxGridRowInfoObjects, xGrid.Name));
            }
        }

        // Row에  Insert Rows
        public virtual void mnuInsertRows_Click(object sender, EventArgs e)
        {
            string RowCnt = Interaction.InputBox("Insert Rows ? ", "Insert Rows", "1", 300, 200);
            if (RowCnt == "") return;

            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                XGridUtils.DevGrid_InsertRow(xGrid, int.Parse(RowCnt), XGridUtils.GetDevGridxGridRowInfo(ListOfxGridRowInfoObjects, xGrid.Name));
            }
        }

        // 편집모드로 변경
        public virtual void mnuEditRow_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                GridView gView = (GridView)(xGrid.MainView);

                XGridUtils.DevGrid_EditRow(gView, XGridUtils.GetDevGridxGridRowInfo(ListOfxGridRowInfoObjects, xGrid.Name));
            }
        }

        // 취소처리
        public virtual void mnuCancelRow_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                GridView gView = xGrid.MainView as GridView;

                XGridUtils.DevGrid_CancelRow(gView, XGridUtils.GetDevGridxGridRowInfo(ListOfxGridRowInfoObjects, xGrid.Name));
            }
        }

        // 행 삭제
        public virtual void mnuDelRow_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                GridView gView = (GridView)(xGrid.MainView);

                XGridUtils.DevGrid_DeleteRow(gView, XGridUtils.GetDevGridxGridRowInfo(ListOfxGridRowInfoObjects, xGrid.Name));
            }
        }

        // 선택된 행 복사
        public virtual void mnuCopy_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                GridView gView = (GridView)(xGrid.MainView);

                XGridUtils.DevGrid_Copy(gView);
            }
        }

        // 선택된 행 복사후 잘라내기
        public virtual void mnuCut_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                GridView gView = (GridView)(xGrid.MainView);

                XGridUtils.DevGrid_Cut(gView, XGridUtils.GetDevGridxGridRowInfo(ListOfxGridRowInfoObjects, xGrid.Name));
            }
        }

        // 복사한 행 붙여넣기
        public virtual void mnuPaste_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                GridView gView = (GridView)(xGrid.MainView);

                XGridUtils.DevGrid_Paste(gView, XGridUtils.GetDevGridxGridRowInfo(ListOfxGridRowInfoObjects, xGrid.Name));
            }
        }

        // 그리드 정보 저장
        public virtual void mnuGridInfoSave_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                GridView gView = (GridView)(xGrid.MainView);

                XGridUtils.DevGrid_SaveLayOutView(this.Name, gView);
            }
        }

        // 그리드 정보 초기화
        public virtual void mnuGridInfoInit_Click(object sender, EventArgs e)
        {
            Control control = GetFocusControl();
            if (control is GridControl)
            {
                GridControl xGrid = ((GridControl)(control));
                GridView gView = (GridView)(xGrid.MainView);

                XGridUtils.DevGrid_InitLayOutView(this.Name, gView);
            }
        }

        #endregion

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
            (new BaseForm()).SetLanguage(control);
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

    }   // end of class

}   // end of namespace
