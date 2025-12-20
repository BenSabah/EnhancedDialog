using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace EnhancedDialog
{
    /// <summary>
    /// Displays a resizable, multi-monitor aware WinForms message dialog supporting
    /// plain text, RTF content, clickable links, localization, and clipboard copy.
    /// </summary>
    public static class MessageDialog
    {
        private static readonly Font FallbackFont = SystemFonts.MessageBoxFont;
        private static double _maxWidthFraction = 0.7;
        private static double _maxHeightFraction = 0.9;
        private static Font _defaultFont = FallbackFont;

        /// <summary>
        /// Gets or sets the maximum initial dialog width as a fraction of the active screen's working area (clamped to 0.2–1.0).
        /// </summary>
        public static double MaxWidthFraction
        {
            get { return _maxWidthFraction; }
            set { _maxWidthFraction = Clamp(value); }
        }

        /// <summary>
        /// Gets or sets the maximum initial dialog height as a fraction of the active screen's working area (clamped to 0.2–1.0).
        /// </summary>
        public static double MaxHeightFraction
        {
            get { return _maxHeightFraction; }
            set { _maxHeightFraction = Clamp(value); }
        }

        /// <summary>
        /// Gets or sets the default font used by dialogs. Setting <c>null</c> reverts to <see cref="SystemFonts.MessageBoxFont"/>.
        /// Callers retain ownership of any custom <see cref="Font"/> instance assigned here.
        /// </summary>
        public static Font DefaultFont
        {
            get { return _defaultFont ?? FallbackFont; }
            set { _defaultFont = value; }
        }

        private static double Clamp(double value)
        {
            if (double.IsNaN(value) || value < 0.2) return 0.2;
            return value > 1.0 ? 1.0 : value;
        }

        /// <summary>Displays a dialog with the specified text and an OK button.</summary>
        public static DialogResult Show(string text) { return Show(null, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }

        /// <summary>Displays a dialog in front of <paramref name="owner"/> with the specified text and an OK button.</summary>
        public static DialogResult Show(IWin32Window owner, string text) { return Show(owner, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }

        /// <summary>Displays a dialog with the specified text, caption, and an OK button.</summary>
        public static DialogResult Show(string text, string caption) { return Show(null, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }

        /// <summary>Displays a dialog in front of <paramref name="owner"/> with the specified text, caption, and an OK button.</summary>
        public static DialogResult Show(IWin32Window owner, string text, string caption) { return Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }

        /// <summary>Displays a dialog with the specified text, caption, and buttons.</summary>
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons) { return Show(null, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }

        /// <summary>Displays a dialog in front of <paramref name="owner"/> with the specified text, caption, and buttons.</summary>
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons) { return Show(owner, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1); }

        /// <summary>Displays a dialog with the specified text, caption, buttons, and icon.</summary>
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) { return Show(null, text, caption, buttons, icon, MessageBoxDefaultButton.Button1); }

        /// <summary>Displays a dialog in front of <paramref name="owner"/> with the specified text, caption, buttons, and icon.</summary>
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) { return Show(owner, text, caption, buttons, icon, MessageBoxDefaultButton.Button1); }

        /// <summary>Displays a dialog with the specified text, caption, buttons, icon, and default button.</summary>
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton) { return Show(null, text, caption, buttons, icon, defaultButton); }

        /// <summary>Displays a dialog in front of <paramref name="owner"/> with the specified text, caption, buttons, icon, and default button.</summary>
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            var ownerControl = owner as Control;
            if (ownerControl != null && ownerControl.IsDisposed) owner = null;

            Screen screen = owner != null ? Screen.FromHandle(owner.Handle) : Screen.FromPoint(Cursor.Position);
            using (var window = new DialogWindow(text ?? string.Empty, caption ?? string.Empty, buttons, icon, defaultButton, DefaultFont, screen, MaxWidthFraction, MaxHeightFraction))
            {
                if (owner == null)
                {
                    var work = screen.WorkingArea;
                    window.StartPosition = FormStartPosition.Manual;
                    window.Location = new Point(work.Left + (work.Width - window.Width) / 2, work.Top + (work.Height - window.Height) / 2);
                }
                else
                {
                    window.StartPosition = FormStartPosition.CenterParent;
                }
                return window.ShowDialog(owner);
            }
        }

        private sealed class DialogWindow : Form
        {
            private static readonly Color FooterBg = Color.FromArgb(243, 244, 246);
            private static readonly Color DividerColor = Color.FromArgb(229, 231, 235);
            private static readonly Color TextColor = Color.FromArgb(31, 41, 55);
            private static readonly Color PrimaryBg = Color.FromArgb(37, 99, 235);
            private static readonly Color SecondaryBorder = Color.FromArgb(209, 213, 219);

            private static readonly Dictionary<string, string[]> Labels = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                { "en", new[] { "OK", "Cancel", "&Yes", "&No", "&Abort", "&Retry", "&Ignore" } },
                { "de", new[] { "OK", "Abbrechen", "&Ja", "&Nein", "&Abbrechen", "&Wiederholen", "&Ignorieren" } },
                { "es", new[] { "Aceptar", "Cancelar", "&Sí", "&No", "&Abortar", "&Reintentar", "&Ignorar" } },
                { "it", new[] { "OK", "Annulla", "&Sì", "&No", "&Interrompi", "&Riprova", "&Ignora" } }
            };

            private const int ContentPad = 20;
            private const int IconSize = 32;
            private const int IconGap = 14;
            private const int FooterHeight = 56;
            private const int ButtonHeight = 32;
            private const int ButtonMinWidth = 86;
            private const int ButtonGap = 8;

            private readonly RichTextBox _textBox;
            private readonly List<Button> _buttons = new List<Button>();
            private readonly Button _defaultBtn;
            private Bitmap _iconBitmap;

            public DialogWindow(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, Font font, Screen screen, double maxWFrac, double maxHFrac)
            {
                Text = caption;
                Font = font;
                BackColor = Color.White;
                ShowIcon = false;
                ShowInTaskbar = false;
                MaximizeBox = false;
                MinimizeBox = false;
                SizeGripStyle = SizeGripStyle.Show;
                KeyPreview = true;
                MinimumSize = new Size(340, 156);

                var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty };
                root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, FooterHeight));

                var content = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(ContentPad, ContentPad, ContentPad, 14), Margin = Padding.Empty };
                _textBox = new RichTextBox
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    ForeColor = TextColor,
                    BorderStyle = BorderStyle.None,
                    ReadOnly = true,
                    ScrollBars = RichTextBoxScrollBars.Vertical,
                    Font = font,
                    Text = string.Empty,
                    TabStop = false
                };
                string trimmedMessage = message.TrimStart();
                if (trimmedMessage.StartsWith("{\\rtf", StringComparison.OrdinalIgnoreCase))
                {
                    try { _textBox.Rtf = trimmedMessage; }
                    catch (ArgumentException) { _textBox.Text = message; }
                }
                else
                {
                    _textBox.Text = message;
                }
                _textBox.LinkClicked += OnLinkClicked;
                content.Controls.Add(_textBox);

                Icon sysIcon = GetSystemIcon(icon);
                if (sysIcon != null)
                {
                    _iconBitmap = sysIcon.ToBitmap();
                    var pic = new PictureBox { Image = _iconBitmap, Size = new Size(IconSize, IconSize), SizeMode = PictureBoxSizeMode.Zoom, TabStop = false };
                    var iconHost = new Panel { Dock = DockStyle.Left, Width = IconSize + IconGap };
                    iconHost.Controls.Add(pic);
                    content.Controls.Add(iconHost);
                }

                var divider = new Panel { Dock = DockStyle.Fill, BackColor = DividerColor, Margin = Padding.Empty };
                var footer = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    BackColor = FooterBg,
                    FlowDirection = FlowDirection.RightToLeft,
                    WrapContents = false,
                    Margin = Padding.Empty,
                    Padding = new Padding(16, (FooterHeight - ButtonHeight) / 2, 16, 0)
                };

                var defs = GetButtonDefs(buttons);
                int defaultIdx = defaultButton == MessageBoxDefaultButton.Button2 ? 1 : (defaultButton == MessageBoxDefaultButton.Button3 ? 2 : 0);
                if (defaultIdx >= defs.Length) defaultIdx = defs.Length - 1;

                int buttonsWidth = 32;
                for (int i = defs.Length - 1; i >= 0; i--)
                {
                    bool isPrimary = i == defaultIdx;
                    var btn = CreateButton(defs[i].Key, defs[i].Value, font, isPrimary);
                    btn.TabIndex = i;
                    btn.Margin = new Padding(i > 0 ? ButtonGap : 0, 0, 0, 0);
                    footer.Controls.Add(btn);
                    _buttons.Insert(0, btn);
                    buttonsWidth += btn.Width + (i > 0 ? ButtonGap : 0);

                    if (isPrimary) { _defaultBtn = btn; AcceptButton = btn; }
                    if (defs[i].Value == DialogResult.Cancel) CancelButton = btn;
                }

                if (buttons == MessageBoxButtons.OK) CancelButton = _buttons[0];
                else if (buttons == MessageBoxButtons.YesNo || buttons == MessageBoxButtons.AbortRetryIgnore) ControlBox = false;

                root.Controls.Add(content, 0, 0);
                root.Controls.Add(divider, 0, 1);
                root.Controls.Add(footer, 0, 2);
                Controls.Add(root);

                ApplySize(_textBox.Text, caption, font, sysIcon != null, buttonsWidth, screen, maxWFrac, maxHFrac);
                KeyUp += OnKeyUp;
                Shown += delegate { if (_defaultBtn != null) _defaultBtn.Focus(); };
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing && _iconBitmap != null) { _iconBitmap.Dispose(); _iconBitmap = null; }
                base.Dispose(disposing);
            }

            private void ApplySize(string message, string caption, Font font, bool hasIcon, int buttonsWidth, Screen screen, double maxWFrac, double maxHFrac)
            {
                var work = screen.WorkingArea;
                int maxW = Math.Max(MinimumSize.Width, Convert.ToInt32(work.Width * maxWFrac));
                int maxH = Math.Max(MinimumSize.Height, Convert.ToInt32(work.Height * maxHFrac));

                int ncW = Math.Max(Width - ClientSize.Width, SystemInformation.FrameBorderSize.Width * 2);
                int ncH = Math.Max(Height - ClientSize.Height, SystemInformation.CaptionHeight + SystemInformation.FrameBorderSize.Height * 2);
                int baseChromeW = ContentPad * 2 + (hasIcon ? IconSize + IconGap : 0) + 8;
                int chromeH = ContentPad + 15 + FooterHeight;

                string normalized = message.Replace("\r\n", "\n");
                int longestW = 0;
                if (normalized.Length > 0)
                {
                    foreach (string line in normalized.Split('\n'))
                        longestW = Math.Max(longestW, TextRenderer.MeasureText(line, font).Width);
                }

                int captionW = TextRenderer.MeasureText(caption, SystemFonts.CaptionFont).Width + 72;
                int minClientW = MinimumSize.Width - ncW;
                int maxClientW = maxW - ncW;
                int maxClientH = maxH - ncH;

                int clientW = Math.Min(Math.Max(Math.Max(longestW + baseChromeW, Math.Max(captionW, buttonsWidth + 16)), minClientW), maxClientW);
                int textH = MeasureTextHeight(normalized, font, Math.Max(100, clientW - baseChromeW));
                int contentH = Math.Max(textH, hasIcon ? IconSize + 4 : 28);

                if (contentH + chromeH > maxClientH)
                {
                    int scrollChromeW = baseChromeW + SystemInformation.VerticalScrollBarWidth;
                    clientW = Math.Min(Math.Max(Math.Max(longestW + scrollChromeW, Math.Max(captionW, buttonsWidth + 16)), minClientW), maxClientW);
                    textH = MeasureTextHeight(normalized, font, Math.Max(100, clientW - scrollChromeW));
                    contentH = Math.Max(textH, hasIcon ? IconSize + 4 : 28);
                }

                int clientH = Math.Min(Math.Max(contentH + chromeH, MinimumSize.Height - ncH), maxClientH);
                ClientSize = new Size(clientW, clientH);
            }

            private static int MeasureTextHeight(string normalized, Font font, int width)
            {
                if (normalized.Length == 0) return 0;
                return TextRenderer.MeasureText(normalized, font, new Size(width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height + 12;
            }

            private static Button CreateButton(string text, DialogResult result, Font font, bool isPrimary)
            {
                int w = Math.Max(ButtonMinWidth, TextRenderer.MeasureText(text.Replace("&", string.Empty), font).Width + 32);
                var btn = new Button
                {
                    Text = text,
                    DialogResult = result,
                    Font = font,
                    Cursor = Cursors.Hand,
                    FlatStyle = FlatStyle.Flat,
                    UseVisualStyleBackColor = false,
                    Size = new Size(w, ButtonHeight),
                    BackColor = isPrimary ? PrimaryBg : Color.White,
                    ForeColor = isPrimary ? Color.White : TextColor
                };
                btn.FlatAppearance.BorderColor = isPrimary ? PrimaryBg : SecondaryBorder;
                btn.FlatAppearance.MouseOverBackColor = isPrimary ? Color.FromArgb(29, 78, 216) : Color.FromArgb(249, 250, 251);
                btn.FlatAppearance.MouseDownBackColor = isPrimary ? Color.FromArgb(30, 64, 175) : DividerColor;
                return btn;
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
                string[] l;
                if (!Labels.TryGetValue(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, out l))
                    l = Labels["en"];

                switch (buttons)
                {
                    case MessageBoxButtons.OKCancel: return new[] { new KeyValuePair<string, DialogResult>(l[0], DialogResult.OK), new KeyValuePair<string, DialogResult>(l[1], DialogResult.Cancel) };
                    case MessageBoxButtons.YesNo: return new[] { new KeyValuePair<string, DialogResult>(l[2], DialogResult.Yes), new KeyValuePair<string, DialogResult>(l[3], DialogResult.No) };
                    case MessageBoxButtons.YesNoCancel: return new[] { new KeyValuePair<string, DialogResult>(l[2], DialogResult.Yes), new KeyValuePair<string, DialogResult>(l[3], DialogResult.No), new KeyValuePair<string, DialogResult>(l[1], DialogResult.Cancel) };
                    case MessageBoxButtons.RetryCancel: return new[] { new KeyValuePair<string, DialogResult>(l[5], DialogResult.Retry), new KeyValuePair<string, DialogResult>(l[1], DialogResult.Cancel) };
                    case MessageBoxButtons.AbortRetryIgnore: return new[] { new KeyValuePair<string, DialogResult>(l[4], DialogResult.Abort), new KeyValuePair<string, DialogResult>(l[5], DialogResult.Retry), new KeyValuePair<string, DialogResult>(l[6], DialogResult.Ignore) };
                    default: return new[] { new KeyValuePair<string, DialogResult>(l[0], DialogResult.OK) };
                }
            }

            private static void OnLinkClicked(object sender, LinkClickedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(e.LinkText)) return;
                string raw = e.LinkText.Trim();
                if (raw.StartsWith("www.", StringComparison.OrdinalIgnoreCase)) raw = "http://" + raw;

                Uri uri;
                if (!Uri.TryCreate(raw, UriKind.Absolute, out uri)) return;
                if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeMailto) return;

                try { Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true }); }
                catch (Exception ex) { Debug.WriteLine("EnhancedDialog link error: " + ex.Message); }
            }

            private void OnKeyUp(object sender, KeyEventArgs e)
            {
                if (!e.Control || (e.KeyCode != Keys.C && e.KeyCode != Keys.Insert)) return;
                if (_textBox.Focused && _textBox.SelectionLength > 0) return;

                const string sep = "---------------------------";
                var sb = new StringBuilder().AppendLine(sep).AppendLine(Text).AppendLine(sep).AppendLine(_textBox.Text).AppendLine(sep);
                for (int i = 0; i < _buttons.Count; i++)
                    sb.Append(i > 0 ? "   " : string.Empty).Append(_buttons[i].Text.Replace("&", string.Empty));
                sb.AppendLine().AppendLine(sep);

                try { Clipboard.SetText(sb.ToString()); }
                catch (ExternalException) { }
            }
        }
    }
}
