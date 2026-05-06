namespace CutNest.WinFormsUI
{
    partial class CutNestForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelPath = new Label();
            txtPath = new TextBox();
            btnBrowse = new Button();
            pictureBox1 = new PictureBox();
            lstDwgs = new ListBox();
            btnPrevious = new Button();
            btnNext = new Button();
            btnExport = new Button();
            labelInfo = new Label();
            btnNestParts = new Button();
            btnViewNest = new Button();
            labelResultSum = new Label();
            btnQueue = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labelPath
            // 
            labelPath.AutoSize = true;
            labelPath.Location = new Point(194, 10);
            labelPath.Name = "labelPath";
            labelPath.Size = new Size(64, 15);
            labelPath.TabIndex = 0;
            labelPath.Text = "Enter Path:";
            // 
            // txtPath
            // 
            txtPath.Location = new Point(273, 6);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(411, 23);
            txtPath.TabIndex = 1;
            txtPath.Text = "C:\\Some\\Folder\\example.dxf";
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(690, 6);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(98, 23);
            btnBrowse.TabIndex = 3;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(194, 35);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(594, 259);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // lstDwgs
            // 
            lstDwgs.FormattingEnabled = true;
            lstDwgs.ItemHeight = 15;
            lstDwgs.Location = new Point(12, 35);
            lstDwgs.Name = "lstDwgs";
            lstDwgs.Size = new Size(176, 259);
            lstDwgs.TabIndex = 5;
            lstDwgs.SelectedIndexChanged += lstDwgs_SelectedIndexChanged;
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(13, 300);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(75, 23);
            btnPrevious.TabIndex = 6;
            btnPrevious.Text = "previous";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Visible = false;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(113, 300);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 23);
            btnNext.TabIndex = 7;
            btnNext.Text = "next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Visible = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(690, 406);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(98, 32);
            btnExport.TabIndex = 8;
            btnExport.Text = "Export to:";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Visible = false;
            btnExport.Click += btnExport_Click;
            // 
            // labelInfo
            // 
            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(12, 335);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(64, 15);
            labelInfo.TabIndex = 9;
            labelInfo.Text = "Folder Info";
            // 
            // btnNestParts
            // 
            btnNestParts.Location = new Point(690, 372);
            btnNestParts.Name = "btnNestParts";
            btnNestParts.Size = new Size(98, 28);
            btnNestParts.TabIndex = 11;
            btnNestParts.Text = "Nest Parts";
            btnNestParts.UseVisualStyleBackColor = true;
            btnNestParts.Visible = false;
            btnNestParts.Click += btnNestParts_Click;
            // 
            // btnViewNest
            // 
            btnViewNest.Location = new Point(702, 343);
            btnViewNest.Name = "btnViewNest";
            btnViewNest.Size = new Size(75, 23);
            btnViewNest.TabIndex = 12;
            btnViewNest.Text = "Display Nest";
            btnViewNest.UseVisualStyleBackColor = true;
            btnViewNest.Visible = false;
            btnViewNest.Click += btnViewNest_Click;
            // 
            // labelResultSum
            // 
            labelResultSum.AutoSize = true;
            labelResultSum.Location = new Point(194, 304);
            labelResultSum.Name = "labelResultSum";
            labelResultSum.Size = new Size(124, 15);
            labelResultSum.TabIndex = 13;
            labelResultSum.Text = "Parse Result Summary";
            labelResultSum.UseMnemonic = false;
            labelResultSum.Visible = false;
            // 
            // btnQueue
            // 
            btnQueue.Location = new Point(12, 6);
            btnQueue.Name = "btnQueue";
            btnQueue.Size = new Size(75, 23);
            btnQueue.TabIndex = 14;
            btnQueue.Text = "Get Queue";
            btnQueue.UseVisualStyleBackColor = true;
            btnQueue.Click += btnQueue_Click;
            // 
            // CutNestForm_2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnQueue);
            Controls.Add(labelResultSum);
            Controls.Add(btnViewNest);
            Controls.Add(btnNestParts);
            Controls.Add(labelInfo);
            Controls.Add(btnExport);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(lstDwgs);
            Controls.Add(pictureBox1);
            Controls.Add(btnBrowse);
            Controls.Add(txtPath);
            Controls.Add(labelPath);
            DoubleBuffered = true;
            MaximizeBox = false;
            Name = "CutNestForm_2";
            Text = "Cut Window Form 2";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelPath;
        private TextBox txtPath;
        private Button btnBrowse;
        public PictureBox pictureBox1;
        private ListBox lstDwgs;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnExport;
        public Label labelInfo;
        private Button btnNestParts;
        private Button btnViewNest;
        private Label labelResultSum;
        private Button btnQueue;
    }
}
