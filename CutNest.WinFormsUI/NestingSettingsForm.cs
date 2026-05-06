using CutNest.Core;

namespace CutNest.WinFormsUI
{
    public partial class NestingSettingsForm : Form
    {
        // Public properties to expose user-selected settings
        public float SheetWidth => float.TryParse(txtSheetWidth.Text, out var w) ? w : 1800;
        public float SheetHeight => float.TryParse(txtSheetHeight.Text, out var h) ? h : 1000;
        public float Spacing => float.TryParse(txtSpacing.Text, out var s) ? s : 2;
        public int Iterations => int.TryParse(txtIterations.Text, out var i) ? i : 1;
        public bool AllowRotation => chkAllowRotation.Checked;
        public bool AllowFlipping => chkAllowFlipping.Checked;
        public NestingSettingsForm()
        {
            InitializeComponent();
            // Initialize UI controls with default values
            txtSheetWidth.Text = "1800";
            txtSheetWidth.ReadOnly = true;
            txtSheetHeight.ReadOnly = true;
            txtSheetHeight.Text = "1000";
            txtSpacing.Text = "2";
            txtIterations.Text = "1";
            chkAllowRotation.Checked = false;
            chkAllowFlipping.Checked = false;

            AcceptButton = btnOK;
            CancelButton = btnCancel;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // Parse values
            if (!float.TryParse(txtSpacing.Text, out float spacing) || spacing < 0 ||
                !float.TryParse(txtSheetWidth.Text, out float binWidth) || binWidth <= 0 ||
                !float.TryParse(txtSheetHeight.Text, out float binHeight) || binHeight <= 0 ||
                !int.TryParse(txtIterations.Text, out int iterations) || iterations <= 0)
            {
                MessageBox.Show("Please enter valid, positive numbers for spacing and sheet size.",
                                "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Save to NestingManager.Settings
            NestingManager.Settings.SheetWidth = binWidth;
            NestingManager.Settings.SheetHeight = binHeight;
            NestingManager.Settings.Spacing = spacing;
            NestingManager.Settings.Iterations = iterations;
            NestingManager.Settings.AllowRotation = chkAllowRotation.Checked;
            NestingManager.Settings.AllowFlipping = chkAllowFlipping.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {   // Close the form without saving changes
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
