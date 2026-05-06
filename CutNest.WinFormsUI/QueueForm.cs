namespace CutNest.WinFormsUI
{
    public partial class QueueForm : Form
    {
        public string Fabric => txt_Fabric.Text.Trim(); // Expose inputs as a property for easier access
        public string Color => txt_Color.Text.Trim();
        public int Amount { get; private set; } = 1; // Default to 1 to avoid invalid zero or negative amounts
        public QueueForm()
        {
            InitializeComponent();
            AcceptButton = btn_FindParts; // Pressing Enter will trigger the FindParts button click
        }

        private void btn_FindParts_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txt_Amount.Text.Trim(), out int amount) || amount <= 0)
            {
                MessageBox.Show("Amount must be a positive integer.");
                txt_Amount.Focus(); // Set focus back to the amount textbox for correction
                return;
            }

            Amount = amount; // Update the Amount property with the validated input
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
