using MovieCatalog.Data;
using MovieCatalog.Helpers;
using MovieCatalog.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class SessionsUserControl : UserControl
    {
        private DataGridView dgvSessions;
        private ComboBox cmbMovie;
        private bool canEdit;

        public SessionsUserControl()
        {
            var currentUser = DataStore.CurrentUser;
            canEdit = currentUser != null &&
                     (currentUser.Role?.Name == "Администратор" || currentUser.Role?.Name == "Модератор");

            this.BackColor = AppTheme.DarkBg;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = AppTheme.CardBg };
            this.Controls.Add(pnlTop);

            var lblMovie = new Label
            {
                Text = "ФИЛЬМ:",
                Location = new Point(15, 15),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            pnlTop.Controls.Add(lblMovie);

            cmbMovie = new ComboBox
            {
                Location = new Point(80, 11),
                Size = new Size(250, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbMovie.Items.Add("Все фильмы");
            foreach (var m in DataStore.Movies.OrderBy(m => m.Title))
                cmbMovie.Items.Add($"{m.Title} ({m.Year})");
            cmbMovie.SelectedIndex = 0;
            cmbMovie.SelectedIndexChanged += (s, e) => LoadSessions();
            pnlTop.Controls.Add(cmbMovie);

            if (canEdit)
            {
                var btnAdd = new Button
                {
                    Text = "+ ДОБАВИТЬ",
                    Size = new Size(110, 30),
                    BackColor = AppTheme.Orange,
                    ForeColor = AppTheme.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.FontSmall,
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnAdd.FlatAppearance.BorderSize = 0;
                btnAdd.Click += (s, e) => AddSession();
                pnlTop.Controls.Add(btnAdd);

                var btnEdit = new Button
                {
                    Text = "✏ ИЗМЕНИТЬ",
                    Size = new Size(110, 30),
                    BackColor = AppTheme.CardHover,
                    ForeColor = AppTheme.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.FontSmall,
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnEdit.FlatAppearance.BorderSize = 0;
                btnEdit.Click += (s, e) => EditSession();
                pnlTop.Controls.Add(btnEdit);

                var btnDel = new Button
                {
                    Text = "🗑 УДАЛИТЬ",
                    Size = new Size(100, 30),
                    BackColor = AppTheme.OrangeDark,
                    ForeColor = AppTheme.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.FontSmall,
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnDel.FlatAppearance.BorderSize = 0;
                btnDel.Click += (s, e) => DeleteSession();
                pnlTop.Controls.Add(btnDel);

                pnlTop.Resize += (s, e) =>
                {
                    btnAdd.Location = new Point(pnlTop.Width - 340, 10);
                    btnEdit.Location = new Point(pnlTop.Width - 210, 10);
                    btnDel.Location = new Point(pnlTop.Width - 100, 10);
                };

                btnAdd.Location = new Point(pnlTop.Width - 340, 10);
                btnEdit.Location = new Point(pnlTop.Width - 210, 10);
                btnDel.Location = new Point(pnlTop.Width - 100, 10);
            }

            var pnlTableContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            this.Controls.Add(pnlTableContainer);

            dgvSessions = CreateStyledGrid();
            dgvSessions.Dock = DockStyle.Fill;
            pnlTableContainer.Controls.Add(dgvSessions);

            dgvSessions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", Visible = false });
            dgvSessions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Movie", HeaderText = "ФИЛЬМ", Width = 250 });
            dgvSessions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "ДАТА И ВРЕМЯ", Width = 160 });
            dgvSessions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Hall", HeaderText = "ЗАЛ", Width = 120 });
            dgvSessions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "ЦЕНА", Width = 80 });
            dgvSessions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "СТАТУС", Width = 100 });

            LoadSessions();
        }

        private void LoadSessions()
        {
            dgvSessions.Rows.Clear();

            var query = DataStore.Sessions.AsQueryable();

            if (cmbMovie.SelectedIndex > 0)
            {
                string selected = cmbMovie.SelectedItem?.ToString();
                var movie = DataStore.Movies.FirstOrDefault(m => $"{m.Title} ({m.Year})" == selected);
                if (movie != null)
                    query = query.Where(s => s.MovieId == movie.Id);
            }

            var sessions = query.OrderByDescending(s => s.SessionDate).ToList();

            foreach (var s in sessions)
            {
                var movie = DataStore.Movies.FirstOrDefault(m => m.Id == s.MovieId);
                string status = s.IsPast ? "Прошёл" : "Предстоит";
                Color statusColor = s.IsPast ? AppTheme.LightGray : AppTheme.Green;

                int rowIndex = dgvSessions.Rows.Add(
                    s.Id,
                    movie?.Title ?? "Неизвестный",
                    s.SessionDate.ToString("dd.MM.yyyy HH:mm"),
                    s.Hall ?? "-",
                    s.Price?.ToString("N2") ?? "-",
                    status
                );
                dgvSessions.Rows[rowIndex].DefaultCellStyle.ForeColor = statusColor;
            }
        }

        private void AddSession()
        {
            var frm = new SessionEditForm();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadSessions();
                MessageBox.Show("Сеанс добавлен!", "Успешно");
            }
        }

        private void EditSession()
        {
            if (dgvSessions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сеанс", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvSessions.SelectedRows[0].Cells["Id"].Value;
            var session = DataStore.Sessions.Find(s => s.Id == id);
            if (session == null) return;

            var frm = new SessionEditForm(session);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadSessions();
                MessageBox.Show("Сеанс обновлён!", "Успешно");
            }
        }

        private void DeleteSession()
        {
            if (dgvSessions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сеанс", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvSessions.SelectedRows[0].Cells["Id"].Value;
            var session = DataStore.Sessions.Find(s => s.Id == id);
            if (session == null) return;

            if (MessageBox.Show($"Удалить сеанс {session.SessionDate:dd.MM.yyyy HH:mm}?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataStore.DeleteSession(id);
                LoadSessions();
                MessageBox.Show("Сеанс удалён!", "Успешно");
            }
        }

        private DataGridView CreateStyledGrid()
        {
            var dgv = new DataGridView
            {
                BackgroundColor = AppTheme.DarkBg,
                GridColor = AppTheme.MidGray,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                ColumnHeadersHeight = 45,
                RowTemplate = { Height = 40, MinimumHeight = 35 },
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };

            dgv.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.CardBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = AppTheme.DarkBg;
            dgv.DefaultCellStyle.ForeColor = AppTheme.LightGray;
            dgv.DefaultCellStyle.SelectionBackColor = AppTheme.CardHover;
            dgv.DefaultCellStyle.SelectionForeColor = AppTheme.White;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = AppTheme.CardBg;
            dgv.EnableHeadersVisualStyles = false;

            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = AppTheme.MidGray;

            return dgv;
        }
    }
}