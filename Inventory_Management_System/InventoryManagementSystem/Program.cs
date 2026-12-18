using System;
using System.Windows.Forms;
namespace InventoryManagementSystem
{
    static class Program
    {
        [STAThread]
        static int Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try { DatabaseHelper.Initialize(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Database connection", MessageBoxButtons.OK, MessageBoxIcon.Error); return 2; }
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                    Application.Run(new MainForm(login.Username));
            }
            return 0;
        }
    }
}
