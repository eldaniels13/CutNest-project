using System;
using System.Windows.Forms;

namespace CutNest.WinFormsUI
{
    public partial class ExportFormatForm : Form
    {
        public bool ExportToDxf => chkExportToDxf.Checked;
        public bool ExportToPmac => chkExportToPmac.Checked;
        //public bool ExportToSvg => chkExportToSvg.Checked;
        //public bool ExportToCsv => chkExportToCsv.Checked;
        //public bool ExportToPdf => chkExportToPdf.Checked;
        //public bool ExportToTxt => chkExportToTxt.Checked;

        public ExportFormatForm()
        {
            InitializeComponent();
            chkExportToDxf.Checked = false;
            chkExportToPmac.Checked = false;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!chkExportToDxf.Checked && !chkExportToPmac.Checked)
            {
                MessageBox.Show("Please select at least one export format.", "No Format Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
