using System.Drawing;
using System.Windows.Forms;
namespace InventoryManagementSystem
{
    internal static class Ui
    {
        public static readonly Color Navy = Color.FromArgb(22, 40, 58);
        public static readonly Color Teal = Color.FromArgb(0, 119, 111);
        public static readonly Color Background = Color.FromArgb(239, 244, 247);
        public static readonly Color Muted = Color.FromArgb(83, 101, 115);
        public static readonly Color Red = Color.FromArgb(173, 53, 51);
        public static void Style(Form form)
        {
            form.Font = new Font("Segoe UI", 10);
            form.BackColor = Background;
            form.ForeColor = Navy;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.AutoScaleMode = AutoScaleMode.Font;
        }
        public static Label Label(string caption, float size = 10, bool bold = false)
        {
            return new Label { Text = caption, AutoSize = true, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = Navy, Margin = new Padding(0, 4, 0, 4) };
        }
        public static Button Button(string caption, Color color)
        {
            var b = new Button { Text = caption, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, AutoSize = true, Padding = new Padding(12, 0, 12, 0), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }
        public static void Error(string message) { MessageBox.Show(message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
