namespace CutNest.WinFormsUI
{
    partial class QueueForm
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
            lbl_Fabric = new Label();
            lbl_Color = new Label();
            lbl_Amount = new Label();
            btn_FindParts = new Button();
            txt_Fabric = new TextBox();
            txt_Color = new TextBox();
            txt_Amount = new TextBox();
            SuspendLayout();
            // 
            // lbl_Fabric
            // 
            lbl_Fabric.AutoSize = true;
            lbl_Fabric.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Fabric.Location = new Point(19, 22);
            lbl_Fabric.Name = "lbl_Fabric";
            lbl_Fabric.Size = new Size(76, 32);
            lbl_Fabric.TabIndex = 1;
            lbl_Fabric.Text = "Fabric";
            // 
            // lbl_Color
            // 
            lbl_Color.AutoSize = true;
            lbl_Color.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Color.Location = new Point(19, 103);
            lbl_Color.Name = "lbl_Color";
            lbl_Color.Size = new Size(71, 32);
            lbl_Color.TabIndex = 1;
            lbl_Color.Text = "Color";
            // 
            // lbl_Amount
            // 
            lbl_Amount.AutoSize = true;
            lbl_Amount.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Amount.Location = new Point(19, 176);
            lbl_Amount.Name = "lbl_Amount";
            lbl_Amount.Size = new Size(100, 32);
            lbl_Amount.TabIndex = 1;
            lbl_Amount.Text = "Amount";
            // 
            // btn_FindParts
            // 
            btn_FindParts.BackgroundImageLayout = ImageLayout.None;
            btn_FindParts.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_FindParts.Location = new Point(19, 255);
            btn_FindParts.Name = "btn_FindParts";
            btn_FindParts.Size = new Size(242, 89);
            btn_FindParts.TabIndex = 2;
            btn_FindParts.Text = "Find Parts";
            btn_FindParts.UseVisualStyleBackColor = true;
            btn_FindParts.Click += btn_FindParts_Click;
            // 
            // txt_Fabric
            // 
            txt_Fabric.Location = new Point(155, 22);
            txt_Fabric.Name = "txt_Fabric";
            txt_Fabric.Size = new Size(106, 23);
            txt_Fabric.TabIndex = 3;
            txt_Fabric.Text = "FS";
            txt_Fabric.TextAlign = HorizontalAlignment.Center;
            // 
            // txt_Color
            // 
            txt_Color.Location = new Point(155, 103);
            txt_Color.Name = "txt_Color";
            txt_Color.Size = new Size(106, 23);
            txt_Color.TabIndex = 3;
            txt_Color.Text = "ORA";
            txt_Color.TextAlign = HorizontalAlignment.Center;
            // 
            // txt_Amount
            // 
            txt_Amount.Location = new Point(155, 176);
            txt_Amount.Name = "txt_Amount";
            txt_Amount.Size = new Size(106, 23);
            txt_Amount.TabIndex = 3;
            txt_Amount.Text = "5";
            txt_Amount.TextAlign = HorizontalAlignment.Center;
            // 
            // QueueForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(280, 356);
            Controls.Add(txt_Amount);
            Controls.Add(txt_Color);
            Controls.Add(txt_Fabric);
            Controls.Add(btn_FindParts);
            Controls.Add(lbl_Amount);
            Controls.Add(lbl_Color);
            Controls.Add(lbl_Fabric);
            Name = "QueueForm";
            Text = "QueueForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Fabric;
        private Label lbl_Color;
        private Label lbl_Amount;
        private Button btn_FindParts;
        private TextBox txt_Fabric;
        private TextBox txt_Color;
        private TextBox txt_Amount;
    }
}