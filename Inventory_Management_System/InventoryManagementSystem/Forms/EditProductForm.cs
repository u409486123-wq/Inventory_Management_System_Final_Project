using System;
using System.Windows.Forms;
namespace InventoryManagementSystem
{
    public class EditProductForm : ProductEditorForm
    {
        private readonly string originalCode;
        public EditProductForm(Product product) : base(true)
        {
            originalCode = product.ProductCode; LoadProduct(product);
            btnSave.Click += (s,e) =>
            {
                try
                {
                    Product p = ReadProduct();
                    if (!String.Equals(originalCode, p.ProductCode, StringComparison.OrdinalIgnoreCase) && DatabaseHelper.GetProduct(p.ProductCode) != null)
                    { Ui.Error("Product code already exists."); return; }
                    if (MessageBox.Show("Save these changes?", "Confirm update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    DatabaseHelper.UpdateProduct(originalCode, p); Finish("Product updated successfully.");
                }
                catch (Exception ex) { Ui.Error(ex.Message); }
            };
            btnDelete.Click += (s,e) =>
            {
                if (MessageBox.Show("Permanently delete this product?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                try { DatabaseHelper.DeleteProduct(originalCode); Finish("Product deleted successfully."); }
                catch (Exception ex) { Ui.Error(ex.Message); }
            };
        }
    }
}
