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
    public partial class FormEmployee : Form
    {
        private FormLogin FLogin { get; set; }
        private FormProductDetails FProductDetails { get; set; }
        private FormSalesHistory FSalesHistory { get; set; }
        private FormSupplier FSupplier { get; set; }
        private FormUpdateEmployeeInfo FUpdateEmployeeInfo { get; set; }
        private DataAccess db = new DataAccess();
        private string ImgLocation { get; set; }

        public FormEmployee()
        {
            InitializeComponent();
            Theme.Apply(this);
            Theme.AddPhotoColumn(this.dgvEmployeeDetails, "ImageEmployee");
        }

        public FormEmployee(FormLogin formLogin)
        {
            InitializeComponent();
            Theme.Apply(this);
            Theme.AddPhotoColumn(this.dgvEmployeeDetails, "ImageEmployee");
            this.FLogin = formLogin;
        }

        public FormEmployee(FormLogin fLogin, FormProductDetails fProductDetails, FormSalesHistory fSalesHistory, FormSupplier fSupplier)
        {
            InitializeComponent();
            Theme.Apply(this);
            Theme.AddPhotoColumn(this.dgvEmployeeDetails, "ImageEmployee");
            this.FLogin = fLogin;
            this.FProductDetails = fProductDetails;
            this.FSalesHistory = fSalesHistory;
            this.FSupplier = fSupplier;
        }

        public static void LogOutWarning(Form currentForm, Form loginForm)
        {
            DialogResult dialogResult = MessageBox.Show($"Are you sure you want to Logout?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return; 
            }
            FormEmployee.SwitchForm(currentForm, loginForm);
        }

        public static string UploadPhoto(PictureBox pb)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pb.Image = ImageStore.LoadFile(ofd.FileName);
                return ofd.FileName;
            }

            return "";
        }

        // The ID of the user who is signed in (used by "Change Password").
        public static string CurrentUserId { get; set; }

        public static void ShowChangePassword(Form owner)
        {
            using (FormChangePassword form = new FormChangePassword(CurrentUserId))
            {
                form.ShowDialog(owner);
            }
        }

        // Treats % _ and [ as normal characters in a LIKE search.
        public static string LikePattern(string text)
        {
            return "%" + text.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
        }

        public static void SwitchForm(Form currentForm, Form nextForm)
        {
            currentForm.Visible = false;
            nextForm.Visible = true;
        }

        private void btnProductDetails_Click(object sender, EventArgs e)
        {
            this.FProductDetails = new FormProductDetails(this.FLogin, this, this.FSalesHistory, this.FSupplier);
            FormEmployee.SwitchForm(this, this.FProductDetails);
        }

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            this.FSalesHistory = new FormSalesHistory(this.FLogin, this, this.FProductDetails, this.FSupplier);
            FormEmployee.SwitchForm(this, this.FSalesHistory);
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            this.FSupplier = new FormSupplier(this.FLogin, this, this.FProductDetails, this.FSalesHistory);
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

        private void FormEmployee_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormEmployee.SwitchForm(this, this.FLogin);
        }

        public void PopulateDataGridView()
        {
            DataSet dS = db.ExecuteQuery("SELECT * FROM EmployeeDetails;");
            this.dgvEmployeeDetails.AutoGenerateColumns = false;
            this.dgvEmployeeDetails.DataSource = dS.Tables[0];
            this.dgvEmployeeDetails.ClearSelection();
        }

        private void SearchEmployee()
        {
            DataSet dS = db.ExecuteQuery("SELECT * FROM EmployeeDetails WHERE EmployeeID LIKE @q OR FullName LIKE @q OR Phone LIKE @q;", ("@q", LikePattern(this.txtSearchBox.Text)));
            this.dgvEmployeeDetails.AutoGenerateColumns = false;
            this.dgvEmployeeDetails.DataSource = dS.Tables[0];
        }

        private void ClearAllFields()
        {
            this.txtEmployeeId.Clear();
            this.txtFullName.Clear();
            this.txtEmail.Clear();
            this.txtPhone.Clear();
            this.cmbGender.SelectedIndex = -1;
            this.txtAddress.Clear();
            this.txtPassword.Clear();
            this.txtSearchBox.Clear();
            this.picbEmployeePhoto.Image = null;
            this.ImgLocation = null;
        }

        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtEmployeeId.Text) || string.IsNullOrEmpty(this.txtFullName.Text) || string.IsNullOrEmpty(this.txtEmail.Text) || string.IsNullOrEmpty(this.txtPhone.Text) || string.IsNullOrEmpty(this.cmbGender.Text) || string.IsNullOrEmpty(this.txtAddress.Text) || string.IsNullOrEmpty(this.txtPassword.Text))
            {
                MessageBox.Show("Please fill all fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        public static void NumericValueOnly(KeyPressEventArgs e, String text)
        {
            char ch = e.KeyChar;
            if (char.IsDigit(ch) || ch == 8)
            {
                if (text.Length >= 11 && ch != 8)
                {
                    e.Handled = true;
                }
                else
                {
                    e.Handled = false;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void FormEmployee_Load(object sender, EventArgs e)
        {
            PopulateDataGridView();
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            PopulateDataGridView();
        }

        private void txtSearchBox_TextChanged(object sender, EventArgs e)
        {
            SearchEmployee();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchEmployee();
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            NumericValueOnly(e, this.txtPhone.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAllFields();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToSave())
                {
                    return;
                }

                DataAccess db = new DataAccess();
                int result1 = 0;
                int result2 = 0;
                db.RunInTransaction(() =>
                {
                    result1 = db.ExecuteDMLQuery("INSERT INTO EmployeeDetails(EmployeeID, FullName, Email, Phone, Gender, JoinDate, Address, ImageLocation) VALUES(@id, @name, @email, @phone, @gender, @joinDate, @address, 'Default.png');",
                        ("@id", this.txtEmployeeId.Text.Trim()), ("@name", this.txtFullName.Text.Trim()), ("@email", this.txtEmail.Text.Trim()), ("@phone", this.txtPhone.Text), ("@gender", this.cmbGender.Text), ("@joinDate", this.dtpJoinDate.Value.Date), ("@address", this.txtAddress.Text.Trim()));
                    result2 = db.ExecuteDMLQuery("INSERT INTO UserInformation(UserID, FullName, Role, Password, ImageLocation) VALUES(@id, @name, 'employee', @password, 'Default.png');",
                        ("@id", this.txtEmployeeId.Text.Trim()), ("@name", this.txtFullName.Text.Trim()), ("@password", PasswordHasher.Hash(this.txtPassword.Text)));
                });
                if (result1+result2 == 2)
                {
                    MessageBox.Show("Employee Details Saved Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Save Image
                    if (!string.IsNullOrEmpty(this.ImgLocation))
                    {
                        try
                        {
                            string id = this.txtEmployeeId.Text.Trim();
                            string fileName = ImageStore.Save("ImageEmployee", id, this.ImgLocation);
                            db.ExecuteDMLQuery("UPDATE EmployeeDetails SET ImageLocation = @image WHERE EmployeeID = @id; UPDATE UserInformation SET ImageLocation = @image WHERE UserID = @id;", ("@image", fileName), ("@id", id));
                            this.ImgLocation = null;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Image Save Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }


                    PopulateDataGridView();
                    ClearAllFields();
                }
                else
                {
                    MessageBox.Show("Failed to Save Employee Details!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show($"ERROR: {exception.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvEmployeeDetails_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvEmployeeDetails.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a row to update!", "Error", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string employeeId = this.dgvEmployeeDetails.CurrentRow.Cells[0].Value.ToString();
                string fullName = this.dgvEmployeeDetails.CurrentRow.Cells[1].Value.ToString();
                string email = this.dgvEmployeeDetails.CurrentRow.Cells[2].Value.ToString();
                string employeePhone = this.dgvEmployeeDetails.CurrentRow.Cells[3].Value.ToString();
                string gender = this.dgvEmployeeDetails.CurrentRow.Cells[4].Value.ToString();
                string joinDate = this.dgvEmployeeDetails.CurrentRow.Cells[5].Value.ToString();
                string address = this.dgvEmployeeDetails.CurrentRow.Cells[6].Value.ToString();
                string imgName = this.dgvEmployeeDetails.CurrentRow.Cells[7].Value.ToString();

                this.FUpdateEmployeeInfo = new FormUpdateEmployeeInfo(this, employeeId, fullName, email, employeePhone,
                    gender, joinDate, address, imgName);
                SwitchForm(this, this.FUpdateEmployeeInfo);
            }
            catch (Exception exception)
            {
                MessageBox.Show($"ERROR: {exception.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (this.dgvEmployeeDetails.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please select a row to delete!", "No row selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult dialogResult = MessageBox.Show($"Are you sure you want to delete this {this.dgvEmployeeDetails.CurrentRow.Cells[1].Value.ToString()}?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    string id = this.dgvEmployeeDetails.CurrentRow.Cells[0].Value.ToString();
                    string name = this.dgvEmployeeDetails.CurrentRow.Cells[1].Value.ToString();
                    db.RunInTransaction(() =>
                    {
                        db.ExecuteDMLQuery("DELETE FROM EmployeeDetails WHERE EmployeeID = @id;", ("@id", id));
                        db.ExecuteDMLQuery("DELETE FROM UserInformation WHERE UserID = @id AND Role = 'employee';", ("@id", id));
                    });
                    MessageBox.Show($"{name} Information deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PopulateDataGridView();
                }
                catch (Exception exception)
                {
                    MessageBox.Show($"ERROR: {exception.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnUploadPhoto_Click(object sender, EventArgs e)
        {
            this.ImgLocation = FormEmployee.UploadPhoto(this.picbEmployeePhoto);
        }
    }
}