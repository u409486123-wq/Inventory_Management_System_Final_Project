using System;
namespace InventoryManagementSystem
{
    public class AddProductForm : ProductEditorForm
    {
        public AddProductForm() : base(false)
        {
            btnSave.Click += (s,e) =>
            {
                try
                {
                    Product p = ReadProduct();
                    if (DatabaseHelper.GetProduct(p.ProductCode) != null) { Ui.Error("Product code already exists."); return; }
                    DatabaseHelper.InsertProduct(p); Finish("Product added successfully.");
                }
                catch (Exception ex) { Ui.Error(ex.Message); }
            };
        }
    }
}
