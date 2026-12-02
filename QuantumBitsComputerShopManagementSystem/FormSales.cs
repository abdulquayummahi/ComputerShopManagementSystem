using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuantumBitsComputerShopManagementSystem
{
    public partial class FormSales : Form
    {
        private FormLogin FLogin { get; set; }
        private string EmployeeFullName { get; set; }
        private string EmployeeId { get; set; }
        private DataAccess db = new DataAccess();
        private DataSet Ds { get; set; }
        private int SubTotal { get; set; }
        private int Revenue { get; set; }
        private int InvoiceNo { get; set; }
        private string ImageName { get; set; }

        public FormSales()
        {
            InitializeComponent();
            Theme.Apply(this);
            StylePage();
        }

        public FormSales(FormLogin loginForm, string employeeFullName, string id, string imageName)
        {
            InitializeComponent();
            Theme.Apply(this);
            StylePage();
            this.FLogin = loginForm;
            this.EmployeeFullName = employeeFullName;
            this.EmployeeId = id;
            this.ImageName = imageName;
        }

        private void StylePage()
        {
            Theme.AddPhotoColumn(this.dgvProductDetails, "ImageProduct");
            Theme.StyleList(this.lvCart);
            this.lvCart.Dock = DockStyle.None;
            this.lvCart.SetBounds(16, 0, 756, this.panelCartItems.Height - 12);
            this.supply.Width = 0;
            this.manufacture.Width = 0;
            this.pName.Width = 300;
            this.categry.Width = 130;
            this.tPrice.Width = 85;
            this.panelProductInfo.Padding = new Padding(16, 0, 12, 0);
            this.panel1.BackColor = Color.White;
            this.panelPaymentMethod.BackColor = Color.White;

            this.label3.Text = "Cart";
            this.label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.label3.Location = new Point(212, 290);
            foreach (Label label in new[] { this.label4, this.label5, this.label7, this.label9, this.lblSubTotal, this.lblTotal, this.lblDate, this.lblinvoice, this.lblInvoiceNo, this.label2 })
            {
                label.Font = new Font("Segoe UI", 11F);
            }
            this.label4.Text = "Sub-total ($)";
            this.label5.Text = "Discount ($)";
            this.label7.Text = "Total ($)";
            this.lblTotal.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.label9.Font = this.label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblDate.Left = this.lblinvoice.Left = 13;
            this.lblInvoiceNo.Left = 75;
            this.txtDiscount.SetBounds(108, 44, 92, 29);
            this.lblTotal.Top = 82;
            this.lblDate.BackColor = this.lblinvoice.BackColor = this.lblInvoiceNo.BackColor = this.label3.BackColor = Color.Transparent;
            this.rbtnCash.Text = "Cash";
            this.btnConfirm.Top = 352;
            this.btnCancel.Top = 400;
            this.btnRemoveItem.Left = 830;
        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            FormEmployee.ShowChangePassword(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormEmployee.LogOutWarning(this, this.FLogin);
        }

        private void FormSales_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormEmployee.SwitchForm(this, this.FLogin);
        }

        private void FormSales_Load(object sender, EventArgs e)
        {
            this.PopulateProductDataGridView();
            this.lblDate.Text = $"Date: {DateTime.Now.ToString("yyyy-MM-dd")}";
            this.lblEmpFullName.Text = this.EmployeeFullName;
            this.lblEmployeeId.Text = this.EmployeeId;

            try
            {
                this.picbEmployee.Image = ImageStore.Load("ImageEmployee", this.ImageName);
            }
            catch (Exception)
            {
                // Handle error silently
            }
        }

        private void PopulateProductDataGridView()
        {
            try
            {
                this.Ds = db.ExecuteQuery("SELECT * FROM ProductInformation;SELECT ISNULL(MAX(InvoiceNo), 0) + 1 FROM Sales;");
                this.dgvProductDetails.AutoGenerateColumns = false;
                this.dgvProductDetails.DataSource = Ds.Tables[0];
                this.dgvProductDetails.ClearSelection();
                this.txtSearchBox.Clear();
                this.lblInvoiceNo.Text = this.Ds.Tables[1].Rows[0][0].ToString();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                MessageBox.Show("Error: " + e.Message, "Failed to show Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchProduct()
        {
            try
            {
                this.Ds = db.ExecuteQuery("SELECT * FROM ProductInformation WHERE ProductName LIKE @q OR Manufacturer LIKE @q OR Supplier LIKE @q OR Category LIKE @q; SELECT ISNULL(MAX(InvoiceNo), 0) + 1 FROM Sales;", ("@q", FormEmployee.LikePattern(this.txtSearchBox.Text)));
                this.dgvProductDetails.AutoGenerateColumns = false;
                this.dgvProductDetails.DataSource = Ds.Tables[0];
                this.dgvProductDetails.ClearSelection();
                this.lblInvoiceNo.Text = this.Ds.Tables[1].Rows[0][0].ToString();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                MessageBox.Show("Error: " + e.Message, "Failed to show Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidToAdd()
        {
            try
            {
                if (this.dgvProductDetails.SelectedRows.Count != 1)
                {
                    MessageBox.Show("Please select a row!", "No Product Selected", MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                    return false;
                }

                if (Convert.ToInt32(this.dgvProductDetails.CurrentRow.Cells[7].Value) - this.nudQuantity.Value < 0)
                {
                    MessageBox.Show(
                        $"You don't have {this.nudQuantity.Value} [{this.dgvProductDetails.CurrentRow.Cells[1].Value.ToString()}] In Stock",
                        "Insufficient Stock", MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                    return false;
                }

                foreach (ListViewItem item in lvCart.Items)
                {
                    if (item.SubItems[0].Text == this.dgvProductDetails.CurrentRow.Cells[0].Value.ToString())
                    {
                        MessageBox.Show("Product already in cart!", "Duplicate Product", MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation);
                        return false;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message, "IsValidToAdd() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void AddItemToListViw()
        {
            try
            { 
                ListViewItem item = new ListViewItem(this.dgvProductDetails.CurrentRow.Cells["ProductID"].Value.ToString());
                item.SubItems.Add(this.dgvProductDetails.CurrentRow.Cells["colProductName"].Value.ToString());
                item.SubItems.Add(this.dgvProductDetails.CurrentRow.Cells["Manufacturer"].Value.ToString());
                item.SubItems.Add(this.dgvProductDetails.CurrentRow.Cells["Supplier"].Value.ToString());
                item.SubItems.Add(this.dgvProductDetails.CurrentRow.Cells["Category"].Value.ToString());
                item.SubItems.Add(this.dgvProductDetails.CurrentRow.Cells["RetailPrice"].Value.ToString());
                item.SubItems.Add(this.nudQuantity.Value.ToString());
                item.SubItems.Add(this.dgvProductDetails.CurrentRow.Cells["Vat"].Value.ToString());
                
                int retailPrice = Convert.ToInt32(this.dgvProductDetails.CurrentRow.Cells["RetailPrice"].Value);
                int quantity = Convert.ToInt32(this.nudQuantity.Value);
                int vat = Convert.ToInt32(this.dgvProductDetails.CurrentRow.Cells["Vat"].Value);
                long netPrice = (long)retailPrice * quantity;
                int totalPrice = checked((int)(netPrice + netPrice * vat / 100)); // Price with VAT
                item.SubItems.Add(totalPrice.ToString());

                item.SubItems.Add(this.dgvProductDetails.CurrentRow.Cells["BuyingPrice"].Value.ToString());
                item.SubItems.Add(((Convert.ToInt32(this.dgvProductDetails.CurrentRow.Cells["RetailPrice"].Value) - Convert.ToInt32(this.dgvProductDetails.CurrentRow.Cells["BuyingPrice"].Value)) * Convert.ToInt32(this.nudQuantity.Value)).ToString());
                this.lvCart.Items.Add(item);
                this.nudQuantity.Value = 1;
                PopulateProductDataGridView();
                CalculateCosts();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                MessageBox.Show("Error: " + e.Message, "Failed to add Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateCosts()
        {
            try
            {
                this.SubTotal = 0;
                this.Revenue = 0;

                foreach (ListViewItem item in lvCart.Items)
                {
                    this.SubTotal += Convert.ToInt32(item.SubItems[8].Text);
                    this.Revenue += Convert.ToInt32(item.SubItems[10].Text);
                }

                this.lblSubTotal.Text = $"{this.SubTotal}";
                this.lblRevenue.Text = $"{this.Revenue}";
                int.TryParse(this.txtDiscount.Text, out int discount);
                if (discount > this.SubTotal)
                {
                    this.txtDiscount.Text = "0"; // Happens when items are removed from the cart
                    discount = 0;
                }
                this.lblTotal.Text = (this.SubTotal - discount).ToString();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message, "Failed to calculate costs", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidToConfirm()
        {
            if (this.lvCart.Items.Count == 0)
            {
                MessageBox.Show("Please add items to cart!", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            if (string.IsNullOrEmpty(this.txtDiscount.Text))
            {
                MessageBox.Show("Please enter a discount!", "Missing Discount", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if ((this.rbtnCash.Checked == false) && (this.rbtnCard.Checked == false) && (this.rbtnMfs.Checked == false))
            {
                MessageBox.Show("Select a payment method", "Payment method not selected", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearCart()
        {
            try
            {
                this.lvCart.Items.Clear();
                this.SubTotal = 0;
                this.Revenue = 0;
                this.txtDiscount.Text = "0"; // Ensure it's not empty
                this.lblSubTotal.Text = "0";
                this.lblRevenue.Text = "0";
                this.lblTotal.Text = "0";
                this.rbtnCash.Checked = false;
                this.rbtnCard.Checked = false;
                this.rbtnMfs.Checked = false;
                this.txtSearchBox.Clear();
            }
            catch (Exception e)
            {
                MessageBox.Show($"ERROR: {e.Message}", "ClearCart() ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtSearchBox_TextChanged(object sender, EventArgs e)
        {
            SearchProduct();
        }

        private void btnLoadProducts_Click(object sender, EventArgs e)
        {
            PopulateProductDataGridView();
            this.txtSearchBox.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtSearchBox.Text))
            {
                MessageBox.Show("Please enter a product name to search!", "Missing Search item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SearchProduct();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsValidToAdd())
            {
                return;
            }
            AddItemToListViw();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (this.lvCart.SelectedItems.Count != 1)
            {
                MessageBox.Show("Please select an item!", "No Item Selected", MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);
                return;
            }
            this.lvCart.Items.Remove(this.lvCart.SelectedItems[0]);
            CalculateCosts();
        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormEmployee.NumericValueOnly(e, this.txtDiscount.Text);
        }

        private void dgvProductDetails_DoubleClick(object sender, EventArgs e)
        {
            if (!IsValidToAdd())
            {
                return;
            }
            AddItemToListViw();
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            if (this.txtDiscount.Text.Length == 0)
            {
                CalculateCosts();
                return;
            }
            if (!int.TryParse(this.txtDiscount.Text, out int discount) || discount < 0 || discount > this.SubTotal)
            {
                MessageBox.Show("Discount can't be more than Sub Total!", "Invalid Discount", MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);
                this.txtDiscount.Text = "0";
                return;
            }
            CalculateCosts();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (!IsValidToConfirm())
            {
                return;
            }
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to confirm this sale?", "Confirm Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    string paymentType = "";
                    if (rbtnCard.Checked)
                    {
                        paymentType = "Card";
                    }
                    else if (rbtnCash.Checked)
                    {
                        paymentType = "Cash";
                    }
                    else if (rbtnMfs.Checked)
                    {
                        paymentType = "MFS";
                    }

                    int discount = Convert.ToInt32(this.txtDiscount.Text);
                    this.db.RunInTransaction(() =>
                    {
                        // The lock stops two sellers from getting the same invoice number.
                        int invoiceNo = Convert.ToInt32(this.db.ExecuteQueryTable("SELECT ISNULL(MAX(InvoiceNo), 0) + 1 FROM Sales WITH (TABLOCKX, HOLDLOCK);").Rows[0][0]);
                        decimal share = Math.Floor(discount * 100m / lvCart.Items.Count) / 100m;

                        for (int i = 0; i < lvCart.Items.Count; i++)
                        {
                            ListViewItem item = lvCart.Items[i];
                            // The last item takes the rounding difference so the shares add up exactly.
                            decimal itemDiscount = i == lvCart.Items.Count - 1 ? discount - share * i : share;
                            int quantity = Convert.ToInt32(item.SubItems[6].Text);

                            int updated = this.db.ExecuteDMLQuery("UPDATE ProductInformation SET Quantity = Quantity - @quantity WHERE ProductID = @id AND Quantity >= @quantity;",
                                ("@quantity", quantity), ("@id", item.SubItems[0].Text));
                            if (updated != 1)
                            {
                                throw new InvalidOperationException($"Not enough stock for {item.SubItems[1].Text}. Nothing was sold.");
                            }

                            this.db.ExecuteDMLQuery("INSERT INTO Sales(InvoiceNo, ProductID, ProductName, Manufacturer, Supplier, Category, RetailPrice, Quantity, Vat, TotalPrice, BuyingPrice, Revenue, Discount, PaymentType, Date, EmployeeName) VALUES(@invoice, @id, @name, @manufacturer, @supplier, @category, @retail, @quantity, @vat, @total, @buying, @revenue, @discount, @payment, @date, @employee);",
                                ("@invoice", invoiceNo), ("@id", item.SubItems[0].Text), ("@name", item.SubItems[1].Text), ("@manufacturer", item.SubItems[2].Text), ("@supplier", item.SubItems[3].Text), ("@category", item.SubItems[4].Text),
                                ("@retail", Convert.ToInt32(item.SubItems[5].Text)), ("@quantity", quantity), ("@vat", Convert.ToInt32(item.SubItems[7].Text)), ("@total", Convert.ToInt32(item.SubItems[8].Text)), ("@buying", Convert.ToInt32(item.SubItems[9].Text)), ("@revenue", Convert.ToInt32(item.SubItems[10].Text)),
                                ("@discount", itemDiscount), ("@payment", paymentType), ("@date", DateTime.Today), ("@employee", this.EmployeeFullName));
                        }
                    });

                    MessageBox.Show("Sale Confirmed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearCart();
                    PopulateProductDataGridView();
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception);
                    MessageBox.Show("Error: " + exception.Message, "Failed to confirm sale", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Keeps the cost and profit columns hidden from sellers.
        private void lvCart_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
            e.NewWidth = this.lvCart.Columns[e.ColumnIndex].Width;
            e.Cancel = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearCart();
        }
    }
}
