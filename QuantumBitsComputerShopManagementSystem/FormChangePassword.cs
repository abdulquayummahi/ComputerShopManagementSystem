using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuantumBitsComputerShopManagementSystem
{
    /// <summary>Lets the signed-in user change their own password.</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class FormChangePassword : Form
    {
        private readonly string userId;
        private readonly TextBox txtCurrent;
        private readonly TextBox txtNew;
        private readonly TextBox txtConfirm;

        public FormChangePassword(string userId)
        {
            this.userId = userId;
            this.Text = "Change Password";
            this.Font = new Font("Microsoft Sans Serif", 12F);
            this.BackColor = Color.White;
            this.ClientSize = new Size(380, 310);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            this.txtCurrent = AddField("Current Password", 20);
            this.txtNew = AddField("New Password (at least 8 characters)", 90);
            this.txtConfirm = AddField("Confirm New Password", 160);

            Button btnSave = new Button
            {
                Text = "Save",
                Location = new Point(30, 245),
                Size = new Size(320, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(12, 20, 66),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSave.Click += btnSave_Click;
            this.Controls.Add(btnSave);
            this.AcceptButton = btnSave;
        }

        private TextBox AddField(string caption, int top)
        {
            this.Controls.Add(new Label { Text = caption, Location = new Point(27, top), AutoSize = true });
            TextBox box = new TextBox { Location = new Point(30, top + 25), Width = 320, UseSystemPasswordChar = true };
            this.Controls.Add(box);
            return box;
        }

        private void Warn(string message)
        {
            MessageBox.Show(message, "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txtNew.Text.Length < 8)
                {
                    Warn("The new password must have at least 8 characters.");
                    return;
                }
                if (this.txtNew.Text != this.txtConfirm.Text)
                {
                    Warn("The new passwords do not match.");
                    return;
                }

                DataAccess db = new DataAccess();
                DataTable user = db.ExecuteQueryTable("SELECT Password FROM UserInformation WHERE UserID = @id;", ("@id", this.userId));
                if (user.Rows.Count == 0 || !PasswordHasher.Verify(this.txtCurrent.Text, user.Rows[0][0].ToString()))
                {
                    Warn("The current password is wrong.");
                    return;
                }

                db.ExecuteDMLQuery("UPDATE UserInformation SET Password = @password WHERE UserID = @id;",
                    ("@password", PasswordHasher.Hash(this.txtNew.Text)), ("@id", this.userId));
                MessageBox.Show("Password changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show($"ERROR: {exception.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
