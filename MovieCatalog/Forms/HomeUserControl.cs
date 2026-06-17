using MovieCatalog.Data;
using MovieCatalog.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class HomeUserControl : UserControl
    {
        private Panel pnlTopMovies;
        private Panel pnlStats;
        private Label lblWelcome;

        public HomeUserControl()
        {
            this.BackColor = AppTheme.DarkBg;
            this.AutoScroll = true;
            BuildUI();
        }

        private void BuildUI()
        {
            int y = 10;

            // Приветствие
            lblWelcome = new Label
            {
                Text = $"👋 Добро пожаловать, {DataStore.CurrentUser?.FullName ?? "Гость"}!",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = AppTheme.White,
                Location = new Point(20, y),
                AutoSize = true
            };
            this.Controls.Add(lblWelcome);
            y += 55;

            // СТАТИСТИКА
            pnlStats = CreateCard("📊 СТАТИСТИКА", y, this.ClientSize.Width - 50, 110);
            this.Controls.Add(pnlStats);
            DrawStats();
            y += 125;

            // ТОП-5 ФИЛЬМОВ
            pnlTopMovies = CreateCard("🏆 ТОП-5 ЛУЧШИХ ФИЛЬМОВ", y, this.ClientSize.Width - 50, 420);
            this.Controls.Add(pnlTopMovies);
            DrawTopMovies();

            // Обработчик изменения размера
            this.Resize += (s, e) =>
            {
                if (pnlStats != null)
                {
                    pnlStats.Width = this.ClientSize.Width - 50;
                    DrawStats();
                }
                if (pnlTopMovies != null)
                {
                    pnlTopMovies.Width = this.ClientSize.Width - 50;
                    DrawTopMovies();
                }
            };
        }

        private Panel CreateCard(string title, int y, int w, int h)
        {
            var p = new Panel
            {
                Location = new Point(20, y),
                Size = new Size(w, h),
                BackColor = AppTheme.CardBg,
                Padding = new Padding(0)
            };

            // Заголовок
            var lbl = new Label
            {
                Text = "  " + title,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = AppTheme.White,
                Dock = DockStyle.Top,
                Height = 34,
                BackColor = AppTheme.Orange,
                TextAlign = ContentAlignment.MiddleLeft
            };
            p.Controls.Add(lbl);

            return p;
        }

        private void DrawStats()
        {
            if (pnlStats == null) return;

            // Очищаем панель, но сохраняем заголовок
            while (pnlStats.Controls.Count > 1)
            {
                pnlStats.Controls.RemoveAt(1);
            }

            int totalMovies = DataStore.Movies.Count;
            int totalRatings = DataStore.Ratings.Count;
            int totalDirectors = DataStore.Directors.Count;
            double avgRating = DataStore.Movies.Count > 0
                ? DataStore.Movies.Average(m => m.RatingAvg)
                : 0;

            int cardWidth = (pnlStats.Width - 60) / 4;
            int x = 15;
            int y = 48;

            var stats = new[]
            {
                ($"🎬 {totalMovies}", "фильмов", AppTheme.White),
                ($"⭐ {totalRatings}", "оценок", AppTheme.Gold),
                ($"🎥 {totalDirectors}", "режиссёров", AppTheme.LightGray),
                ($"📊 {avgRating:F1}", "средний рейтинг", AppTheme.BlueAccent)
            };

            foreach (var (value, label, color) in stats)
            {
                var card = new Panel
                {
                    Size = new Size(cardWidth - 5, 45),
                    Location = new Point(x, y),
                    BackColor = AppTheme.DarkBg,
                    Padding = new Padding(10, 0, 10, 0)
                };

                var lblValue = new Label
                {
                    Text = value,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = color,
                    Location = new Point(0, 2),
                    Width = cardWidth - 20,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoSize = false
                };
                card.Controls.Add(lblValue);

                var lblLabel = new Label
                {
                    Text = label,
                    Font = new Font("Segoe UI", 8, FontStyle.Italic),
                    ForeColor = AppTheme.LightGray,
                    Location = new Point(0, 24),
                    Width = cardWidth - 20,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoSize = false
                };
                card.Controls.Add(lblLabel);

                pnlStats.Controls.Add(card);
                x += cardWidth + 5;
            }
        }

        private void DrawTopMovies()
        {
            if (pnlTopMovies == null) return;

            // Очищаем панель, но сохраняем заголовок
            while (pnlTopMovies.Controls.Count > 1)
            {
                pnlTopMovies.Controls.RemoveAt(1);
            }

            var topMovies = DataStore.Movies
                .Where(m => m.RatingCount > 0)
                .OrderByDescending(m => m.RatingAvg)
                .ThenByDescending(m => m.RatingCount)
                .Take(5)
                .ToList();

            if (topMovies.Count == 0)
            {
                var lblEmpty = new Label
                {
                    Text = "Нет оценённых фильмов\nДобавьте оценки в разделе «Оценки»",
                    Font = new Font("Segoe UI", 11, FontStyle.Italic),
                    ForeColor = AppTheme.LightGray,
                    Location = new Point(20, 50),
                    AutoSize = true,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                pnlTopMovies.Controls.Add(lblEmpty);
                return;
            }

            int y = 45;
            int rowHeight = 58;
            int padding = 10;

            string[] medals = { "🥇", "🥈", "🥉", "4️⃣", "5️⃣" };
            Color[] medalColors = { AppTheme.Gold, AppTheme.LightGray, AppTheme.Orange, AppTheme.LightGray, AppTheme.LightGray };

            for (int i = 0; i < topMovies.Count; i++)
            {
                var movie = topMovies[i];

                var row = new Panel
                {
                    Location = new Point(15, y),
                    Size = new Size(pnlTopMovies.Width - 30, rowHeight),
                    BackColor = i % 2 == 0 ? AppTheme.DarkBg : AppTheme.CardHover,
                    Padding = new Padding(10, 5, 10, 5)
                };

                // Медаль
                var lblRank = new Label
                {
                    Text = medals[i],
                    Font = new Font("Segoe UI", 18, FontStyle.Bold),
                    ForeColor = medalColors[i],
                    Location = new Point(8, 10),
                    AutoSize = true,
                    Width = 40,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                row.Controls.Add(lblRank);

                // Название
                var lblTitle = new Label
                {
                    Text = movie.Title,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = AppTheme.White,
                    Location = new Point(55, 6),
                    AutoSize = true,
                    MaximumSize = new Size(300, 30)
                };
                row.Controls.Add(lblTitle);

                // Год
                var lblYear = new Label
                {
                    Text = $"({movie.Year})",
                    Font = new Font("Segoe UI", 9, FontStyle.Regular),
                    ForeColor = AppTheme.LightGray,
                    Location = new Point(55, 30),
                    AutoSize = true
                };
                row.Controls.Add(lblYear);

                // Рейтинг звёздами
                int starCount = Math.Min((int)Math.Round(movie.RatingAvg), 10);
                string stars = new string('⭐', starCount) + new string('☆', 10 - starCount);
                var lblStars = new Label
                {
                    Text = stars,
                    Font = new Font("Segoe UI", 10),
                    ForeColor = AppTheme.Gold,
                    Location = new Point(row.Width - 280, 8),
                    AutoSize = true
                };
                row.Controls.Add(lblStars);

                // Оценка (число)
                Color ratingColor = movie.RatingAvg >= 8 ? AppTheme.BlueAccent :
                                    movie.RatingAvg >= 6 ? AppTheme.Gold : AppTheme.Orange;
                var lblRating = new Label
                {
                    Text = movie.RatingAvg.ToString("F1"),
                    Font = new Font("Segoe UI", 18, FontStyle.Bold),
                    ForeColor = ratingColor,
                    Location = new Point(row.Width - 70, 4),
                    AutoSize = true,
                    Width = 55,
                    TextAlign = ContentAlignment.MiddleRight
                };
                row.Controls.Add(lblRating);

                // Количество оценок
                var lblVotes = new Label
                {
                    Text = $"{movie.RatingCount} оценок",
                    Font = new Font("Segoe UI", 8, FontStyle.Italic),
                    ForeColor = AppTheme.LightGray,
                    Location = new Point(row.Width - 70, 32),
                    AutoSize = true,
                    Width = 55,
                    TextAlign = ContentAlignment.MiddleRight
                };
                row.Controls.Add(lblVotes);

                pnlTopMovies.Controls.Add(row);
                y += rowHeight + 5;
            }
        }
    }
}