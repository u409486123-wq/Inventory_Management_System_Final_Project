using System;
using System.Drawing;
using System.Windows.Forms;
namespace InventoryManagementSystem
{
    // Shared controls and validation keep Add and Edit consistent.
    public class ProductEditorForm : Form
    {
        protected readonly TextBox txtCode = new TextBox { MaxLength = 30 };
        protected readonly TextBox txtName = new TextBox { MaxLength = 100 };
        protected readonly TextBox txtCategory = new TextBox { MaxLength = 80 };
        protected readonly NumericUpDown numQuantity = new NumericUpDown { Minimum = 0, Maximum = 1000000, ThousandsSeparator = true };
        protected readonly NumericUpDown numPurchase = new NumericUpDown { DecimalPlaces = 2, Minimum = 0, Maximum = 10000000, ThousandsSeparator = true };
        protected readonly NumericUpDown numSale = new NumericUpDown { DecimalPlaces = 2, Minimum = 0, Maximum = 10000000, ThousandsSeparator = true };
        protected readonly DateTimePicker dtAdded = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
        protected readonly DateTimePicker dtExpiry = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true, Checked = false };
        protected readonly ComboBox cmbStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        protected readonly Button btnSave;
        protected readonly Button btnDelete;

        protected ProductEditorForm(bool edit)
        {
            Ui.Style(this); Text = edit ? "Edit product" : "Add product"; ClientSize = new Size(625, 540);
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(26,15,26,15), ColumnCount = 2, RowCount = 12 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175)); table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            for (int i = 0; i < 9; i++) table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); table.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            var title = Ui.Label(edit ? "Edit existing product" : "Add a new product", 20, true); table.Controls.Add(title,0,0); table.SetColumnSpan(title,2);
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive", "Damaged" }); cmbStatus.SelectedIndex = 0;
            AddRow(table,1,"Product code *",txtCode); AddRow(table,2,"Product name *",txtName);
            AddRow(table,3,"Category *",txtCategory); AddRow(table,4,"Quantity",numQuantity);
            AddRow(table,5,"Purchase price",numPurchase); AddRow(table,6,"Sale price",numSale);
            AddRow(table,7,"Date added",dtAdded); AddRow(table,8,"Expiry date (optional)",dtExpiry); AddRow(table,9,"Status",cmbStatus);
            var hint = Ui.Label("Uncheck the expiry date for non-perishable items.", 9); hint.ForeColor = Ui.Muted;
            table.Controls.Add(hint,0,10); table.SetColumnSpan(hint,2);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
            btnSave = Ui.Button(edit ? "Update" : "Save product", Ui.Teal); btnSave.TabIndex = 9;
            var cancel = Ui.Button("Cancel", Ui.Muted); cancel.DialogResult = DialogResult.Cancel; cancel.TabIndex = 11;
            btnDelete = Ui.Button("Delete", Ui.Red); btnDelete.TabIndex = 10; btnDelete.Visible = edit;
            actions.Controls.Add(btnSave); actions.Controls.Add(cancel); actions.Controls.Add(btnDelete);
            table.Controls.Add(actions,0,11); table.SetColumnSpan(actions,2);
            Controls.Add(table); AcceptButton = btnSave; CancelButton = cancel;
        }
        private static void AddRow(TableLayoutPanel table, int row, string label, Control field)
        {
            var l = Ui.Label(label); l.Anchor = AnchorStyles.Left; table.Controls.Add(l,0,row);
            field.Anchor = AnchorStyles.Left | AnchorStyles.Right; field.TabIndex = row - 1; table.Controls.Add(field,1,row);
        }
        protected void LoadProduct(Product p)
        {
            txtCode.Text = p.ProductCode; txtName.Text = p.ProductName; txtCategory.Text = p.Category;
            numQuantity.Value = p.Quantity; numPurchase.Value = p.PurchasePrice; numSale.Value = p.SalePrice;
            dtAdded.Value = p.AddedDate; dtExpiry.Value = p.ExpiryDate ?? DateTime.Today; dtExpiry.Checked = p.ExpiryDate.HasValue;
            cmbStatus.SelectedItem = p.Status; if (cmbStatus.SelectedIndex < 0) cmbStatus.SelectedIndex = 0;
        }
        protected Product ReadProduct()
        {
            if (String.IsNullOrWhiteSpace(txtCode.Text) || String.IsNullOrWhiteSpace(txtName.Text) || String.IsNullOrWhiteSpace(txtCategory.Text))
                throw new ArgumentException("Enter product code, name and category.");
            if (dtExpiry.Checked && dtExpiry.Value.Date < dtAdded.Value.Date)
                throw new ArgumentException("Expiry date cannot precede the date added.");
            return new Product { ProductCode = txtCode.Text.Trim(), ProductName = txtName.Text.Trim(), Category = txtCategory.Text.Trim(),
                Quantity = (int)numQuantity.Value, PurchasePrice = numPurchase.Value, SalePrice = numSale.Value,
                AddedDate = dtAdded.Value.Date, ExpiryDate = dtExpiry.Checked ? (DateTime?)dtExpiry.Value.Date : null, Status = Convert.ToString(cmbStatus.SelectedItem) };
        }
        protected void Finish(string message)
        {
            MessageBox.Show(message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK; Close();
        }
    }
}
