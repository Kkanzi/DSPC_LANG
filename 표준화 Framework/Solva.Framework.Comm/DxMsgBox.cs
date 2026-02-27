using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Solva.Framework.Comm
{
    public static class DxMsgBox
    {
        // 다국어 연결 팡숀 MultiLanguageInfo클래스가 Customer.Framework.Data 내부에있어서 
        // Customer.Framework.Data 프로젝트에 있는 폼에는 종속이 안됨.
        // 그래서 델리게이트만사용하고 의존성주입을 윈폼시작지점 Program.cs에서 처리하도록 함.
        public static Func<string, string> Translate { get; set; } = s => s;

        private static string T(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            try { return Translate?.Invoke(s) ?? s; }
            catch { return s; }
        }

        // ---------------------------
        // 기본 오버로드들
        // ---------------------------
        public static DialogResult Show(string text)
            => XtraMessageBox.Show(T(text));

        public static DialogResult Show(string text, string caption)
            => XtraMessageBox.Show(T(text), T(caption));

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
            => XtraMessageBox.Show(T(text), T(caption), buttons);

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
            => XtraMessageBox.Show(T(text), T(caption), buttons, icon);

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
            => XtraMessageBox.Show(T(text), T(caption), buttons, icon, defaultButton);

        public static DialogResult Show(IWin32Window owner, string text)
            => XtraMessageBox.Show(owner, T(text));

        public static DialogResult Show(IWin32Window owner, string text, string caption)
            => XtraMessageBox.Show(owner, T(text), T(caption));

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons)
            => XtraMessageBox.Show(owner, T(text), T(caption), buttons);

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
            => XtraMessageBox.Show(owner, T(text), T(caption), buttons, icon);

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
            => XtraMessageBox.Show(owner, T(text), T(caption), buttons, icon, defaultButton);

        // ---------------------------
        // MessageBoxOptions 포함 오버로드들
        // DevExpress 21.2.5는 MessageBoxOptions를 MessageBox처럼 완전 지원하지 않는 경우가 많아서
        // "시그니처 유지 + 내부 폴백"으로 처리
        // ---------------------------
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options)
            => XtraMessageBox.Show(T(text), T(caption), buttons, icon, defaultButton);

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options)
            => XtraMessageBox.Show(owner, T(text), T(caption), buttons, icon, defaultButton);

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, bool displayHelpButton)
            => XtraMessageBox.Show(T(text), T(caption), buttons, icon, defaultButton);

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, bool displayHelpButton)
            => XtraMessageBox.Show(owner, T(text), T(caption), buttons, icon, defaultButton);

        // ---------------------------
        // Help 관련 오버로드들 (시그니처만 유지)
        // "메시지 표시"는 XtraMessageBox로 하고, help 파라미터는 무시(폴백)한다.
        // ---------------------------
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon,
            MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath)
            => XtraMessageBox.Show(T(text), T(caption), buttons, icon, defaultButton);

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon,
            MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, HelpNavigator navigator)
            => XtraMessageBox.Show(T(text), T(caption), buttons, icon, defaultButton);

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon,
            MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, HelpNavigator navigator, object param)
            => XtraMessageBox.Show(T(text), T(caption), buttons, icon, defaultButton);

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon,
            MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath)
            => XtraMessageBox.Show(owner, T(text), T(caption), buttons, icon, defaultButton);

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon,
            MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, HelpNavigator navigator)
            => XtraMessageBox.Show(owner, T(text), T(caption), buttons, icon, defaultButton);

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon,
            MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, HelpNavigator navigator, object param)
            => XtraMessageBox.Show(owner, T(text), T(caption), buttons, icon, defaultButton);
    }
}