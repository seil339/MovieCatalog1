using MovieCatalog.Data;
using MovieCatalog.Helpers;
using System.Drawing;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class MainForm : Form
    {
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlUserInfo;
        private Label lblUserName;
        private Label lblUserRole;
        private Button btnHome, btnMovies, btnDirectors, btnRatings, btnSessions, btnStaff, btnLogout;
        private UserControl? currentContent = null;

        public MainForm()
        {
            InitializeComponent();
            InitializeSidebar();
            InitializeContentArea();
            ShowHome();
        }

        private void InitializeComponent()
        {
            this.Text = "Кинопоиск — Главная";
            this.Size = new Size(1400, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = AppTheme.DarkBg;
            this.Font = AppTheme.FontNormal;
            this.MinimumSize = new Size(1000, 700);
        }

        private void InitializeSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 260,
                BackColor = AppTheme.DarkBg
            };
            this.Controls.Add(pnlSidebar);

            pnlUserInfo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 140,
                BackColor = AppTheme.DarkBg
            };
            pnlSidebar.Controls.Add(pnlUserInfo);

            var lblLogo = new Label
            {
                Text = "🎬 КИНОПОИСК",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppTheme.Orange,
                Location = new Point(30, 20),
                AutoSize = true
            };
            pnlUserInfo.Controls.Add(lblLogo);

            lblUserName = new Label
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = AppTheme.White,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Location = new Point(30, 60),
                Width = 200,
                Height = 28
            };
            pnlUserInfo.Controls.Add(lblUserName);

            lblUserRole = new Label
            {
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = AppTheme.LightGray,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Location = new Point(30, 90),
                Width = 200,
                Height = 20
            };
            pnlUserInfo.Controls.Add(lblUserRole);

            UpdateUserInfo();

            var separator = new Panel
            {
                Dock = DockStyle.Top,
                Height = 2,
                BackColor = AppTheme.Orange
            };
            pnlSidebar.Controls.Add(separator);

            btnHome = CreateMenuButton("🏠  Главная");
            btnMovies = CreateMenuButton("🎬  Фильмы");
            btnDirectors = CreateMenuButton("🎥  Режиссёры");
            btnRatings = CreateMenuButton("⭐  Оценки");
            btnSessions = CreateMenuButton("📅  Сеансы");
            btnStaff = CreateMenuButton("👤  Сотрудники");

            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(btnMovies);
            pnlSidebar.Controls.Add(btnDirectors);
            pnlSidebar.Controls.Add(btnRatings);
            pnlSidebar.Controls.Add(btnSessions);
            pnlSidebar.Controls.Add(btnStaff);

            btnLogout = CreateMenuButton("🚪  Выйти");
            btnLogout.BackColor = AppTheme.OrangeDark;
            btnLogout.Click += (s, e) =>
            {
                var lf = new LoginForm();
                lf.Show();
                this.Close();
            };
            btnLogout.Dock = DockStyle.Bottom;
            pnlSidebar.Controls.Add(btnLogout);

            PositionSidebarElements();
            this.Resize += (s, e) => PositionSidebarElements();
        }

        private void PositionSidebarElements()
        {
            if (lblUserName != null)
            {
                lblUserName.Location = new Point(30, 60);
                lblUserName.Width = pnlUserInfo.Width - 60;
                lblUserName.Height = 28;
            }

            if (lblUserRole != null)
            {
                lblUserRole.Location = new Point(30, 90);
                lblUserRole.Width = pnlUserInfo.Width - 60;
                lblUserRole.Height = 20;
            }

            int y = 160;
            int btnHeight = 48;
            int btnWidth = pnlSidebar.Width;

            if (btnHome != null) { btnHome.Location = new Point(0, y); btnHome.Width = btnWidth; y += btnHeight + 2; }
            if (btnMovies != null) { btnMovies.Location = new Point(0, y); btnMovies.Width = btnWidth; y += btnHeight + 2; }
            if (btnDirectors != null) { btnDirectors.Location = new Point(0, y); btnDirectors.Width = btnWidth; y += btnHeight + 2; }
            if (btnRatings != null) { btnRatings.Location = new Point(0, y); btnRatings.Width = btnWidth; y += btnHeight + 2; }
            if (btnSessions != null) { btnSessions.Location = new Point(0, y); btnSessions.Width = btnWidth; y += btnHeight + 2; }
            if (btnStaff != null) { btnStaff.Location = new Point(0, y); btnStaff.Width = btnWidth; y += btnHeight + 2; }
        }

        private Button CreateMenuButton(string text)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(260, 48),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(30, 0, 0, 0),
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = AppTheme.LightGray,
                BackColor = AppTheme.DarkBg,
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };

            btn.MouseEnter += (s, e) =>
            {
                if (btn.BackColor != AppTheme.Orange && btn.BackColor != AppTheme.OrangeDark)
                {
                    btn.BackColor = AppTheme.CardHover;
                    btn.ForeColor = AppTheme.White;
                }
            };
            btn.MouseLeave += (s, e) =>
            {
                if (btn.BackColor != AppTheme.Orange && btn.BackColor != AppTheme.OrangeDark)
                {
                    btn.BackColor = AppTheme.DarkBg;
                    btn.ForeColor = AppTheme.LightGray;
                }
            };

            if (text.Contains("Главная"))
                btn.Click += (s, e) => ShowHome();
            else if (text.Contains("Фильмы"))
                btn.Click += (s, e) => ShowMovies();
            else if (text.Contains("Режиссёры"))
                btn.Click += (s, e) => ShowDirectors();
            else if (text.Contains("Оценки"))
                btn.Click += (s, e) => ShowRatings();
            else if (text.Contains("Сеансы"))
                btn.Click += (s, e) => ShowSessions();
            else if (text.Contains("Сотрудники"))
                btn.Click += (s, e) => ShowStaff();

            return btn;
        }

        private void UpdateUserInfo()
        {
            var u = DataStore.CurrentUser;
            if (u == null) return;

            string[] nameParts = u.FullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string shortName = nameParts.Length >= 2 ? $"{nameParts[0]} {nameParts[1]}" : u.FullName;
            lblUserName.Text = shortName;

            string roleName = u.Role?.Name ?? "Сотрудник";
            lblUserRole.Text = roleName;
        }

        private void InitializeContentArea()
        {
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.DarkBg,
                Padding = new Padding(15)
            };
            this.Controls.Add(pnlContent);
            pnlContent.BringToFront();
        }

        private void ShowControl(UserControl control, Button activeBtn)
        {
            if (currentContent != null)
            {
                pnlContent.Controls.Remove(currentContent);
                currentContent.Dispose();
            }

            currentContent = control;
            currentContent.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(currentContent);

            foreach (Button btn in new[] { btnHome, btnMovies, btnDirectors, btnRatings, btnSessions, btnStaff })
            {
                if (btn != null && btn.BackColor != AppTheme.OrangeDark)
                {
                    btn.BackColor = AppTheme.DarkBg;
                    btn.ForeColor = AppTheme.LightGray;
                }
            }
            if (activeBtn != null && activeBtn.BackColor != AppTheme.OrangeDark)
            {
                activeBtn.BackColor = AppTheme.Orange;
                activeBtn.ForeColor = AppTheme.White;
            }
        }

        private void ShowHome() => ShowControl(new HomeUserControl(), btnHome);
        private void ShowMovies() => ShowControl(new MoviesUserControl(), btnMovies);
        private void ShowDirectors() => ShowControl(new DirectorsUserControl(), btnDirectors);
        private void ShowRatings() => ShowControl(new RatingsUserControl(), btnRatings);
        private void ShowSessions() => ShowControl(new SessionsUserControl(), btnSessions);
        private void ShowStaff() => ShowControl(new StaffUserControl(), btnStaff);
    }
}