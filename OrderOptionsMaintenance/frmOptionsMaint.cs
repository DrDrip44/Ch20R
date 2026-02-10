using System;
using System.Linq;
using System.Windows.Forms;
using OrderOptionsMaintenance.Models.Datalayer;

namespace OrderOptionsMaintenance
{
    public partial class frmOptionsMaint : Form
    {
        // Class-level DB context instance and container for the OrderOptions query result
        private readonly MMABooksContext _context = new();
        private OrderOption? _orderOption;

        public frmOptionsMaint()
        {
            InitializeComponent();
        }

        private void frmOptionsMaint_Load(object sender, EventArgs e)
        {
            try
            {
                // Query the OrderOptions table (single-row table) and store the result
                _orderOption = _context.OrderOptions.Single();

                // Assign properties from the OrderOption object to the form text boxes
                txtSalesTax.Text = _orderOption.SalesTaxRate.ToString();
                txtShipFirstBook.Text = _orderOption.FirstBookShipCharge.ToString();
                txtShipAddlBook.Text = _orderOption.AdditionalBookShipCharge.ToString();
            }
            catch (InvalidOperationException ex)
            {
                // Thrown if sequence contains no elements or more than one element
                MessageBox.Show($"Unable to load order options: {ex.Message}", "Load Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error loading order options: {ex.Message}", "Load Error");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!IsValidData())
                return;

            if (_orderOption is null)
            {
                MessageBox.Show("Order options were not loaded. Cannot save.", "Save Error");
                return;
            }

            try
            {
                // Assign the current values from the text boxes to the OrderOption object
                _orderOption.SalesTaxRate = decimal.Parse(txtSalesTax.Text);
                _orderOption.FirstBookShipCharge = decimal.Parse(txtShipFirstBook.Text);
                _orderOption.AdditionalBookShipCharge = decimal.Parse(txtShipAddlBook.Text);

                // Persist changes to the database
                _context.SaveChanges();

                MessageBox.Show("Order options updated.", "Save Successful");
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Invalid numeric value: {ex.Message}", "Save Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving order options: {ex.Message}", "Save Error");
            }
        }

        private bool IsValidData()
        {
            bool success = true;
            string errorMessage = "";

            errorMessage += Validator.IsPresent(txtSalesTax.Text, "Sales tax rate");
            errorMessage += Validator.IsDecimal(txtSalesTax.Text, "Sales tax rate");
            errorMessage += Validator.IsPresent(txtShipFirstBook.Text, "First book shipping charge");
            errorMessage += Validator.IsDecimal(txtShipFirstBook.Text, "First book shipping charge");
            errorMessage += Validator.IsPresent(txtShipAddlBook.Text, "Add'l book shipping charge");
            errorMessage += Validator.IsDecimal(txtShipAddlBook.Text, "Add'l book shipping charge");

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }
            return success;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSalesTax_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}