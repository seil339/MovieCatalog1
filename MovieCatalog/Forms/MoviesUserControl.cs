using MovieCatalog.Data;
using MovieCatalog.Helpers;
using MovieCatalog.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class MoviesUserControl : UserControl
    {
        private DataGridView dgvMovies;
        private TextBox txtSearch;
        private ComboBox cmbGenre, cmbYear;
        private Button btnSearch, btnClear;
        private bool canEdit;

        public MoviesUserControl()
        {
            var currentUser = DataStore.CurrentUser;
            canEdit = currentUser != null &&
                     (currentUser.Role?.Name == "Администратор" || currentUser.Role?.Name == "Модератор");

            this.BackColor = AppTheme.DarkBg;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = AppTheme.CardBg };
            this.Controls.Add(pnlTop);

            var lblSearch = new Label
            {
                Text = "Поиск:",
                Location = new Point(15, 15),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            pnlTop.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(75, 11),
                Size = new Size(200, 28),
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = AppTheme.FontNormal
            };
            pnlTop.Controls.Add(txtSearch);

            var lblGenre = new Label
            {
                Text = "Жанр:",
                Location = new Point(295, 15),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            pnlTop.Controls.Add(lblGenre);

            cmbGenre = new ComboBox
            {
                Location = new Point(345, 11),
                Size = new Size(130, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbGenre.Items.Add("Все жанры");
            cmbGenre.SelectedIndex = 0;
            pnlTop.Controls.Add(cmbGenre);

            var lblYear = new Label
            {
                Text = "Год:",
                Location = new Point(495, 15),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            pnlTop.Controls.Add(lblYear);

            cmbYear = new ComboBox
            {
                Location = new Point(535, 11),
                Size = new Size(100, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbYear.Items.Add("Все годы");
            cmbYear.SelectedIndex = 0;
            pnlTop.Controls.Add(cmbYear);

            btnSearch = new Button
            {
                Text = "🔍 Найти",
                Size = new Size(100, 28),
                Location = new Point(650, 11),
                BackColor = AppTheme.Orange,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.FontSmall,
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadMovies();
            pnlTop.Controls.Add(btnSearch);

            btnClear = new Button
            {
                Text = "✕ Очистить",
                Size = new Size(100, 28),
                Location = new Point(760, 11),
                BackColor = AppTheme.MidGray,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.FontSmall,
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) =>
            {
                txtSearch.Text = "";
                cmbGenre.SelectedIndex = 0;
                cmbYear.SelectedIndex = 0;
                LoadMovies();
            };
            pnlTop.Controls.Add(btnClear);

            if (canEdit)
            {
                var btnAdd = new Button
                {
                    Text = "+ ДОБАВИТЬ",
                    Size = new Size(120, 28),
                    BackColor = AppTheme.Orange,
                    ForeColor = AppTheme.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.FontSmall,
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnAdd.FlatAppearance.BorderSize = 0;
                btnAdd.Click += (s, e) => AddMovie();
                pnlTop.Controls.Add(btnAdd);

                var btnEdit = new Button
                {
                    Text = "✏ РЕДАКТИРОВАТЬ",
                    Size = new Size(130, 28),
                    BackColor = AppTheme.CardHover,
                    ForeColor = AppTheme.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.FontSmall,
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnEdit.FlatAppearance.BorderSize = 0;
                btnEdit.Click += (s, e) => EditMovie();
                pnlTop.Controls.Add(btnEdit);

                var btnDelete = new Button
                {
                    Text = "🗑 УДАЛИТЬ",
                    Size = new Size(100, 28),
                    BackColor = AppTheme.OrangeDark,
                    ForeColor = AppTheme.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.FontSmall,
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnDelete.FlatAppearance.BorderSize = 0;
                btnDelete.Click += (s, e) => DeleteMovie();
                pnlTop.Controls.Add(btnDelete);

                pnlTop.Resize += (s, e) =>
                {
                    btnAdd.Location = new Point(pnlTop.Width - 370, 11);
                    btnEdit.Location = new Point(pnlTop.Width - 230, 11);
                    btnDelete.Location = new Point(pnlTop.Width - 120, 11);
                };

                btnAdd.Location = new Point(pnlTop.Width - 370, 11);
                btnEdit.Location = new Point(pnlTop.Width - 230, 11);
                btnDelete.Location = new Point(pnlTop.Width - 120, 11);
            }

            var pnlTableContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            this.Controls.Add(pnlTableContainer);

            dgvMovies = CreateStyledGrid();
            dgvMovies.Dock = DockStyle.Fill;
            pnlTableContainer.Controls.Add(dgvMovies);

            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", Visible = false });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "НАЗВАНИЕ", Width = 250 });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { Name = "Year", HeaderText = "ГОД", Width = 60 });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { Name = "Country", HeaderText = "СТРАНА", Width = 120 });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { Name = "Genre", HeaderText = "ЖАНР", Width = 120 });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { Name = "Director", HeaderText = "РЕЖИССЁР", Width = 200 });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { Name = "Rating", HeaderText = "РЕЙТИНГ", Width = 80 });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { Name = "Votes", HeaderText = "ГОЛОСОВ", Width = 80 });

            dgvMovies.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != dgvMovies.Columns["Rating"].Index) return;
                if (e.Value != null && double.TryParse(e.Value.ToString(), out double rating))
                {
                    if (rating >= 8) e.CellStyle.ForeColor = AppTheme.BlueAccent;
                    else if (rating >= 6) e.CellStyle.ForeColor = AppTheme.Gold;
                    else if (rating > 0) e.CellStyle.ForeColor = AppTheme.Orange;
                }
            };

            LoadFilters();
            LoadMovies();
        }

        private void LoadFilters()
        {
            var genres = DataStore.Movies
                .Where(m => !string.IsNullOrEmpty(m.Genre))
                .Select(m => m.Genre!)
                .Distinct()
                .OrderBy(g => g)
                .ToList();

            cmbGenre.Items.Clear();
            cmbGenre.Items.Add("Все жанры");
            foreach (var g in genres)
                cmbGenre.Items.Add(g);
            cmbGenre.SelectedIndex = 0;

            var years = DataStore.Movies
                .Select(m => m.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();

            cmbYear.Items.Clear();
            cmbYear.Items.Add("Все годы");
            foreach (var y in years)
                cmbYear.Items.Add(y.ToString());
            cmbYear.SelectedIndex = 0;
        }

        private void LoadMovies()
        {
            dgvMovies.Rows.Clear();

            var query = DataStore.Movies.AsQueryable();

            string search = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(m =>
                    m.Title.ToLower().Contains(search) ||
                    (m.OriginalTitle != null && m.OriginalTitle.ToLower().Contains(search)) ||
                    (m.DirectorName != null && m.DirectorName.ToLower().Contains(search))
                );
            }

            if (cmbGenre.SelectedIndex > 0)
            {
                string genre = cmbGenre.SelectedItem?.ToString();
                query = query.Where(m => m.Genre == genre);
            }

            if (cmbYear.SelectedIndex > 0)
            {
                int year = int.Parse(cmbYear.SelectedItem!.ToString()!);
                query = query.Where(m => m.Year == year);
            }

            var movies = query.OrderByDescending(m => m.RatingAvg).ThenByDescending(m => m.RatingCount).ToList();

            foreach (var m in movies)
            {
                string rating = m.RatingCount > 0 ? $"{m.RatingAvg:F1}" : "-";
                dgvMovies.Rows.Add(m.Id, m.Title, m.Year, m.Country ?? "-", m.Genre ?? "-", m.DirectorName ?? "-", rating, m.RatingCount);
            }
        }

        private void AddMovie()
        {
            var frm = new MovieEditForm();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadFilters();
                LoadMovies();
                MessageBox.Show("Фильм добавлен!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void EditMovie()
        {
            if (dgvMovies.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите фильм для редактирования", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvMovies.SelectedRows[0].Cells["Id"].Value;
            var movie = DataStore.Movies.Find(m => m.Id == id);
            if (movie == null) return;

            var frm = new MovieEditForm(movie);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadFilters();
                LoadMovies();
                MessageBox.Show("Фильм обновлён!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeleteMovie()
        {
            if (dgvMovies.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите фильм для удаления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvMovies.SelectedRows[0].Cells["Id"].Value;
            var movie = DataStore.Movies.Find(m => m.Id == id);
            if (movie == null) return;

            if (MessageBox.Show($"Удалить фильм \"{movie.Title}\" ({movie.Year})?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataStore.DeleteMovie(id);
                LoadFilters();
                LoadMovies();
                MessageBox.Show("Фильм удалён!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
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