using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MovieCatalog.Data;
using MovieCatalog.Helpers;

namespace MovieCatalog.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;
        private Panel pnlCard;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Кинопоиск — Авторизация";
            this.Size = new Size(480, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = AppTheme.DarkBg;
            this.Font = AppTheme.FontNormal;

            pnlCard = new Panel
            {
                Size = new Size(400, 460),
                Location = new Point(40, 70),
                BackColor = AppTheme.CardBg,
            };
            MakeRoundedPanel(pnlCard, 20);
            this.Controls.Add(pnlCard);

            var pnlHeader = new Panel
            {
                Size = new Size(400, 120),
                Location = new Point(0, 0),
                BackColor = AppTheme.Orange,
            };
            pnlCard.Controls.Add(pnlHeader);

            var lblLogo = new Label
            {
                Text = "🎬 КИНОПОИСК",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = AppTheme.White,
                AutoSize = false,
                Size = new Size(300, 50),
                Location = new Point(50, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblLogo);

            var lblSub = new Label
            {
                Text = "Каталог фильмов с оценками",
                Font = AppTheme.FontSmall,
                ForeColor = Color.FromArgb(255, 220, 180),
                AutoSize = false,
                Size = new Size(300, 25),
                Location = new Point(50, 80),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblSub);

            int y = 145;
            int lx = 30;
            int cw = 340;

            var lblLogin = new Label
            {
                Text = "ЛОГИН",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.LightGray,
                Location = new Point(lx, y),
                AutoSize = true
            };
            pnlCard.Controls.Add(lblLogin);
            y += 25;

            txtLogin = new TextBox
            {
                Location = new Point(lx, y),
                Size = new Size(cw, 38),
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = AppTheme.FontNormal,
                Text = "admin"
            };
            pnlCard.Controls.Add(txtLogin);
            y += 55;

            var lblPass = new Label
            {
                Text = "ПАРОЛЬ",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.LightGray,
                Location = new Point(lx, y),
                AutoSize = true
            };
            pnlCard.Controls.Add(lblPass);
            y += 25;

            txtPassword = new TextBox
            {
                Location = new Point(lx, y),
                Size = new Size(cw, 38),
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true,
                Font = AppTheme.FontNormal,
                Text = "admin123"
            };
            pnlCard.Controls.Add(txtPassword);
            y += 55;

            lblError = new Label
            {
                Text = "",
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.Red,
                Location = new Point(lx, y),
                Size = new Size(cw, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlCard.Controls.Add(lblError);
            y += 30;

            btnLogin = new Button
            {
                Text = "ВОЙТИ",
                Location = new Point(lx, y),
                Size = new Size(cw, 48),
                BackColor = AppTheme.Orange,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            pnlCard.Controls.Add(btnLogin);

            var lblHint = new Label
            {
                Text = "Тестовые: admin/admin123 | user/user123",
                Font = new Font("Segoe UI", 7),
                ForeColor = AppTheme.MidGray,
                Location = new Point(30, 560),
                Size = new Size(420, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblHint);

            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(null, null); };
            txtLogin.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) txtPassword.Focus(); };
        }

        private void MakeRoundedPanel(Panel panel, int radius)
        {
            var path = new GraphicsPath();
            int r2 = radius * 2;
            path.AddArc(0, 0, r2, r2, 180, 90);
            path.AddArc(panel.Width - r2, 0, r2, r2, 270, 90);
            path.AddArc(panel.Width - r2, panel.Height - r2, r2, r2, 0, 90);
            path.AddArc(0, panel.Height - r2, r2, r2, 90, 90);
            path.CloseAllFigures();
            panel.Region = new Region(path);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPassword.Text;

            var user = DataStore.GetUserByLogin(login, pass);

            if (user == null)
            {
                lblError.Text = "❌ Неверный логин или пароль";
                txtPassword.Clear();
                return;
            }
            DataStore.CurrentUser = user;
            var main = new MainForm();
            main.Show();
            this.Hide();
            main.FormClosed += (s2, e2) => { this.Close(); };
        }
    }
}