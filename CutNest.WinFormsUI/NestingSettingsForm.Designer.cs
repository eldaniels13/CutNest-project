namespace CutNest.WinFormsUI
{
    partial class NestingSettingsForm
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
            txtSheetWidth = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtSheetHeight = new TextBox();
            label3 = new Label();
            txtSpacing = new TextBox();
            txtIterations = new TextBox();
            label4 = new Label();
            chkAllowRotation = new CheckBox();
            chkAllowFlipping = new CheckBox();
            btnOK = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // txtSheetWidth
            // 
            txtSheetWidth.Location = new Point(111, 7);
            txtSheetWidth.Name = "txtSheetWidth";
            txtSheetWidth.Size = new Size(100, 23);
            txtSheetWidth.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 15);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 1;
            label1.Text = "Sheet Width";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 44);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 2;
            label2.Text = "Sheet Heigth";
            // 
            // txtSheetHeight
            // 
            txtSheetHeight.Location = new Point(111, 41);
            txtSheetHeight.Name = "txtSheetHeight";
            txtSheetHeight.Size = new Size(100, 23);
            txtSheetHeight.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 73);
            label3.Name = "label3";
            label3.Size = new Size(82, 15);
            label3.TabIndex = 4;
            label3.Text = "Spacing (mm)";
            // 
            // txtSpacing
            // 
            txtSpacing.Location = new Point(111, 70);
            txtSpacing.Name = "txtSpacing";
            txtSpacing.Size = new Size(100, 23);
            txtSpacing.TabIndex = 5;
            // 
            // txtIterations
            // 
            txtIterations.Location = new Point(111, 99);
            txtIterations.Name = "txtIterations";
            txtIterations.Size = new Size(100, 23);
            txtIterations.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 102);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 7;
            label4.Text = "Iterations";
            // 
            // chkAllowRotation
            // 
            chkAllowRotation.AutoSize = true;
            chkAllowRotation.Location = new Point(123, 139);
            chkAllowRotation.Name = "chkAllowRotation";
            chkAllowRotation.Size = new Size(71, 19);
            chkAllowRotation.TabIndex = 8;
            chkAllowRotation.Text = "Rotation";
            chkAllowRotation.UseVisualStyleBackColor = true;
            // 
            // chkAllowFlipping
            // 
            chkAllowFlipping.AutoSize = true;
            chkAllowFlipping.Location = new Point(23, 139);
            chkAllowFlipping.Name = "chkAllowFlipping";
            chkAllowFlipping.Size = new Size(69, 19);
            chkAllowFlipping.TabIndex = 9;
            chkAllowFlipping.Text = "Flipping";
            chkAllowFlipping.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(123, 189);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 10;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(17, 189);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // NestingSettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(229, 238);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(chkAllowFlipping);
            Controls.Add(chkAllowRotation);
            Controls.Add(label4);
            Controls.Add(txtIterations);
            Controls.Add(txtSpacing);
            Controls.Add(label3);
            Controls.Add(txtSheetHeight);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSheetWidth);
            MaximizeBox = false;
            Name = "NestingSettingsForm";
            Text = "Nesting Settings";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSheetWidth;
        private Label label1;
        private Label label2;
        private TextBox txtSheetHeight;
        private Label label3;
        private TextBox txtSpacing;
        private TextBox txtIterations;
        private Label label4;
        private CheckBox chkAllowRotation;
        private CheckBox chkAllowFlipping;
        private Button btnOK;
        private Button btnCancel;
    }
}