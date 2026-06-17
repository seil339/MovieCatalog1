using MovieCatalog.Data;
using MovieCatalog.Helpers;
using MovieCatalog.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class SessionEditForm : Form
    {
        public MovieSession Result { get; private set; }
        private MovieSession _session;

        private ComboBox cmbMovie;
        private DateTimePicker dtpDate, dtpTime;
        private TextBox txtHall, txtPrice, txtNote;
        private CheckBox chkIsPast;
        private Button btnSave, btnCancel;

        public SessionEditForm(MovieSession session = null)
        {
            _session = session;
            InitializeComponent();
            if (_session != null) LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _session == null ? "Добавить сеанс" : "Редактировать сеанс";
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = AppTheme.DarkBg;
            this.ForeColor = AppTheme.White;
            this.Font = AppTheme.FontNormal;

            int y = 20;
            int lx = 20;
            int cx = 130;
            int cw = 280;

            // Фильм
            var lblMovie = new Label
            {
                Text = "Фильм:",
                Location = new Point(lx, y + 5),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            this.Controls.Add(lblMovie);

            cmbMovie = new ComboBox
            {
                Location = new Point(cx, y),
                Size = new Size(cw, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat
            };
            foreach (var m in DataStore.Movies.OrderBy(m => m.Title))
                cmbMovie.Items.Add($"{m.Id}|{m.Title} ({m.Year})");
            if (cmbMovie.Items.Count > 0) cmbMovie.SelectedIndex = 0;
            this.Controls.Add(cmbMovie);
            y += 40;

            // Дата
            var lblDate = new Label
            {
                Text = "Дата:",
                Location = new Point(lx, y + 5),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            this.Controls.Add(lblDate);

            dtpDate = new DateTimePicker
            {
                Location = new Point(cx, y),
                Size = new Size(140, 28),
                Format = DateTimePickerFormat.Short
            };
            this.Controls.Add(dtpDate);
            y += 40;

            // Время
            var lblTime = new Label
            {
                Text = "Время:",
                Location = new Point(lx, y + 5),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            this.Controls.Add(lblTime);

            dtpTime = new DateTimePicker
            {
                Location = new Point(cx, y),
                Size = new Size(100, 28),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            this.Controls.Add(dtpTime);
            y += 40;

            // Зал
            var lblHall = new Label
            {
                Text = "Зал:",
                Location = new Point(lx, y + 5),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            this.Controls.Add(lblHall);

            txtHall = new TextBox
            {
                Location = new Point(cx, y),
                Size = new Size(cw, 28),
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtHall);
            y += 40;

            // Цена
            var lblPrice = new Label
            {
                Text = "Цена:",
                Location = new Point(lx, y + 5),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            this.Controls.Add(lblPrice);

            txtPrice = new TextBox
            {
                Location = new Point(cx, y),
                Size = new Size(100, 28),
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "0.00"
            };
            this.Controls.Add(txtPrice);
            y += 40;

            // Статус
            chkIsPast = new CheckBox
            {
                Text = "Сеанс прошёл",
                Location = new Point(cx, y),
                ForeColor = AppTheme.White,
                AutoSize = true
            };
            this.Controls.Add(chkIsPast);
            y += 40;

            // Примечание
            var lblNote = new Label
            {
                Text = "Примечание:",
                Location = new Point(lx, y + 5),
                AutoSize = true,
                ForeColor = AppTheme.LightGray
            };
            this.Controls.Add(lblNote);

            txtNote = new TextBox
            {
                Location = new Point(cx, y),
                Size = new Size(cw, 28),
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtNote);
            y += 45;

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

            if (_session != null)
                cmbMovie.Enabled = false;
        }

        private void LoadData()
        {
            for (int i = 0; i < cmbMovie.Items.Count; i++)
            {
                string item = cmbMovie.Items[i].ToString();
                if (item.StartsWith($"{_session.MovieId}|"))
                {
                    cmbMovie.SelectedIndex = i;
                    break;
                }
            }
            dtpDate.Value = _session.SessionDate.Date;
            dtpTime.Value = _session.SessionDate;
            txtHall.Text = _session.Hall ?? "";
            txtPrice.Text = _session.Price?.ToString("N2") ?? "";
            chkIsPast.Checked = _session.IsPast;
            txtNote.Text = _session.Note ?? "";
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

            decimal? price = null;
            if (!string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                if (!decimal.TryParse(txtPrice.Text, out decimal p))
                {
                    MessageBox.Show("Укажите корректную цену", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                price = p;
            }

            var session = new MovieSession
            {
                Id = _session?.Id ?? DataStore.NextSessionId(),
                MovieId = movieId,
                SessionDate = dtpDate.Value.Date.Add(dtpTime.Value.TimeOfDay),
                Hall = string.IsNullOrWhiteSpace(txtHall.Text) ? null : txtHall.Text.Trim(),
                Price = price,
                IsPast = chkIsPast.Checked,
                Note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim()
            };

            if (_session == null)
                DataStore.AddSession(session);
            else
                DataStore.UpdateSession(session);

            Result = session;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}