namespace Рисовалка
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.PictureBox = new System.Windows.Forms.PictureBox();
            this.SaveButton = new System.Windows.Forms.Button();
            this.ClearButton = new System.Windows.Forms.Button();
            this.UpdateResolutionButton = new System.Windows.Forms.Button();
            this.ResolutionNumeric = new System.Windows.Forms.NumericUpDown();
            this.ResultNumeric = new System.Windows.Forms.NumericUpDown();
            this.PathTextBox = new System.Windows.Forms.TextBox();
            this.BrowseButton = new System.Windows.Forms.Button();
            this.BrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.IncrementBox = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ResolutionNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ResultNumeric)).BeginInit();
            this.SuspendLayout();
            // 
            // PictureBox
            // 
            this.PictureBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.PictureBox.BackColor = System.Drawing.Color.Gray;
            this.PictureBox.Location = new System.Drawing.Point(9, 9);
            this.PictureBox.Margin = new System.Windows.Forms.Padding(0);
            this.PictureBox.Name = "PictureBox";
            this.PictureBox.Size = new System.Drawing.Size(800, 800);
            this.PictureBox.TabIndex = 0;
            this.PictureBox.TabStop = false;
            this.PictureBox.Click += new System.EventHandler(this.PictureBox_Click);
            this.PictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseDown);
            this.PictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseMove);
            this.PictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseUp);
            // 
            // SaveButton
            // 
            this.SaveButton.BackColor = System.Drawing.Color.Black;
            this.SaveButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F);
            this.SaveButton.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.SaveButton.Location = new System.Drawing.Point(1130, 583);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(336, 78);
            this.SaveButton.TabIndex = 1;
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = false;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // ClearButton
            // 
            this.ClearButton.BackColor = System.Drawing.Color.Black;
            this.ClearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F);
            this.ClearButton.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.ClearButton.Location = new System.Drawing.Point(1130, 696);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(336, 66);
            this.ClearButton.TabIndex = 2;
            this.ClearButton.Text = "Clear";
            this.ClearButton.UseVisualStyleBackColor = false;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // UpdateResolutionButton
            // 
            this.UpdateResolutionButton.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.UpdateResolutionButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.UpdateResolutionButton.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.UpdateResolutionButton.Location = new System.Drawing.Point(1130, 146);
            this.UpdateResolutionButton.Name = "UpdateResolutionButton";
            this.UpdateResolutionButton.Size = new System.Drawing.Size(336, 61);
            this.UpdateResolutionButton.TabIndex = 3;
            this.UpdateResolutionButton.Text = "Update";
            this.UpdateResolutionButton.UseVisualStyleBackColor = false;
            this.UpdateResolutionButton.Click += new System.EventHandler(this.UpdateResolutionButton_Click);
            // 
            // ResolutionNumeric
            // 
            this.ResolutionNumeric.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.ResolutionNumeric.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ResolutionNumeric.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.ResolutionNumeric.Location = new System.Drawing.Point(1130, 68);
            this.ResolutionNumeric.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.ResolutionNumeric.Minimum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.ResolutionNumeric.Name = "ResolutionNumeric";
            this.ResolutionNumeric.Size = new System.Drawing.Size(336, 49);
            this.ResolutionNumeric.TabIndex = 4;
            this.ResolutionNumeric.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ResolutionNumeric.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // ResultNumeric
            // 
            this.ResultNumeric.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.ResultNumeric.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F);
            this.ResultNumeric.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.ResultNumeric.Location = new System.Drawing.Point(1144, 470);
            this.ResultNumeric.Maximum = new decimal(new int[] {
            9,
            0,
            0,
            0});
            this.ResultNumeric.Name = "ResultNumeric";
            this.ResultNumeric.Size = new System.Drawing.Size(74, 64);
            this.ResultNumeric.TabIndex = 5;
            // 
            // PathTextBox
            // 
            this.PathTextBox.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.PathTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PathTextBox.Location = new System.Drawing.Point(1130, 870);
            this.PathTextBox.Name = "PathTextBox";
            this.PathTextBox.ReadOnly = true;
            this.PathTextBox.Size = new System.Drawing.Size(336, 24);
            this.PathTextBox.TabIndex = 6;
            // 
            // BrowseButton
            // 
            this.BrowseButton.BackColor = System.Drawing.Color.Black;
            this.BrowseButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F);
            this.BrowseButton.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.BrowseButton.Location = new System.Drawing.Point(1130, 915);
            this.BrowseButton.Name = "BrowseButton";
            this.BrowseButton.Size = new System.Drawing.Size(336, 66);
            this.BrowseButton.TabIndex = 7;
            this.BrowseButton.Text = "Browse";
            this.BrowseButton.UseVisualStyleBackColor = false;
            this.BrowseButton.Click += new System.EventHandler(this.BrowseButton_Click);
            // 
            // BrowserDialog
            // 
            this.BrowserDialog.HelpRequest += new System.EventHandler(this.BrowserDialog_HelpRequest);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F);
            this.label1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label1.Location = new System.Drawing.Point(1128, 398);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(338, 42);
            this.label1.TabIndex = 8;
            this.label1.Text = "Нарисуйте цифру:";
            // 
            // IncrementBox
            // 
            this.IncrementBox.AutoSize = true;
            this.IncrementBox.Checked = true;
            this.IncrementBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.IncrementBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IncrementBox.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.IncrementBox.Location = new System.Drawing.Point(1251, 481);
            this.IncrementBox.Name = "IncrementBox";
            this.IncrementBox.Size = new System.Drawing.Size(287, 33);
            this.IncrementBox.TabIndex = 9;
            this.IncrementBox.Text = "(+1 после сохранения)";
            this.IncrementBox.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1578, 1008);
            this.Controls.Add(this.IncrementBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BrowseButton);
            this.Controls.Add(this.PathTextBox);
            this.Controls.Add(this.ResultNumeric);
            this.Controls.Add(this.ResolutionNumeric);
            this.Controls.Add(this.UpdateResolutionButton);
            this.Controls.Add(this.ClearButton);
            this.Controls.Add(this.SaveButton);
            this.Controls.Add(this.PictureBox);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ResolutionNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ResultNumeric)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PictureBox;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.Button UpdateResolutionButton;
        private System.Windows.Forms.NumericUpDown ResolutionNumeric;
        private System.Windows.Forms.NumericUpDown ResultNumeric;
        private System.Windows.Forms.TextBox PathTextBox;
        private System.Windows.Forms.Button BrowseButton;
        private System.Windows.Forms.FolderBrowserDialog BrowserDialog;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox IncrementBox;
    }
}