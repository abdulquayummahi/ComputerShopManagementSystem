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
    public partial class FormUpdateSupplierInfo : Form
    {
        private FormSupplier FSupplier { get; set; }
        private string SupplierId { get; set; }
        private string SupplierName { get; set; }
        private string Email { get; set; }
        private string Phone { get; set; }
        private string Address { get; set; }
        private DataAccess db = new DataAccess();
        private int validity;

        public FormUpdateSupplierInfo()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        public FormUpdateSupplierInfo(FormSupplier fSupplier, string supplierId, string companyName, string email, string phone, string address)
        {
            InitializeComponent();
            Theme.Apply(this);
            this.FSupplier = fSupplier;
            this.SupplierId = supplierId;
            this.SupplierName = companyName;
            this.Email = email;
            this.Phone = phone;
            this.Address = address;
        }

        private void SetAllFields()
        {
            this.txtSupplierId.Text = this.SupplierId.ToString();
            this.txtCompanyName.Text = this.SupplierName;
            this.txtEmail.Text = this.Email;
            this.txtPhone.Text = this.Phone;
            this.txtAddress.Text = this.Address;
        }

        private bool IsValidToUpdate()
        {
            if (string.IsNullOrEmpty(this.txtCompanyName.Text) || string.IsNullOrEmpty(this.txtPhone.Text) ||
                string.IsNullOrEmpty(this.txtAddress.Text))
            {
                MessageBox.Show("Please fill all the fields", "Fill Empty Fields", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private void FormUpdateSupplierInfo_Load(object sender, EventArgs e)
        {
            SetAllFields();
        }

        private void FormUpdateSupplierInfo_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormEmployee.SwitchForm(this, this.FSupplier);
            this.FSupplier.LoadSupplierDataGridView();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            SetAllFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToUpdate())
                {
                    return;
                }

                this.validity = db.ExecuteDMLQuery("UPDATE SupplierInformation SET CompanyName = @name, Email = @email, Phone = @phone, Address = @address WHERE SupplierID = @id;",
                    ("@name", this.txtCompanyName.Text.Trim()), ("@email", this.txtEmail.Text.Trim()), ("@phone", this.txtPhone.Text), ("@address", this.txtAddress.Text.Trim()), ("@id", this.txtSupplierId.Text));
                if (this.validity == 1)
                {
                    MessageBox.Show("Supplier Information updated successfully!", "Successfull", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to update Supplier Information!", "Information", MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show($"Could not update the supplier: {exception.Message}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormEmployee.NumericValueOnly(e, this.txtPhone.Text);
        }
    }
}