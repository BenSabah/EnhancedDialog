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
            var sb = new StringBuilder();
            sb.Append(@"{\rtf1\ansi\deff0\b Import Job Summary\b0\par ");
            for (int i = 1; i <= 200; i++)
                sb.AppendFormat("Record #{0}: Imported cleanly.\\par ", i);
            sb.Append('}');
            return sb.ToString();
        }

        private static string BuildReport()
        {
            var sb = new StringBuilder("Import job summary:\n\n");
            var rng = new Random();
            for (int i = 1; i <= 200; i++)
            {
                int v = rng.Next(1000);
                sb.AppendFormat(v < 950
                    ? " - Record #{0}: Imported without issues.\n"
                    : " - Record #{0}: Skipped (Code: {1}).\n", i, v);
            }
            return sb.ToString();
        }
    }
}