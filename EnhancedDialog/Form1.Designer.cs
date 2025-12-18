namespace EnhancedDialog
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.panelHeaderDivider = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.panelSettings = new System.Windows.Forms.Panel();
            this.labelSettingsTitle = new System.Windows.Forms.Label();
            this.labelSettingsHint = new System.Windows.Forms.Label();
            this.labelMaxWidthInPercent = new System.Windows.Forms.Label();
            this.trackBarMaxWidth = new System.Windows.Forms.TrackBar();
            this.labelMaxHeightInPercent = new System.Windows.Forms.Label();
            this.trackBarMaxHeight = new System.Windows.Forms.TrackBar();

            ((System.ComponentModel.ISupportInitialize)(this.trackBarMaxWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMaxHeight)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelSettings.SuspendLayout();
            this.SuspendLayout();

            //
            // panelHeader
            //
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Size = new System.Drawing.Size(484, 68);
            this.panelHeader.Controls.Add(this.labelSubtitle);
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.TabIndex = 0;

            //
            // labelTitle
            //
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.labelTitle.Location = new System.Drawing.Point(24, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Text = "EnhancedDialog Playground";

            //
            // labelSubtitle
            //
            this.labelSubtitle.AutoSize = true;
            this.labelSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSubtitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.labelSubtitle.Location = new System.Drawing.Point(25, 40);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Text = "Compare built-in MessageBox with a resizable, screen-aware dialog";

            //
            // panelHeaderDivider
            //
            this.panelHeaderDivider.BackColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.panelHeaderDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeaderDivider.Size = new System.Drawing.Size(484, 1);
            this.panelHeaderDivider.Name = "panelHeaderDivider";
            this.panelHeaderDivider.TabStop = false;

            //
            // button1
            //
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.button1.Location = new System.Drawing.Point(24, 92);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(210, 96);
            this.button1.TabIndex = 1;
            this.button1.Text = "Quick Notice\r\n\r\nShort message && title";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);

            //
            // button3
            //
            this.button3.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(252, 165, 165);
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(254, 226, 226);
            this.button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(252, 165, 165);
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.FromArgb(153, 27, 27);
            this.button3.Location = new System.Drawing.Point(250, 92);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(210, 96);
            this.button3.TabIndex = 2;
            this.button3.Text = "Built-in MessageBox\r\n\r\n200-line log (clips off screen)";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);

            //
            // panelSettings
            //
            this.panelSettings.BackColor = System.Drawing.Color.White;
            this.panelSettings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSettings.Location = new System.Drawing.Point(24, 204);
            this.panelSettings.Name = "panelSettings";
            this.panelSettings.Size = new System.Drawing.Size(436, 174);
            this.panelSettings.TabIndex = 3;
            this.panelSettings.Controls.Add(this.labelSettingsTitle);
            this.panelSettings.Controls.Add(this.labelSettingsHint);
            this.panelSettings.Controls.Add(this.labelMaxWidthInPercent);
            this.panelSettings.Controls.Add(this.trackBarMaxWidth);
            this.panelSettings.Controls.Add(this.labelMaxHeightInPercent);
            this.panelSettings.Controls.Add(this.trackBarMaxHeight);

            //
            // labelSettingsTitle
            //
            this.labelSettingsTitle.AutoSize = true;
            this.labelSettingsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSettingsTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.labelSettingsTitle.Location = new System.Drawing.Point(16, 12);
            this.labelSettingsTitle.Name = "labelSettingsTitle";
            this.labelSettingsTitle.Text = "Size Limits";

            //
            // labelSettingsHint
            //
            this.labelSettingsHint.AutoSize = false;
            this.labelSettingsHint.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSettingsHint.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.labelSettingsHint.Location = new System.Drawing.Point(17, 34);
            this.labelSettingsHint.Name = "labelSettingsHint";
            this.labelSettingsHint.Size = new System.Drawing.Size(400, 18);
            this.labelSettingsHint.Text = "Bounds as % of the active monitor:";

            //
            // labelMaxWidthInPercent
            //
            this.labelMaxWidthInPercent.AutoSize = true;
            this.labelMaxWidthInPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMaxWidthInPercent.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.labelMaxWidthInPercent.Location = new System.Drawing.Point(17, 60);
            this.labelMaxWidthInPercent.Name = "labelMaxWidthInPercent";
            this.labelMaxWidthInPercent.Text = "Width limit: 70%";

            //
            // trackBarMaxWidth
            //
            this.trackBarMaxWidth.AutoSize = false;
            this.trackBarMaxWidth.Cursor = System.Windows.Forms.Cursors.Hand;
            this.trackBarMaxWidth.LargeChange = 2;
            this.trackBarMaxWidth.Location = new System.Drawing.Point(12, 80);
            this.trackBarMaxWidth.Maximum = 10;
            this.trackBarMaxWidth.Minimum = 2;
            this.trackBarMaxWidth.Name = "trackBarMaxWidth";
            this.trackBarMaxWidth.Size = new System.Drawing.Size(410, 26);
            this.trackBarMaxWidth.TabIndex = 4;
            this.trackBarMaxWidth.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBarMaxWidth.Value = 7;
            this.trackBarMaxWidth.Scroll += new System.EventHandler(this.trackBarMaxWidth_Scroll);

            //
            // labelMaxHeightInPercent
            //
            this.labelMaxHeightInPercent.AutoSize = true;
            this.labelMaxHeightInPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMaxHeightInPercent.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.labelMaxHeightInPercent.Location = new System.Drawing.Point(17, 114);
            this.labelMaxHeightInPercent.Name = "labelMaxHeightInPercent";
            this.labelMaxHeightInPercent.Text = "Height limit: 90%";

            //
            // trackBarMaxHeight
            //
            this.trackBarMaxHeight.AutoSize = false;
            this.trackBarMaxHeight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.trackBarMaxHeight.LargeChange = 2;
            this.trackBarMaxHeight.Location = new System.Drawing.Point(12, 134);
            this.trackBarMaxHeight.Maximum = 10;
            this.trackBarMaxHeight.Minimum = 2;
            this.trackBarMaxHeight.Name = "trackBarMaxHeight";
            this.trackBarMaxHeight.Size = new System.Drawing.Size(410, 26);
            this.trackBarMaxHeight.TabIndex = 5;
            this.trackBarMaxHeight.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBarMaxHeight.Value = 9;
            this.trackBarMaxHeight.Scroll += new System.EventHandler(this.trackBarMaxHeight_Scroll);

            //
            // button4
            //
            this.button4.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.button4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.button4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(191, 219, 254);
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.button4.Location = new System.Drawing.Point(24, 394);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(436, 84);
            this.button4.TabIndex = 6;
            this.button4.Text = "EnhancedDialog\r\n\r\n200-line RTF log + links";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);

            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(484, 502);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.panelSettings);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panelHeaderDivider);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EnhancedDialog Playground";
            this.Load += new System.EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.trackBarMaxWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMaxHeight)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelSettings.ResumeLayout(false);
            this.panelSettings.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.Panel panelHeaderDivider;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Panel panelSettings;
        private System.Windows.Forms.Label labelSettingsTitle;
        private System.Windows.Forms.Label labelSettingsHint;
        private System.Windows.Forms.Label labelMaxWidthInPercent;
        private System.Windows.Forms.TrackBar trackBarMaxWidth;
        private System.Windows.Forms.Label labelMaxHeightInPercent;
        private System.Windows.Forms.TrackBar trackBarMaxHeight;
    }
}
