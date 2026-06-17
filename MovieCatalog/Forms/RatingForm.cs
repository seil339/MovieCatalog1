using MovieCatalog.Data;
using MovieCatalog.Helpers;
using MovieCatalog.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class RatingForm : Form
    {
        public Rating Result { get; private set; }
        private Rating _rating;

        private ComboBox cmbMovie;
        private NumericUpDown nudScore;
        private TextBox txtReview;
        private Button btnSave, btnCancel;

        public RatingForm(Rating rating = null)
        {
            _rating = rating;
            InitializeComponent();
            if (_rating != null) LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _rating == null ? "Добавить оценку" : "Редактировать оценку";
            this.Size = new Size(500, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = AppTheme.DarkBg;
            this.ForeColor = AppTheme.White;
            this.Font = AppTheme.FontNormal;

            int y = 20;
            int lx = 20;
            int cx = 130;
            int cw = 320;

            // Фильм
            var lblMovie = new Label
            {
                Text = "Фильм:",
                Location = new Point(lx, y + 5),
                AutoSize = true,
                ForeColor = AppTheme.LightGray,
                Font = AppTheme.FontBold
            };
            this.Controls.Add(lblMovie);

            cmbMovie = new ComboBox
            {
                Location = new Point(cx, y),
                Size = new Size(cw, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.FontNormal
            };
            foreach (var m in DataStore.Movies.OrderBy(m => m.Title))
                cmbMovie.Items.Add($"{m.Id}|{m.Title} ({m.Year})");
            if (cmbMovie.Items.Count > 0) cmbMovie.SelectedIndex = 0;
            this.Controls.Add(cmbMovie);
            y += 45;

            // Оценка (звёзды)
            var lblScore = new Label
            {
                Text = "Оценка (1-10):",
                Location = new Point(lx, y + 5),
                AutoSize = true,
                ForeColor = AppTheme.LightGray,
                Font = AppTheme.FontBold
            };
            this.Controls.Add(lblScore);

            nudScore = new NumericUpDown
            {
                Location = new Point(cx, y),
                Size = new Size(80, 30),
                Minimum = 1,
                Maximum = 10,
                Value = 7,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                Font = AppTheme.FontNormal
            };
            this.Controls.Add(nudScore);

            // Звёздочки рядом
            var lblStars = new Label
            {
                Text = "⭐⭐⭐⭐⭐⭐⭐☆☆☆",
                Location = new Point(cx + 90, y + 5),
                AutoSize = true,
                ForeColor = AppTheme.Gold,
                Font = new Font("Segoe UI", 12)
            };
            this.Controls.Add(lblStars);

            nudScore.ValueChanged += (s, e) =>
            {
                int val = (int)nudScore.Value;
                lblStars.Text = new string('⭐', val) + new string('☆', 10 - val);
            };
            y += 45;

            // Отзыв
            var lblReview = new Label
            {
                Text = "Отзыв:",
                Location = new Point(lx, y + 5),
                AutoSize = true,
                ForeColor = AppTheme.LightGray,
                Font = AppTheme.FontBold
            };
            this.Controls.Add(lblReview);

            txtReview = new TextBox
            {
                Location = new Point(cx, y),
                Size = new Size(cw, 80),
                Multiline = true,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Vertical,
                Font = AppTheme.FontNormal
            };
            this.Controls.Add(txtReview);
            y += 95;

            // Кнопки
            btnSave = new Button
            {
                Text = "СОХРАНИТЬ",
                Location = new Point(lx, y),
                Size = new Size(190, 42),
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
                Size = new Size(190, 42),
                BackColor = AppTheme.CardHover,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.FontNormal,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);

            if (_rating != null)
                cmbMovie.Enabled = false;
        }

        private void LoadData()
        {
            int idx = 0;
            for (int i = 0; i < cmbMovie.Items.Count; i++)
            {
                string item = cmbMovie.Items[i].ToString();
                if (item.StartsWith($"{_rating.MovieId}|"))
                {
                    idx = i;
                    break;
                }
            }
            cmbMovie.SelectedIndex = idx;
            nudScore.Value = _rating.Score;
            txtReview.Text = _rating.Review ?? "";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbMovie.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите фильм", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selected = cmbMovie.SelectedItem.ToString();
            int movieId = int.Parse(selected.Split('|')[0]);

            if (_rating == null)
            {
                var existing = DataStore.GetUserRating(DataStore.CurrentUser.Id, movieId);
                if (existing != null)
                {
                    MessageBox.Show("Вы уже оценили этот фильм!\nИспользуйте редактирование.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var rating = new Rating
            {
                Id = _rating?.Id ?? DataStore.NextRatingId(),
                UserId = DataStore.CurrentUser.Id,
                MovieId = movieId,
                Score = (int)nudScore.Value,
                Review = string.IsNullOrWhiteSpace(txtReview.Text) ? null : txtReview.Text.Trim(),
                CreatedAt = _rating?.CreatedAt ?? DateTime.Now,
                UpdatedAt = _rating?.UpdatedAt
            };

            if (_rating == null)
                DataStore.AddRating(rating);
            else
                DataStore.UpdateRating(rating);

            Result = rating;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}