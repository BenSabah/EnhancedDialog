using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EnhancedDialog
{
    public static class MessageDialog
    {
        public static DialogResult Show(string text) { return Show(null, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }
        public static DialogResult Show(IWin32Window owner, string text) { return Show(owner, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }
        public static DialogResult Show(string text, string caption) { return Show(null, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }
        public static DialogResult Show(IWin32Window owner, string text, string caption) { return Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons) { return Show(null, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons) { return Show(owner, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) { return Show(null, text, caption, buttons, icon, MessageBoxDefaultButton.Button1); }
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) { return Show(owner, text, caption, buttons, icon, MessageBoxDefaultButton.Button1); }
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton) { return Show(null, text, caption, buttons, icon, defaultButton); }

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            using (var form = new DialogWindow(text ?? string.Empty, caption ?? string.Empty, buttons, defaultButton))
            {
                form.StartPosition = owner == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
                return form.ShowDialog(owner);
            }
        }

        private sealed class DialogWindow : Form
        {
            public DialogWindow(string message, string caption, MessageBoxButtons buttons, MessageBoxDefaultButton defaultButton)
            {
                Text = caption;
                ClientSize = new Size(380, 156);
                ShowIcon = false;
                ShowInTaskbar = false;
                MaximizeBox = false;
                MinimizeBox = false;

                var label = new Label { Text = message, Dock = DockStyle.Fill, Padding = new Padding(20) };
                var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(12) };
                var defs = GetButtonDefs(buttons);
                int defaultIdx = defaultButton == MessageBoxDefaultButton.Button2 ? 1 : (defaultButton == MessageBoxDefaultButton.Button3 ? 2 : 0);
                if (defaultIdx >= defs.Length) defaultIdx = defs.Length - 1;

                for (int i = defs.Length - 1; i >= 0; i--)
                {
                    var btn = new Button { Text = defs[i].Key, DialogResult = defs[i].Value, Width = 86, Height = 32 };
                    footer.Controls.Add(btn);
                    if (i == defaultIdx) AcceptButton = btn;
                    if (defs[i].Value == DialogResult.Cancel) CancelButton = btn;
                }

                if (buttons == MessageBoxButtons.YesNo || buttons == MessageBoxButtons.AbortRetryIgnore)
                    ControlBox = false;

                Controls.Add(label);
                Controls.Add(footer);
            }

            private static KeyValuePair<string, DialogResult>[] GetButtonDefs(MessageBoxButtons buttons)
            {
                switch (buttons)
                {
                    case MessageBoxButtons.OKCancel: return new[] { new KeyValuePair<string, DialogResult>("OK", DialogResult.OK), new KeyValuePair<string, DialogResult>("Cancel", DialogResult.Cancel) };
                    case MessageBoxButtons.YesNo: return new[] { new KeyValuePair<string, DialogResult>("&Yes", DialogResult.Yes), new KeyValuePair<string, DialogResult>("&No", DialogResult.No) };
                    case MessageBoxButtons.YesNoCancel: return new[] { new KeyValuePair<string, DialogResult>("&Yes", DialogResult.Yes), new KeyValuePair<string, DialogResult>("&No", DialogResult.No), new KeyValuePair<string, DialogResult>("Cancel", DialogResult.Cancel) };
                    case MessageBoxButtons.RetryCancel: return new[] { new KeyValuePair<string, DialogResult>("&Retry", DialogResult.Retry), new KeyValuePair<string, DialogResult>("Cancel", DialogResult.Cancel) };
                    case MessageBoxButtons.AbortRetryIgnore: return new[] { new KeyValuePair<string, DialogResult>("&Abort", DialogResult.Abort), new KeyValuePair<string, DialogResult>("&Retry", DialogResult.Retry), new KeyValuePair<string, DialogResult>("&Ignore", DialogResult.Ignore) };
                    default: return new[] { new KeyValuePair<string, DialogResult>("OK", DialogResult.OK) };
                }
            }
        }
    }
}