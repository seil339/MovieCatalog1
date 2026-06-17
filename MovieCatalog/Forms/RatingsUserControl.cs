using MovieCatalog.Data;
using MovieCatalog.Helpers;
using MovieCatalog.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class RatingsUserControl : UserControl
    {
        private DataGridView dgvRatings;
        private ComboBox cmbMovie;
        private Button btnAdd, btnEdit, btnDelete;
        private bool canEdit;
        private bool isAdmin;

        public RatingsUserControl()
        {
            var currentUser = DataStore.CurrentUser;
            canEdit = currentUser != null &&
                     (currentUser.Role?.Name == "Администратор" || currentUser.Role?.Name == "Модератор");
            isAdmin = currentUser != null && currentUser.Role?.Name == "Администратор";

            this.BackColor = AppTheme.DarkBg;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = AppTheme.CardBg };
            this.Controls.Add(pnlTop);

            var lblMovie = new Label
            {
                Text = "ФИЛЬМ:",
                Location = new Point(15, 18),
                AutoSize = true,
                ForeColor = AppTheme.LightGray,
                Font = AppTheme.FontBold
            };
            pnlTop.Controls.Add(lblMovie);

            cmbMovie = new ComboBox
            {
                Location = new Point(80, 14),
                Size = new Size(250, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.FontNormal
            };
            cmbMovie.Items.Add("Все фильмы");
            foreach (var m in DataStore.Movies.OrderBy(m => m.Title))
                cmbMovie.Items.Add($"{m.Title} ({m.Year})");
            cmbMovie.SelectedIndex = 0;
            cmbMovie.SelectedIndexChanged += (s, e) => LoadRatings();
            pnlTop.Controls.Add(cmbMovie);

            // Кнопка обновить
            var btnRefresh = new Button
            {
                Text = "🔄 Обновить",
                Size = new Size(110, 30),
                BackColor = AppTheme.CardHover,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.FontSmall,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadRatings();
            pnlTop.Controls.Add(btnRefresh);

            if (canEdit)
            {
                btnAdd = new Button
                {
                    Text = "+ ДОБАВИТЬ ОЦЕНКУ",
                    Size = new Size(160, 30),
                    BackColor = AppTheme.Orange,
                    ForeColor = AppTheme.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.FontSmall,
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnAdd.FlatAppearance.BorderSize = 0;
                btnAdd.Click += (s, e) => AddRating();
                pnlTop.Controls.Add(btnAdd);

                btnEdit = new Button
                {
                    Text = "✏ РЕДАКТИРОВАТЬ",
                    Size = new Size(140, 30),
                    BackColor = AppTheme.CardHover,
                    ForeColor = AppTheme.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.FontSmall,
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnEdit.FlatAppearance.BorderSize = 0;
                btnEdit.Click += (s, e) => EditRating();
                pnlTop.Controls.Add(btnEdit);

                btnDelete = new Button
                {
                    Text = "🗑 УДАЛИТЬ",
                    Size = new Size(110, 30),
                    BackColor = AppTheme.OrangeDark,
                    ForeColor = AppTheme.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.FontSmall,
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnDelete.FlatAppearance.BorderSize = 0;
                btnDelete.Click += (s, e) => DeleteRating();
                pnlTop.Controls.Add(btnDelete);

                pnlTop.Resize += (s, e) =>
                {
                    btnRefresh.Location = new Point(pnlTop.Width - 560, 12);
                    btnAdd.Location = new Point(pnlTop.Width - 430, 12);
                    btnEdit.Location = new Point(pnlTop.Width - 270, 12);
                    btnDelete.Location = new Point(pnlTop.Width - 140, 12);
                };

                btnRefresh.Location = new Point(pnlTop.Width - 560, 12);
                btnAdd.Location = new Point(pnlTop.Width - 430, 12);
                btnEdit.Location = new Point(pnlTop.Width - 270, 12);
                btnDelete.Location = new Point(pnlTop.Width - 140, 12);
            }
            else
            {
                pnlTop.Resize += (s, e) =>
                {
                    btnRefresh.Location = new Point(pnlTop.Width - 140, 12);
                };
                btnRefresh.Location = new Point(pnlTop.Width - 140, 12);
            }

            var pnlTableContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            this.Controls.Add(pnlTableContainer);

            dgvRatings = CreateStyledGrid();
            dgvRatings.Dock = DockStyle.Fill;
            pnlTableContainer.Controls.Add(dgvRatings);

            dgvRatings.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", Visible = false });
            dgvRatings.Columns.Add(new DataGridViewTextBoxColumn { Name = "User", HeaderText = "ПОЛЬЗОВАТЕЛЬ", Width = 200 });
            dgvRatings.Columns.Add(new DataGridViewTextBoxColumn { Name = "Movie", HeaderText = "ФИЛЬМ", Width = 250 });
            dgvRatings.Columns.Add(new DataGridViewTextBoxColumn { Name = "Score", HeaderText = "ОЦЕНКА", Width = 100 });
            dgvRatings.Columns.Add(new DataGridViewTextBoxColumn { Name = "Review", HeaderText = "ОТЗЫВ", Width = 400 });
            dgvRatings.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "ДАТА", Width = 150 });

            dgvRatings.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != dgvRatings.Columns["Score"].Index) return;
                if (e.Value != null && e.Value.ToString().Contains("⭐"))
                {
                    string val = e.Value.ToString();
                    // Извлекаем число из строки
                    var parts = val.Split(' ');
                    if (parts.Length > 0 && int.TryParse(parts[0], out int score))
                    {
                        if (score >= 8) e.CellStyle.ForeColor = AppTheme.BlueAccent;
                        else if (score >= 6) e.CellStyle.ForeColor = AppTheme.Gold;
                        else e.CellStyle.ForeColor = AppTheme.Orange;
                    }
                }
            };

            LoadRatings();
        }

        private void LoadRatings()
        {
            dgvRatings.Rows.Clear();

            var query = DataStore.Ratings.AsQueryable();

            if (cmbMovie.SelectedIndex > 0)
            {
                string selected = cmbMovie.SelectedItem?.ToString();
                var movie = DataStore.Movies.FirstOrDefault(m => $"{m.Title} ({m.Year})" == selected);
                if (movie != null)
                    query = query.Where(r => r.MovieId == movie.Id);
            }

            if (!canEdit)
            {
                int userId = DataStore.CurrentUser?.Id ?? 0;
                query = query.Where(r => r.UserId == userId);
            }

            var ratings = query.OrderByDescending(r => r.CreatedAt).ToList();

            foreach (var r in ratings)
            {
                var user = DataStore.Users.FirstOrDefault(u => u.Id == r.UserId);
                var movie = DataStore.Movies.FirstOrDefault(m => m.Id == r.MovieId);
                string stars = new string('⭐', Math.Min(r.Score, 10));
                dgvRatings.Rows.Add(
                    r.Id,
                    user?.FullName ?? "Неизвестный",
                    movie?.Title ?? "Неизвестный",
                    $"{r.Score} {stars}",
                    r.Review ?? "-",
                    r.CreatedAt.ToString("dd.MM.yyyy HH:mm")
                );
            }
        }

        private void AddRating()
        {
            var frm = new RatingForm();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadRatings();
                MessageBox.Show("Оценка добавлена!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void EditRating()
        {
            if (dgvRatings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите оценку для редактирования", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvRatings.SelectedRows[0].Cells["Id"].Value;
            var rating = DataStore.Ratings.Find(r => r.Id == id);
            if (rating == null) return;

            if (!isAdmin && rating.UserId != DataStore.CurrentUser?.Id)
            {
                MessageBox.Show("Вы можете редактировать только свои оценки", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var frm = new RatingForm(rating);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadRatings();
                MessageBox.Show("Оценка обновлена!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeleteRating()
        {
            if (dgvRatings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите оценку для удаления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvRatings.SelectedRows[0].Cells["Id"].Value;
            var rating = DataStore.Ratings.Find(r => r.Id == id);
            if (rating == null) return;

            if (!isAdmin && rating.UserId != DataStore.CurrentUser?.Id)
            {
                MessageBox.Show("Вы можете удалять только свои оценки", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить эту оценку?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataStore.DeleteRating(id);
                LoadRatings();
                MessageBox.Show("Оценка удалена!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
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