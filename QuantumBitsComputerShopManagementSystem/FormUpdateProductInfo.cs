using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuantumBitsComputerShopManagementSystem
{
    public partial class FormUpdateProductInfo : Form
    {
        private FormProductDetails FProductDetails { get; set; }
        private string PId { get; set; }
        private string PName { get; set; }
        private string Manufacturer { get; set; }
        private string Supplier { get; set; }
        private string Category { get; set; }
        private int BuyingPrice { get; set; }
        private int RetailPrice { get; set; }
        private int Quantity { get; set; }
        private int Vat { get; set; }
        private DataAccess db = new DataAccess();
        private int Result { get; set; }
        private string ImageName { get; set; }
        private DataSet Ds { get; set; }

        public FormUpdateProductInfo()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        public FormUpdateProductInfo(FormProductDetails formUpdateProductInfo, string pId, string pName, string manufacturer, string supplier, string category, int buyingPrice, int rPrice, int quantity, int vat, string imgName)
        {
            InitializeComponent();
            Theme.Apply(this);
            this.FProductDetails = formUpdateProductInfo;
            this.PId = pId;
            this.PName = pName;
            this.Manufacturer = manufacturer;
            this.Supplier = supplier;
            this.Category = category;
            this.BuyingPrice = buyingPrice;
            this.RetailPrice = rPrice;
            this.Quantity = quantity;
            this.Vat = vat;
            this.ImageName = imgName;
        }

        private void SetAllField()
        {
            this.txtProductId.Text = this.PId;
            this.txtProductName.Text = this.PName;
            this.cmbManufacturer.Text = this.Manufacturer;
            this.cmbSupplier.Text = this.Supplier;
            this.cmbCategory.Text = this.Category;
            this.txtBuyingPrice.Text = this.BuyingPrice.ToString();
            this.txtRetailPrice.Text = this.RetailPrice.ToString();
            this.nudQuantity.Text = this.Quantity.ToString();
            this.txtVatPercent.Text = this.Vat.ToString();
        }

        private bool IsValidToUpdate()
        {
            if (string.IsNullOrEmpty(this.txtProductName.Text) || string.IsNullOrEmpty(this.cmbManufacturer.Text) || string.IsNullOrEmpty(this.cmbCategory.Text) || string.IsNullOrEmpty(this.txtBuyingPrice.Text) || string.IsNullOrEmpty(this.txtRetailPrice.Text) || string.IsNullOrEmpty(this.txtVatPercent.Text))
            {
                return false;
            }
            return true;
        }

        private void FormUpdateProductInfo_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormEmployee.SwitchForm(this, this.FProductDetails);
        }

        private void FormUpdateProductInfo_Load(object sender, EventArgs e)
        {
            try
            {
                Ds = db.ExecuteQuery("SELECT CompanyName  FROM SupplierInformation;");
                this.cmbSupplier.DataSource = Ds.Tables[0];
                this.cmbSupplier.ValueMember = "CompanyName";
                this.cmbSupplier.SelectedIndex = -1;
                SetAllField();

                this.picbProductPhoto.Image = ImageStore.Load("ImageProduct", this.ImageName);
            }
            catch (Exception exception)
            {
                MessageBox.Show($"ERROR: {exception.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            SetAllField();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToUpdate())
                {
                    MessageBox.Show("Please fill all the fields properly", "Empty Inputs", MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                    return;
                }

                if (!FormProductDetails.TryReadNumbers(this.txtBuyingPrice.Text, this.txtRetailPrice.Text, this.txtVatPercent.Text, out int buyingPrice, out int retailPrice, out int vat))
                {
                    return;
                }

                Result = db.ExecuteDMLQuery("UPDATE ProductInformation SET ProductName = @name, Manufacturer = @manufacturer, Supplier = @supplier, Category = @category, BuyingPrice = @buying, RetailPrice = @retail, Quantity = @quantity, Vat = @vat WHERE ProductID = @id;",
                    ("@name", this.txtProductName.Text.Trim()), ("@manufacturer", this.cmbManufacturer.Text), ("@supplier", this.cmbSupplier.Text), ("@category", this.cmbCategory.Text), ("@buying", buyingPrice), ("@retail", retailPrice), ("@quantity", (int)this.nudQuantity.Value), ("@vat", vat), ("@id", this.txtProductId.Text));
                if (Result == 1)
                {
                    MessageBox.Show("Product Information updated successfully!", "Successfull", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    this.FProductDetails.PopulateDataGridView();
                }
                else
                {
                    MessageBox.Show("Failed to update Product Information!", "Information", MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
                MessageBox.Show("Please insert valid information!", "Information", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
