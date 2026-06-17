using MovieCatalog.Data;
using MovieCatalog.Helpers;
using MovieCatalog.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class DirectorsUserControl : UserControl
    {
        private DataGridView dgvDirectors;
        private bool canEdit;

        public DirectorsUserControl()
        {
            var currentUser = DataStore.CurrentUser;
            canEdit = currentUser != null &&
                     (currentUser.Role?.Name == "Администратор" || currentUser.Role?.Name == "Модератор");

            this.BackColor = AppTheme.DarkBg;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = AppTheme.CardBg };
            this.Controls.Add(pnlTop);

            var lblTitle = new Label
            {
                Text = "🎥 РЕЖИССЁРЫ",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = AppTheme.White,
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlTop.Controls.Add(lblTitle);

            if (canEdit)
            {
                var btnAdd = CreateButton("+ ДОБАВИТЬ", AppTheme.Orange);
                btnAdd.Location = new Point(pnlTop.Width - 360, 7);
                btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnAdd.Click += (s, e) => AddDirector();
                pnlTop.Controls.Add(btnAdd);

                var btnEdit = CreateButton("✏ ИЗМЕНИТЬ", AppTheme.CardHover);
                btnEdit.Location = new Point(pnlTop.Width - 230, 7);
                btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnEdit.Click += (s, e) => EditDirector();
                pnlTop.Controls.Add(btnEdit);

                var btnDel = CreateButton("🗑 УДАЛИТЬ", AppTheme.OrangeDark);
                btnDel.Location = new Point(pnlTop.Width - 110, 7);
                btnDel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnDel.Click += (s, e) => DeleteDirector();
                pnlTop.Controls.Add(btnDel);

                pnlTop.Resize += (s, e) =>
                {
                    btnAdd.Location = new Point(pnlTop.Width - 360, 7);
                    btnEdit.Location = new Point(pnlTop.Width - 230, 7);
                    btnDel.Location = new Point(pnlTop.Width - 110, 7);
                };

                btnAdd.Location = new Point(pnlTop.Width - 360, 7);
                btnEdit.Location = new Point(pnlTop.Width - 230, 7);
                btnDel.Location = new Point(pnlTop.Width - 110, 7);
            }

            var pnlTableContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            this.Controls.Add(pnlTableContainer);

            dgvDirectors = CreateStyledGrid();
            dgvDirectors.Dock = DockStyle.Fill;
            pnlTableContainer.Controls.Add(dgvDirectors);

            dgvDirectors.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", Visible = false });
            dgvDirectors.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", HeaderText = "ФИО РЕЖИССЁРА", Width = 250 });
            dgvDirectors.Columns.Add(new DataGridViewTextBoxColumn { Name = "BirthDate", HeaderText = "ДАТА РОЖДЕНИЯ", Width = 120 });
            dgvDirectors.Columns.Add(new DataGridViewTextBoxColumn { Name = "Country", HeaderText = "СТРАНА", Width = 120 });
            dgvDirectors.Columns.Add(new DataGridViewTextBoxColumn { Name = "MoviesCount", HeaderText = "ФИЛЬМОВ", Width = 80 });

            LoadDirectors();
        }

        private Button CreateButton(string text, Color bg)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(110, 30),
                BackColor = bg,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            return btn;
        }

        private void LoadDirectors()
        {
            dgvDirectors.Rows.Clear();

            foreach (var d in DataStore.Directors.OrderBy(d => d.FullName))
            {
                int moviesCount = DataStore.Movies.Count(m => m.DirectorId == d.Id);
                dgvDirectors.Rows.Add(
                    d.Id,
                    d.FullName,
                    d.BirthDate?.ToString("dd.MM.yyyy") ?? "-",
                    d.Country ?? "-",
                    moviesCount
                );
            }
        }

        private void AddDirector()
        {
            var frm = new DirectorEditForm();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDirectors();
                MessageBox.Show("Режиссёр добавлен!", "Успешно");
            }
        }

        private void EditDirector()
        {
            if (dgvDirectors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите режиссёра", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvDirectors.SelectedRows[0].Cells["Id"].Value;
            var director = DataStore.Directors.Find(d => d.Id == id);
            if (director == null) return;

            var frm = new DirectorEditForm(director);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDirectors();
                MessageBox.Show("Режиссёр обновлён!", "Успешно");
            }
        }

        private void DeleteDirector()
        {
            if (dgvDirectors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите режиссёра", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvDirectors.SelectedRows[0].Cells["Id"].Value;
            var director = DataStore.Directors.Find(d => d.Id == id);
            if (director == null) return;

            int moviesCount = DataStore.Movies.Count(m => m.DirectorId == id);
            if (moviesCount > 0)
            {
                MessageBox.Show($"Нельзя удалить режиссёра: у него {moviesCount} фильмов.\nСначала переназначьте фильмы.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить режиссёра \"{director.FullName}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataStore.DeleteDirector(id);
                LoadDirectors();
                MessageBox.Show("Режиссёр удалён!", "Успешно");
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