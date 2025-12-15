using System;
using System.Text;
using System.Windows.Forms;

namespace EnhancedDialog
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            trackBarMaxWidth.Value = Math.Max(trackBarMaxWidth.Minimum, Math.Min(trackBarMaxWidth.Maximum, Convert.ToInt32(MessageDialog.MaxWidthFraction * 10)));
            trackBarMaxHeight.Value = Math.Max(trackBarMaxHeight.Minimum, Math.Min(trackBarMaxHeight.Maximum, Convert.ToInt32(MessageDialog.MaxHeightFraction * 10)));
            trackBarMaxWidth_Scroll(this, EventArgs.Empty);
            trackBarMaxHeight_Scroll(this, EventArgs.Empty);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageDialog.Show(this, "Changes have been saved.", "All Set");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this, BuildReport(), "Import Summary");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageDialog.Show(this, BuildRichReport(), "Import Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string BuildRichReport()
        {
            // Minimal valid RTF color table: 1=dark slate, 2=muted gray, 3=green, 4=amber, 5=red, 6=blue, 7=soft yellow highlight
            var sb = new StringBuilder();
            sb.Append(@"{\rtf1\ansi\deff0");
            sb.Append(@"{\fonttbl{\f0 Segoe UI;}{\f1 Consolas;}}");
            sb.Append(@"{\colortbl ;\red31\green41\blue55;\red107\green114\blue128;\red21\green128\blue61;\red180\green83\blue9;\red185\green28\blue28;\red37\green99\blue235;\red254\green249\blue195;}");
            sb.Append(@"\f0\fs19\cf1 ");

            sb.Append(@"\b\fs24 Import Job Summary\b0\fs19\par ");
            sb.Append(@"\i\cf2 Overview: https://example.com/imports  |  Support: mailto:support@example.com\i0\cf1\par ");
            sb.Append(@"\highlight7\b Tip:\b0  Press \f1 Ctrl+C\f0  to copy this dialog, or resize the window to reflow text.\highlight0\par\par ");
            sb.Append(@"\ul\b Rich Text Samples:\ulnone\b0\par ");
            sb.Append(@" - \b Bold\b0 , \i italic\i0 , \ul underline\ulnone , \strike strikethrough\strike0 , and \f1\cf6 monospace code\cf1\f0\par ");
            sb.Append(@" - Status colors: \cf3\b PASS\b0\cf1  / \cf4\b WARN\b0\cf1  / \cf5\b FAIL\b0\cf1\par\par ");

            var rng = new Random();
            for (int i = 1; i <= 200; i++)
            {
                int v = rng.Next(1000);
                if (v < 900)
                {
                    sb.AppendFormat(@"\cf3\b [PASS]\b0\cf1  Record #{0}: Imported cleanly.\par ", i);
                }
                else if (v < 960)
                {
                    sb.AppendFormat(@"\cf4\b [WARN]\b0\cf1  Record #{0}: \i Normalized missing optional field\i0  (\f1 code={1}\f0 ).\par ", i, v);
                }
                else
                {
                    sb.AppendFormat(@"\cf5\b [FAIL]\b0\cf1  Record #{0}: Skipped - an unexpectedly long validation message occurred while checking required fields. \f1 Error {1}\f0  (https://example.com/docs/errors/{1}).\par ", i, v);
                }
            }

            sb.Append('}');
            return sb.ToString();
        }

        private static string BuildReport()
        {
            var sb = new StringBuilder("Import job summary (https://example.com/imports):\n\n");
            var rng = new Random();
            for (int i = 1; i <= 200; i++)
            {
                int v = rng.Next(1000);
                sb.AppendFormat(v < 950
                    ? " - Record #{0}: Imported without issues.\n"
                    : " - Record #{0}: Skipped! An unexpectedly long validation message occurred while processing this record and checking its required fields. Code: {1} (https://example.com/docs/errors/{1}).\n", i, v);
            }
            return sb.ToString();
        }

        private void trackBarMaxWidth_Scroll(object sender, EventArgs e)
        {
            MessageDialog.MaxWidthFraction = Math.Round(trackBarMaxWidth.Value * 0.1, 1);
            labelMaxWidthInPercent.Text = string.Format("Width limit: {0}%", trackBarMaxWidth.Value * 10);
        }

        private void trackBarMaxHeight_Scroll(object sender, EventArgs e)
        {
            MessageDialog.MaxHeightFraction = Math.Round(trackBarMaxHeight.Value * 0.1, 1);
            labelMaxHeightInPercent.Text = string.Format("Height limit: {0}%", trackBarMaxHeight.Value * 10);
        }
    }
}
