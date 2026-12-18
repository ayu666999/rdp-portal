using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace RDP_Portal {
    /**
     * Editable ComboBox that masks the typed text in the edit box (password style),
     * while dropdown items are rendered by their own ToString().
     */
    public class PasswordComboBox : ComboBox {
        private const int EM_SETPASSWORDCHAR = 0x00CC;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT {
            public int Left, Top, Right, Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct COMBOBOXINFO {
            public int cbSize;
            public RECT rcItem;
            public RECT rcButton;
            public int stateButton;
            public IntPtr hwndCombo;
            public IntPtr hwndItem;
            public IntPtr hwndList;
        }

        [DllImport("user32.dll")]
        private static extern bool GetComboBoxInfo(IntPtr hwnd, ref COMBOBOXINFO pcbi);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            ApplyPasswordChar();
        }

        protected override void OnFontChanged(EventArgs e) {
            base.OnFontChanged(e);
            ApplyPasswordChar();
        }

        protected override void OnEnabledChanged(EventArgs e) {
            base.OnEnabledChanged(e);
            ApplyPasswordChar();
        }

        public void ApplyPasswordChar() {
            if (!IsHandleCreated) {
                return;
            }

            var info = new COMBOBOXINFO {
                cbSize = Marshal.SizeOf(typeof(COMBOBOXINFO)),
            };

            if (GetComboBoxInfo(Handle, ref info) && info.hwndItem != IntPtr.Zero) {
                SendMessage(info.hwndItem, EM_SETPASSWORDCHAR, (IntPtr)(int)'●', IntPtr.Zero);
            }
        }
    }
}
