using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuantumBitsComputerShopManagementSystem
{
    public partial class FormUpdateEmployeeInfo : Form
    {
        private FormEmployee FEmployee { get; set; }
        private string EmployeeId { get; set; }
        private string FullName { get; set; }
        private string Email { get; set; }
        private string EmployeePhone { get; set; }
        private string Gender { get; set; }
        private string JoinDate { get; set; }
        private string Address { get; set; }
        private string ImageName { get; set; }

        public FormUpdateEmployeeInfo()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        public FormUpdateEmployeeInfo(FormEmployee formEmployee, String employeeId, string fullName, string email, string employeePhone, string gender, string joinDate, string address, string imgName)
        {
            InitializeComponent();
            Theme.Apply(this);
            this.FEmployee = formEmployee;
            this.EmployeeId = employeeId;
            this.FullName = fullName;
            this.Email = email;
            this.EmployeePhone = employeePhone;
            this.Gender = gender;
            this.JoinDate = joinDate;
            this.Address = address;
            this.ImageName = imgName;

            ResetAllFields();
        }

        private void ResetAllFields()
        {
            this.txtEmployeeId.Text = this.EmployeeId;
            this.txtFullName.Text = this.FullName;
            this.txtEmail.Text = this.Email;
            this.txtPhone.Text = this.EmployeePhone;
            this.cmbGender.Text = this.Gender;
            this.dtpJoinDate.Text = this.JoinDate;
            this.txtAddress.Text = this.Address;
            this.txtPassword.Clear(); // Left empty = keep the old password
        }

        private bool IsValidToUpdate()
        {
            if (string.IsNullOrEmpty(this.txtFullName.Text) || string.IsNullOrEmpty(this.txtEmail.Text) || string.IsNullOrEmpty(this.txtPhone.Text) || string.IsNullOrEmpty(this.cmbGender.Text) || string.IsNullOrEmpty(this.txtAddress.Text))
            {
                MessageBox.Show("Please fill all fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }


        private void FormUpdateEmployeeInfo_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormEmployee.SwitchForm(this, this.FEmployee);
            this.FEmployee.PopulateDataGridView();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetAllFields();
        }

        private void ckbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormEmployee.NumericValueOnly(e, this.txtPhone.Text);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToUpdate())
                {
                    return;
                }

                DataAccess db = new DataAccess();

                int result1 = 0;
                int result2 = 0;
                db.RunInTransaction(() =>
                {
                    result1 = db.ExecuteDMLQuery("UPDATE EmployeeDetails SET FullName = @name, Email = @email, Phone = @phone, Gender = @gender, JoinDate = @joinDate, Address = @address WHERE EmployeeID = @id;",
                        ("@name", this.txtFullName.Text.Trim()), ("@email", this.txtEmail.Text.Trim()), ("@phone", this.txtPhone.Text), ("@gender", this.cmbGender.Text), ("@joinDate", this.dtpJoinDate.Value.Date), ("@address", this.txtAddress.Text.Trim()), ("@id", this.txtEmployeeId.Text));
                    result2 = db.ExecuteDMLQuery("UPDATE UserInformation SET FullName = @name WHERE UserID = @id;", ("@name", this.txtFullName.Text.Trim()), ("@id", this.txtEmployeeId.Text));
                    if (this.txtPassword.Text.Length > 0)
                    {
                        db.ExecuteDMLQuery("UPDATE UserInformation SET Password = @password WHERE UserID = @id;", ("@password", PasswordHasher.Hash(this.txtPassword.Text)), ("@id", this.txtEmployeeId.Text));
                    }
                });
                if (result1+result2 == 2)
                {
                    MessageBox.Show("Employee Information Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to Update Employee Information!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show($"ERROR: {exception.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormUpdateEmployeeInfo_Load(object sender, EventArgs e)
        {
            try
            {
                this.picbEmployeePhoto.Image = ImageStore.Load("ImageEmployee", this.ImageName);
            }
            catch (Exception)
            {
                // Handle error silently
            }

        }
    }
}
