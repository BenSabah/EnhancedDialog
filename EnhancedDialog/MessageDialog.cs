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
            Screen screen = owner != null ? Screen.FromHandle(owner.Handle) : Screen.FromPoint(Cursor.Position);
            using (var form = new DialogWindow(text ?? string.Empty, caption ?? string.Empty, buttons, icon, defaultButton))
            {
                if (owner == null)
                {
                    var work = screen.WorkingArea;
                    form.StartPosition = FormStartPosition.Manual;
                    form.Location = new Point(work.Left + (work.Width - form.Width) / 2, work.Top + (work.Height - form.Height) / 2);
                }
                else
                {
                    form.StartPosition = FormStartPosition.CenterParent;
                }
                return form.ShowDialog(owner);
            }
        }

        private sealed class DialogWindow : Form
        {
            private Bitmap _iconBitmap;

            public DialogWindow(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
            {
                Text = caption;
                BackColor = Color.White;
                ClientSize = new Size(380, 156);
                ShowIcon = false;
                ShowInTaskbar = false;
                MaximizeBox = false;
                MinimizeBox = false;

                var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
                var label = new Label { Text = message, Dock = DockStyle.Fill };
                content.Controls.Add(label);

                Icon sysIcon = GetSystemIcon(icon);
                if (sysIcon != null)
                {
                    _iconBitmap = sysIcon.ToBitmap();
                    var pic = new PictureBox { Image = _iconBitmap, Size = new Size(32, 32), SizeMode = PictureBoxSizeMode.Zoom };
                    var host = new Panel { Dock = DockStyle.Left, Width = 46 };
                    host.Controls.Add(pic);
                    content.Controls.Add(host);
                }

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

                Controls.Add(content);
                Controls.Add(footer);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing && _iconBitmap != null) { _iconBitmap.Dispose(); _iconBitmap = null; }
                base.Dispose(disposing);
            }

            private static Icon GetSystemIcon(MessageBoxIcon icon)
            {
                switch (icon)
                {
                    case MessageBoxIcon.Information: return SystemIcons.Information;
                    case MessageBoxIcon.Warning: return SystemIcons.Warning;
                    case MessageBoxIcon.Error: return SystemIcons.Error;
                    case MessageBoxIcon.Question: return SystemIcons.Question;
                    default: return null;
                }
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