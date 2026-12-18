using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace InventoryManagementSystem
{
    public class MainForm : Form
    {
        private readonly DataGridView grid = new DataGridView();
        private readonly TextBox txtSearch = new TextBox { Width = 225, TabIndex = 1 };
        private readonly ComboBox cmbField = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150, TabIndex = 0 };
        private readonly ComboBox cmbFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 165, TabIndex = 2 };
        private readonly Label count = Ui.Label("", 10, true);
        private readonly Label lowCount = Ui.Label("", 12, true);
        private readonly Label expiryCount = Ui.Label("", 12, true);
        private bool ready;
        private static readonly string[] Fields = { "ProductCode", "ProductName", "Category" };
        private static readonly string[] Filters = { "", "low", "expiry" };

        public MainForm(string username)
        {
            Ui.Style(this); Text = "Inventory Management System"; Size = new Size(1200, 720); MinimumSize = new Size(1060, 550); KeyPreview = true;
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(20) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 102)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

            var header = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Ui.Navy, Padding = new Padding(16, 8, 10, 0), FlowDirection = FlowDirection.TopDown, WrapContents = false };
            var heading = Ui.Label("Inventory Management", 22, true); heading.ForeColor = Color.White; header.Controls.Add(heading);
            var user = Ui.Label("Signed in as " + username + "   |   Al-Aqsa University"); user.ForeColor = Color.LightGray; header.Controls.Add(user);
            root.Controls.Add(header, 0, 0);

            var alerts = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0), WrapContents = false };
            lowCount.ForeColor = Color.FromArgb(151, 91, 2); expiryCount.ForeColor = Ui.Red;
            alerts.Controls.Add(AlertCard(lowCount, "Quantity " + InventoryAlerts.LowStockLimit + " or less"));
            alerts.Controls.Add(AlertCard(expiryCount, "Expired or due within " + InventoryAlerts.ExpiryWarningDays + " days"));
            root.Controls.Add(alerts, 0, 1);

            var tools = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0), WrapContents = true };
            cmbField.Items.AddRange(new object[] {"Product code", "Product name", "Category"}); cmbField.SelectedIndex = 1;
            cmbFilter.Items.AddRange(new object[] {"All products", "Low stock", "Expiry alerts"}); cmbFilter.SelectedIndex = 0;
            tools.Controls.Add(Field("Search by", cmbField)); tools.Controls.Add(Field("Search", txtSearch)); tools.Controls.Add(Field("Filter", cmbFilter));
            var add = Ui.Button("+ Add product (Ctrl+N)", Ui.Teal); add.TabIndex = 3; add.Click += (s,e) => AddProduct(); tools.Controls.Add(Field("Action", add));
            var edit = Ui.Button("Edit selected", Ui.Navy); edit.TabIndex = 4; edit.Click += (s,e) => EditSelected(); tools.Controls.Add(Field("Action", edit));
            root.Controls.Add(tools, 0, 2);
            grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White; grid.BorderStyle = BorderStyle.FixedSingle; grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoGenerateColumns = false; grid.RowTemplate.Height = 31; grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 44; grid.ColumnHeadersDefaultCellStyle.BackColor = Ui.Navy; grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 231, 235); grid.DefaultCellStyle.SelectionForeColor = Ui.Navy;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246,249,251); grid.TabIndex = 5;
            Column("ProductCode","Code",75); Column("ProductName","Product",135); Column("Category","Category",100); Column("Quantity","Qty",56);
            Column("PurchasePrice","Buy price",80,"N2"); Column("SalePrice","Sell price",80,"N2");
            Column("AddedDate","Added",95,"dd/MM/yyyy"); Column("ExpiryDate","Expiry",95,"dd/MM/yyyy"); Column("Status","Status",80);
            grid.Columns["ExpiryDate"].DefaultCellStyle.NullValue = "—";
            grid.CellDoubleClick += (s,e) => { if (e.RowIndex >= 0) { grid.CurrentCell = grid.Rows[e.RowIndex].Cells[0]; EditSelected(); } };
            grid.CellFormatting += FormatAlertCell;
            root.Controls.Add(grid, 0, 3);
            var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 0) };
            footer.Controls.Add(count); footer.Controls.Add(Ui.Label("   Double-click a product to edit or delete it.")); root.Controls.Add(footer, 0, 4);
            Controls.Add(root);
            txtSearch.TextChanged += (s,e) => RefreshData(); cmbField.SelectedIndexChanged += (s,e) => RefreshData(); cmbFilter.SelectedIndexChanged += (s,e) => RefreshData();
            KeyDown += (s,e) => { if (e.Control && e.KeyCode == Keys.N) { e.SuppressKeyPress = true; AddProduct(); } };
            Shown += (s,e) => { ready = true; RefreshData(); };
        }

        private Panel AlertCard(Label title, string subtitle)
        {
            var p = new Panel { Size = new Size(310, 54), BackColor = Color.White, Margin = new Padding(0,0,12,0) };
            title.Location = new Point(12, 1); p.Controls.Add(title);
            var l = Ui.Label(subtitle, 9); l.Location = new Point(12, 28); l.ForeColor = Ui.Muted; p.Controls.Add(l); return p;
        }
        private static Control Field(string name, Control control)
        {
            var p = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = new Padding(0,0,12,0) };
            p.Controls.Add(Ui.Label(name,9)); p.Controls.Add(control); return p;
        }
        private void Column(string property, string header, float width, string format = null)
        {
            var c = new DataGridViewTextBoxColumn { Name = property, DataPropertyName = property, HeaderText = header, FillWeight = width, MinimumWidth = 45, SortMode = DataGridViewColumnSortMode.Automatic };
            if (format != null) c.DefaultCellStyle.Format = format;
            grid.Columns.Add(c);
        }
        private void RefreshData()
        {
            if (!ready) return;
            try
            {
                grid.DataSource = DatabaseHelper.GetProducts(Fields[cmbField.SelectedIndex], txtSearch.Text, Filters[cmbFilter.SelectedIndex]);
                // Counters show all inventory, not just current search results.
                lowCount.Text = DatabaseHelper.GetProducts("ProductName", "", "low").Rows.Count + " low-stock products";
                expiryCount.Text = DatabaseHelper.GetProducts("ProductName", "", "expiry").Rows.Count + " expiry alerts";
                count.Text = grid.Rows.Count + " product(s) shown";
            }
            catch (Exception ex) { Ui.Error(ex.Message); }
        }
        private void FormatAlertCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            string col = grid.Columns[e.ColumnIndex].Name;
            if (col == "Quantity" && InventoryAlerts.IsLowStock(Convert.ToInt32(e.Value)))
            { e.CellStyle.BackColor = Color.FromArgb(255, 226, 169); e.CellStyle.ForeColor = Color.FromArgb(105, 64, 4); }
            if (col == "ExpiryDate")
            {
                DateTime expiry = Convert.ToDateTime(e.Value);
                if (InventoryAlerts.IsExpiring(expiry, DateTime.Today))
                {
                    e.CellStyle.BackColor = expiry.Date < DateTime.Today ? Color.FromArgb(250, 195, 195) : Color.FromArgb(255, 226, 169);
                    e.CellStyle.ForeColor = Ui.Navy;
                    grid.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = InventoryAlerts.ExpiryLabel(expiry, DateTime.Today);
                }
            }
        }
        private void AddProduct()
        {
            using (var f = new AddProductForm()) if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
        }
        private void EditSelected()
        {
            if (grid.CurrentRow == null) { Ui.Error("Select a product first."); return; }
            try
            {
                var selected = DatabaseHelper.GetProduct(Convert.ToString(grid.CurrentRow.Cells["ProductCode"].Value));
                if (selected == null) { RefreshData(); return; }
                using (var f = new EditProductForm(selected)) if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
            }
            catch (Exception ex) { Ui.Error(ex.Message); }
        }
    }
}
