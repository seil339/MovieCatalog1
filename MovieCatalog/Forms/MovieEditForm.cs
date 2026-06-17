using MovieCatalog.Data;
using MovieCatalog.Helpers;
using MovieCatalog.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class MovieEditForm : Form
    {
        public Movie Result { get; private set; }
        private Movie _movie;

        private TextBox txtTitle, txtOriginalTitle, txtYear, txtCountry, txtGenre, txtDuration, txtDescription, txtPosterPath;
        private ComboBox cmbDirector;
        private DateTimePicker dtpReleaseDate;
        private Button btnSave, btnCancel;

        public MovieEditForm(Movie movie = null)
        {
            _movie = movie;
            InitializeComponent();
            if (_movie != null) LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _movie == null ? "Добавить фильм" : "Редактировать фильм";
            this.Size = new Size(500, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = AppTheme.DarkBg;
            this.ForeColor = AppTheme.White;
            this.Font = AppTheme.FontNormal;

            int y = 20;
            int lx = 20;
            int cx = 150;
            int cw = 300;

            // Название
            AddLabel("Название:", lx, y);
            txtTitle = AddTextBox(cx, y, cw);
            y += 38;

            // Оригинальное название
            AddLabel("Ориг. название:", lx, y);
            txtOriginalTitle = AddTextBox(cx, y, cw);
            y += 38;

            // Год
            AddLabel("Год:", lx, y);
            txtYear = AddTextBox(cx, y, 100);
            y += 38;

            // Страна
            AddLabel("Страна:", lx, y);
            txtCountry = AddTextBox(cx, y, cw);
            y += 38;

            // Жанр
            AddLabel("Жанр:", lx, y);
            txtGenre = AddTextBox(cx, y, cw);
            y += 38;

            // Режиссёр
            AddLabel("Режиссёр:", lx, y);
            cmbDirector = new ComboBox
            {
                Location = new Point(cx, y),
                Size = new Size(cw, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbDirector.Items.Add("(не указан)");
            foreach (var d in DataStore.Directors.OrderBy(d => d.FullName))
                cmbDirector.Items.Add(d.FullName);
            cmbDirector.SelectedIndex = 0;
            this.Controls.Add(cmbDirector);
            y += 38;

            // Длительность
            AddLabel("Длительность (мин):", lx, y);
            txtDuration = AddTextBox(cx, y, 100);
            y += 38;

            // Дата выхода
            AddLabel("Дата выхода:", lx, y);
            dtpReleaseDate = new DateTimePicker
            {
                Location = new Point(cx, y),
                Size = new Size(140, 28),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            this.Controls.Add(dtpReleaseDate);
            y += 38;

            // Постер
            AddLabel("Путь к постеру:", lx, y);
            txtPosterPath = AddTextBox(cx, y, cw);
            y += 38;

            // Описание
            AddLabel("Описание:", lx, y);
            txtDescription = new TextBox
            {
                Location = new Point(cx, y),
                Size = new Size(cw, 80),
                Multiline = true,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Vertical
            };
            this.Controls.Add(txtDescription);
            y += 90;

            // Кнопки
            btnSave = new Button
            {
                Text = "СОХРАНИТЬ",
                Location = new Point(lx, y),
                Size = new Size(190, 40),
                BackColor = AppTheme.Orange,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.FontBold,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "ОТМЕНА",
                Location = new Point(cx + 20, y),
                Size = new Size(190, 40),
                BackColor = AppTheme.CardHover,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.FontNormal,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);
        }

        private Label AddLabel(string text, int x, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(x, y + 4),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            this.Controls.Add(lbl);
            return lbl;
        }

        private TextBox AddTextBox(int x, int y, int w)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 28),
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(tb);
            return tb;
        }

        private void LoadData()
        {
            txtTitle.Text = _movie.Title;
            txtOriginalTitle.Text = _movie.OriginalTitle ?? "";
            txtYear.Text = _movie.Year.ToString();
            txtCountry.Text = _movie.Country ?? "";
            txtGenre.Text = _movie.Genre ?? "";
            txtDuration.Text = _movie.Duration?.ToString() ?? "";

            if (!string.IsNullOrEmpty(_movie.DirectorName))
            {
                int idx = cmbDirector.Items.IndexOf(_movie.DirectorName);
                if (idx >= 0) cmbDirector.SelectedIndex = idx;
            }

            if (_movie.ReleaseDate.HasValue)
                dtpReleaseDate.Value = _movie.ReleaseDate.Value;
            txtPosterPath.Text = _movie.PosterPath ?? "";
            txtDescription.Text = _movie.Description ?? "";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Укажите название фильма", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1800 || year > DateTime.Now.Year + 5)
            {
                MessageBox.Show("Укажите корректный год (1800-2029)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int? duration = null;
            if (!string.IsNullOrWhiteSpace(txtDuration.Text))
            {
                if (!int.TryParse(txtDuration.Text, out int d) || d < 0)
                {
                    MessageBox.Show("Укажите корректную длительность", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                duration = d;
            }

            int? directorId = null;
            string directorName = null;
            if (cmbDirector.SelectedIndex > 0)
            {
                directorName = cmbDirector.SelectedItem?.ToString();
                var director = DataStore.Directors.FirstOrDefault(d => d.FullName == directorName);
                if (director != null)
                    directorId = director.Id;
            }

            var movie = new Movie
            {
                Id = _movie?.Id ?? DataStore.NextMovieId(),
                Title = txtTitle.Text.Trim(),
                OriginalTitle = string.IsNullOrWhiteSpace(txtOriginalTitle.Text) ? null : txtOriginalTitle.Text.Trim(),
                Year = year,
                Country = string.IsNullOrWhiteSpace(txtCountry.Text) ? null : txtCountry.Text.Trim(),
                Genre = string.IsNullOrWhiteSpace(txtGenre.Text) ? null : txtGenre.Text.Trim(),
                DirectorId = directorId,
                DirectorName = directorName,
                Duration = duration,
                Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
                PosterPath = string.IsNullOrWhiteSpace(txtPosterPath.Text) ? null : txtPosterPath.Text.Trim(),
                ReleaseDate = dtpReleaseDate.Value,
                RatingAvg = _movie?.RatingAvg ?? 0,
                RatingCount = _movie?.RatingCount ?? 0,
                CreatedAt = _movie?.CreatedAt ?? DateTime.Now
            };

            if (_movie == null)
                DataStore.AddMovie(movie);
            else
                DataStore.UpdateMovie(movie);

            Result = movie;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}