using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuantumBitsComputerShopManagementSystem
{
    public partial class FormSalesHistory : Form
    {
        private FormLogin FLogin { get; set; }
        private FormEmployee FEmployee { get; set; }
        private FormProductDetails FProductDetails { get; set; }
        private FormSupplier FSupplier { get; set; }
        private DataAccess db = new DataAccess();
        private DataSet Ds { set; get; }

        public FormSalesHistory()
        {
            InitializeComponent();
        }
        public FormSalesHistory(FormLogin fLogin, FormEmployee fEmployee, FormProductDetails fProductDetails, FormSupplier fSupplier)
        {
            InitializeComponent();
            this.FLogin = fLogin;
            this.FEmployee = fEmployee;
            this.FProductDetails = fProductDetails;
            this.FSupplier = fSupplier;
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            this.FEmployee = new FormEmployee(this.FLogin, this.FProductDetails, this, this.FSupplier);
            FormEmployee.SwitchForm(this, this.FEmployee);
        }

        private void btnProductDetails_Click(object sender, EventArgs e)
        {
            this.FProductDetails = new FormProductDetails(this.FLogin, this.FEmployee, this, this.FSupplier);
            FormEmployee.SwitchForm(this, this.FProductDetails);
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            this.FSupplier = new FormSupplier(this.FLogin, this.FEmployee, this.FProductDetails, this);
            FormEmployee.SwitchForm(this, this.FSupplier);
        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            FormEmployee.ShowChangePassword(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormEmployee.LogOutWarning(this, this.FLogin);
        }

        private void FormSalesHistory_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormEmployee.SwitchForm(this, this.FLogin);
        }

        // Above code contains Form Switching logic , which is not a good practice.
        // Below code does other operations like loading data from database and displaying it in DataGridView.

        private void LoadSales(string where, params (string Name, object Value)[] parameters)
        {
            try
            {
                this.Ds = db.ExecuteQuery($"SELECT * FROM Sales {where} ORDER BY InvoiceNo DESC; SELECT ISNULL(SUM(TotalPrice - ISNULL(Discount, 0)), 0), ISNULL(SUM(CAST(RetailPrice AS bigint) * Quantity * ISNULL(Vat, 0) / 100), 0), ISNULL(SUM(Discount), 0), ISNULL(SUM(Revenue - ISNULL(Discount, 0)), 0) FROM Sales {where};", parameters);
                this.dgvSalesHistory.AutoGenerateColumns = false;
                this.dgvSalesHistory.DataSource = this.Ds.Tables[0];
                this.dgvSalesHistory.ClearSelection();

                DataRow totals = this.Ds.Tables[1].Rows[0];
                this.lblTotalSale.Text = $"${totals[0]}";
                this.lblTotalVat.Text = $"${totals[1]}";
                this.lblTotalDiscount.Text = $"${totals[2]}";
                this.lblTotdalRevenue.Text = $"${totals[3]}";
            }
            catch (Exception e)
            {
                MessageBox.Show($"ERROR: {e.Message}", "Failed To Load Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchSales()
        {
            LoadSales("WHERE InvoiceNo LIKE @q OR ProductID LIKE @q OR ProductName LIKE @q OR Manufacturer LIKE @q OR Supplier LIKE @q OR Category LIKE @q OR CONVERT(varchar(10), Date, 23) LIKE @q OR EmployeeName LIKE @q",
                ("@q", FormEmployee.LikePattern(this.txtSearchBox.Text)));
        }

        private void FilterByDate()
        {
            LoadSales("WHERE Date BETWEEN @from AND @to", ("@from", this.dtpFrom.Value.Date), ("@to", this.dtpTo.Value.Date));
        }

        private void FormSalesHistory_Load(object sender, EventArgs e)
        {
            LoadSales("");
        }

        private void txtSearchBox_TextChanged(object sender, EventArgs e)
        {
            SearchSales();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtSearchBox.Text))
            {
                MessageBox.Show("Please enter value to search", "Nothing To Search", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            SearchSales();
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            this.txtSearchBox.Clear();
            LoadSales("");
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            FilterByDate();
        }

        private void dtpFrom_ValueChanged_2(object sender, EventArgs e)
        {
            FilterByDate();
        }
    }
}
