using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuantumBitsComputerShopManagementSystem
{
    /// <summary>Gives every page the same look. Call Apply after InitializeComponent.</summary>
    internal static class Theme
    {
        private static readonly Color Navy = Color.FromArgb(15, 23, 42);
        private static readonly Color Blue = Color.FromArgb(37, 99, 235);
        private static readonly Color Red = Color.FromArgb(220, 38, 38);
        private static readonly Color Page = Color.FromArgb(241, 245, 249);
        private static readonly Color Line = Color.FromArgb(226, 232, 240);
        private static readonly Color Ink = Color.FromArgb(30, 41, 59);
        private static readonly Color Muted = Color.FromArgb(100, 116, 139);

        public static void Apply(Form form)
        {
            form.BackColor = Page;
            StyleChildren(form);
        }

        private static void StyleChildren(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control.Name == "panelLeftDashboard")
                {
                    StyleSidebar(control);
                    continue;
                }

                if (control.Name == "panelComponnet")
                {
                    control.BackColor = Color.White;
                    if (parent.Width > 1100)
                    {
                        // Line the card up with the table below it.
                        control.SetBounds(216, 12, 724, Math.Min(control.Height, 292));
                    }
                }
                else if (control is Panel && control.Dock == DockStyle.Bottom)
                {
                    control.BackColor = Page;
                    control.Padding = new Padding(16, 0, 12, 12);
                }

                if (control is DataGridView grid)
                {
                    StyleGrid(grid);
                }
                else if (control is Button button)
                {
                    StyleButton(button);
                }
                else if (control is Label label && label.Parent.Name == "panelComponnet" && label.Font.Size > 12)
                {
                    // Small field captions that do not touch the boxes.
                    label.Font = new Font("Segoe UI", 10F);
                    label.ForeColor = Muted;
                    label.BackColor = Color.Transparent;
                    label.Top += 2;
                }
                else if (control is TextBox || control is ComboBox || control is NumericUpDown || control is DateTimePicker)
                {
                    float size = control is TextBox ? control.Font.Size - 1F : control.Font.Size - 1.5F;
                    control.Font = new Font("Segoe UI", Math.Max(9.75F, size - 1F));
                    control.ForeColor = Ink;
                }
                else if (control is PictureBox picture && picture.Width > 100)
                {
                    picture.BackColor = Color.White;
                    picture.Paint += DrawEmptyPhoto;
                }

                StyleChildren(control);
            }
        }

        private static void StyleSidebar(Control sidebar)
        {
            sidebar.BackColor = Navy;
            foreach (Control control in sidebar.Controls)
            {
                if (control is Button button)
                {
                    bool active = button.BackColor.A == 255 && button.BackColor != Color.White;
                    button.BackColor = active ? Blue : Navy;
                    button.ForeColor = active ? Color.White : Color.FromArgb(203, 213, 225);
                    button.Font = new Font("Segoe UI", 12F, active ? FontStyle.Bold : FontStyle.Regular);
                    button.Padding = new Padding(14, 0, 0, 0);
                    button.FlatAppearance.MouseOverBackColor = active ? Blue : Color.FromArgb(30, 41, 59);
                    button.FlatAppearance.MouseDownBackColor = Blue;
                }
                else if (control is Label)
                {
                    control.BackColor = Color.Transparent;
                    control.ForeColor = Color.White;
                }
                else if (control is PictureBox picture)
                {
                    if (picture.Name == "picbAdmin")
                    {
                        picture.Image = ImageStore.Load("ImageEmployee", "Default.png");
                    }
                    control.BackColor = Color.Transparent;
                }
            }
        }

        private static void StyleButton(Button button)
        {
            bool danger = button.Text.StartsWith("Delete") || button.Text.StartsWith("Remove");
            bool light = button.Text == "Clear" || button.Text == "Reset" || button.Text == "Cancel"
                || button.Text.StartsWith("Show Details") || button.Text.StartsWith("Refresh") || button.Text.StartsWith("Load");

            Color color = danger ? Red : light ? Color.White : Blue;
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.BackColor = color;
            button.ForeColor = light ? Ink : Color.White;
            button.Font = new Font("Segoe UI", button.Height >= 40 ? 11.25F : 9.75F, FontStyle.Bold);
            button.FlatAppearance.BorderSize = light ? 1 : 0;
            if (light)
            {
                button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            }
            button.FlatAppearance.MouseOverBackColor = light ? Page : ControlPaint.Dark(color, 0.02F);
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Line;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.AllowUserToResizeRows = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 46;

            DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = Navy;
            header.SelectionBackColor = Navy;
            header.ForeColor = Color.White;
            header.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            header.Alignment = DataGridViewContentAlignment.MiddleLeft;
            header.WrapMode = DataGridViewTriState.True;

            Font font = new Font("Segoe UI", 9.25F);
            foreach (DataGridViewCellStyle style in new[] { grid.DefaultCellStyle, grid.RowsDefaultCellStyle })
            {
                style.Font = font;
                style.BackColor = Color.White;
                style.ForeColor = Ink;
                style.SelectionBackColor = Color.FromArgb(219, 234, 254);
                style.SelectionForeColor = Ink;
            }
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                if (column.Name.EndsWith("Price") || column.Name == "Revenue" || column.Name == "Discount")
                {
                    column.DefaultCellStyle.Format = column.Name == "Discount" ? "$#,0.00" : "$#,0";
                }
            }
        }

        private static void DrawEmptyPhoto(object sender, PaintEventArgs e)
        {
            PictureBox picture = (PictureBox)sender;
            if (picture.Image == null)
            {
                TextRenderer.DrawText(e.Graphics, "No photo selected", new Font("Segoe UI", 10F), picture.ClientRectangle, Muted);
            }
        }

        /// <summary>Shows a small photo at the start of each row.</summary>
        public static void AddPhotoColumn(DataGridView grid, string folder)
        {
            Dictionary<string, Image> cache = new Dictionary<string, Image>();
            DataGridViewImageColumn column = new DataGridViewImageColumn
            {
                Name = "PhotoThumbnail",
                HeaderText = "",
                Width = 58,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                ReadOnly = true
            };
            column.DefaultCellStyle.Padding = new Padding(3);
            column.DefaultCellStyle.NullValue = null;
            grid.Columns.Add(column); // Added last so the other column numbers stay the same
            column.DisplayIndex = 0;

            grid.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != column.Index || !(grid.Rows[e.RowIndex].DataBoundItem is DataRowView row))
                {
                    return;
                }

                string fileName = row["ImageLocation"].ToString();
                if (!cache.TryGetValue(fileName, out Image photo))
                {
                    try
                    {
                        using (Image full = ImageStore.Load(folder, fileName))
                        {
                            photo = full == null ? null : new Bitmap(full, new Size(120, Math.Max(1, 120 * full.Height / full.Width)));
                        }
                    }
                    catch (Exception exception) when (exception is IOException || exception is ArgumentException)
                    {
                        photo = null; // An unreadable photo must not stop the table from showing
                    }
                    cache[fileName] = photo;
                }
                e.Value = photo;
                e.FormattingApplied = true;
            };
            grid.Disposed += (sender, e) =>
            {
                foreach (Image photo in cache.Values)
                {
                    photo?.Dispose();
                }
            };
        }

        /// <summary>Gives a list view the same dark headings as the tables.</summary>
        public static void StyleList(ListView list)
        {
            list.OwnerDraw = true;
            list.GridLines = false;
            list.BorderStyle = BorderStyle.None;
            list.Font = new Font("Segoe UI", 9.25F);
            list.ForeColor = Ink;
            list.SmallImageList = new ImageList { ImageSize = new Size(1, 34) }; // Makes the rows taller
            list.DrawColumnHeader += (sender, e) =>
            {
                using (SolidBrush brush = new SolidBrush(Navy))
                using (Font font = new Font("Segoe UI", 9F, FontStyle.Bold))
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                    TextRenderer.DrawText(e.Graphics, e.Header.Text, font, e.Bounds, Color.White, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            };
            list.DrawSubItem += (sender, e) =>
            {
                Color back = e.Item.Selected ? Color.FromArgb(219, 234, 254) : e.ItemIndex % 2 == 0 ? Color.White : Color.FromArgb(248, 250, 252);
                using (SolidBrush brush = new SolidBrush(back))
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                }
                TextRenderer.DrawText(e.Graphics, e.SubItem.Text, list.Font, e.Bounds, Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            };
        }
    }
}
