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
            Theme.Apply(this);
            StylePage();
        }
        public FormSalesHistory(FormLogin fLogin, FormEmployee fEmployee, FormProductDetails fProductDetails, FormSupplier fSupplier)
        {
            InitializeComponent();
            Theme.Apply(this);
            StylePage();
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

        private void StylePage()
        {
            Panel[] cards = { this.panel1, this.panel2, this.panel3, this.panel4 };
            Color[] colors = { Color.FromArgb(37, 99, 235), Color.FromArgb(124, 58, 237), Color.FromArgb(217, 119, 6), Color.FromArgb(5, 150, 105) };
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].SetBounds(216 + i * 244, 12, 232, 92);
                cards[i].BackColor = colors[i];
                foreach (Control label in cards[i].Controls)
                {
                    bool amount = label.Top > 30;
                    label.BackColor = Color.Transparent;
                    label.ForeColor = Color.White;
                    label.Font = new Font("Segoe UI", amount ? 18F : 10.5F, amount ? FontStyle.Bold : FontStyle.Regular);
                    label.Location = new Point(12, amount ? 40 : 12);
                }
            }

            this.txtSearchBox.Left = 16;
            this.txtSearchBox.Width = 226;
            this.btnSearch.Left = 242;
            this.btnShowDetails.Left = 334;
            this.dtpTo.Left = 788;
            this.dgvSalesHistory.Height = 600;
            this.label3.Visible = this.label10.Visible = false;
            foreach (Label caption in new[] { this.label2, this.label4 })
            {
                caption.Font = new Font("Segoe UI", 10F);
                caption.BackColor = Color.Transparent;
                caption.Top = 31;
            }
            this.label4.Left = 510;
            this.label2.Left = 764;
            this.colProductName.HeaderText = "Product Name";
            this.TotalPrice.HeaderText = "Total Price";
            this.Manufacturer.Visible = false;
            this.PaymentType.Visible = true;
            this.PaymentType.HeaderText = "Payment";
            this.PaymentType.FillWeight = 55F;
            this.TotalPrice.FillWeight = 60F;
            this.Category.FillWeight = 110F;
            this.Discount.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.Discount.FillWeight = 60F;
            this.dgvSalesHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "SaleDate", HeaderText = "Date", DataPropertyName = "Date", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 75F });
            this.dgvSalesHistory.Columns["SaleDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
            this.dgvSalesHistory.Columns["SaleDate"].DisplayIndex = 1;
            this.dgvSalesHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "Seller", HeaderText = "Sold By", DataPropertyName = "EmployeeName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 95F });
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
                this.lblTotalSale.Text = $"${totals[0]:N2}";
                this.lblTotalVat.Text = $"${totals[1]:N2}";
                this.lblTotalDiscount.Text = $"${totals[2]:N2}";
                this.lblTotdalRevenue.Text = $"${totals[3]:N2}";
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
            // Start the "From" box at the first sale.
            if (this.Ds != null && this.Ds.Tables[0].Rows.Count > 0)
            {
                this.dtpFrom.Value = (DateTime)this.Ds.Tables[0].Compute("MIN(Date)", "");
                LoadSales("");
            }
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
