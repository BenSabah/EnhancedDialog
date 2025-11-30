using System.Drawing;
using System.Windows.Forms;

namespace EnhancedDialog
{
    public static class MessageDialog
    {
        public static DialogResult Show(string text)
        {
            return Show(null, text, string.Empty);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption)
        {
            using (var form = new Form())
            {
                form.Text = caption ?? string.Empty;
                form.ClientSize = new Size(360, 140);
                form.StartPosition = owner == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
                var label = new Label { Text = text ?? string.Empty, Dock = DockStyle.Fill, Padding = new Padding(16) };
                var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Dock = DockStyle.Bottom, Height = 34 };
                form.Controls.Add(label);
                form.Controls.Add(ok);
                form.AcceptButton = ok;
                return form.ShowDialog(owner);
            }
        }
    }
}