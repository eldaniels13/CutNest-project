namespace CutNest.WinFormsUI
{
    partial class ExportFormatForm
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
            btnOk = new Button();
            btnCancel = new Button();
            chkExportToDxf = new CheckBox();
            chkExportToPmac = new CheckBox();
            SuspendLayout();
            // 
            // btnOk
            // 
            btnOk.Location = new Point(96, 149);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 1;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(12, 149);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // chkExportToDxf
            // 
            chkExportToDxf.AutoSize = true;
            chkExportToDxf.Location = new Point(47, 12);
            chkExportToDxf.Name = "chkExportToDxf";
            chkExportToDxf.Size = new Size(47, 19);
            chkExportToDxf.TabIndex = 3;
            chkExportToDxf.Text = "DXF";
            chkExportToDxf.UseVisualStyleBackColor = true;
            // 
            // chkExportToPmac
            // 
            chkExportToPmac.AutoSize = true;
            chkExportToPmac.Location = new Point(47, 37);
            chkExportToPmac.Name = "chkExportToPmac";
            chkExportToPmac.Size = new Size(60, 19);
            chkExportToPmac.TabIndex = 4;
            chkExportToPmac.Text = "PMAC";
            chkExportToPmac.UseVisualStyleBackColor = true;
            // 
            // ExportFormatForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(183, 184);
            Controls.Add(chkExportToPmac);
            Controls.Add(chkExportToDxf);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            MaximizeBox = false;
            Name = "ExportFormatForm";
            Text = "Export Format";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnOk;
        private Button btnCancel;
        private CheckBox chkExportToDxf;
        private CheckBox chkExportToPmac;
    }
}