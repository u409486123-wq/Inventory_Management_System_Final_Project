using System;
using System.Drawing;
using System.Windows.Forms;
namespace InventoryManagementSystem
{
    public class LoginForm : Form
    {
        private readonly TextBox txtUsername = new TextBox { Width = 330, MaxLength = 50, TabIndex = 0 };
        private readonly TextBox txtPassword = new TextBox { Width = 330, UseSystemPasswordChar = true, MaxLength = 100, TabIndex = 1 };
        public string Username { get; private set; }

        public LoginForm()
        {
            Ui.Style(this); Text = "Inventory Management | Sign in";
            ClientSize = new Size(450, 397); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;
            var header = new Panel { Dock = DockStyle.Top, Height = 105, BackColor = Ui.Navy };
            var title = Ui.Label("Inventory Management", 22, true); title.ForeColor = Color.White; title.Location = new Point(30, 20);
            var sub = Ui.Label("Al-Aqsa University  /  Visual Programming", 10); sub.ForeColor = Color.LightGray; sub.Location = new Point(32, 65);
            header.Controls.Add(title); header.Controls.Add(sub);
            var body = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(58, 20, 30, 20) };
            body.Controls.Add(Ui.Label("Sign in", 18, true)); body.Controls.Add(Ui.Label("Username")); body.Controls.Add(txtUsername);
            body.Controls.Add(Ui.Label("Password")); body.Controls.Add(txtPassword);
            var show = new CheckBox { Text = "Show password", AutoSize = true, TabIndex = 2 };
            show.CheckedChanged += (s,e) => txtPassword.UseSystemPasswordChar = !show.Checked; body.Controls.Add(show);
            var login = Ui.Button("Sign in", Ui.Teal); login.Width = 330; login.TabIndex = 3; login.Margin = new Padding(0,12,0,0);
            login.Click += Login; body.Controls.Add(login); AcceptButton = login;
            Controls.Add(body); Controls.Add(header); Shown += (s,e) => txtUsername.Focus();
        }

        private void Login(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtUsername.Text) || String.IsNullOrEmpty(txtPassword.Text))
            { Ui.Error("Enter both username and password."); return; }
            try
            {
                if (!DatabaseHelper.Authenticate(txtUsername.Text.Trim(), txtPassword.Text))
                { Ui.Error("Incorrect username or password."); txtPassword.Clear(); txtPassword.Focus(); return; }
                Username = txtUsername.Text.Trim(); DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { Ui.Error(ex.Message); }
        }
    }
}
