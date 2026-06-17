using MovieCatalog.Data;
using MovieCatalog.Helpers;
using MovieCatalog.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class DirectorEditForm : Form
    {
        public Director Result { get; private set; }
        private Director _director;

        private TextBox txtFullName, txtCountry, txtBio, txtPhotoPath;
        private DateTimePicker dtpBirthDate;
        private Button btnSave, btnCancel;

        public DirectorEditForm(Director director = null)
        {
            _director = director;
            InitializeComponent();
            if (_director != null) LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _director == null ? "Добавить режиссёра" : "Редактировать режиссёра";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = AppTheme.DarkBg;
            this.ForeColor = AppTheme.White;
            this.Font = AppTheme.FontNormal;

            int y = 20;
            int lx = 20;
            int cx = 150;
            int cw = 260;

            AddLabel("ФИО:", lx, y);
            txtFullName = AddTextBox(cx, y, cw);
            y += 38;

            AddLabel("Дата рождения:", lx, y);
            dtpBirthDate = new DateTimePicker
            {
                Location = new Point(cx, y),
                Size = new Size(140, 28),
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(1970, 1, 1)
            };
            this.Controls.Add(dtpBirthDate);
            y += 38;

            AddLabel("Страна:", lx, y);
            txtCountry = AddTextBox(cx, y, cw);
            y += 38;

            AddLabel("Фото (путь):", lx, y);
            txtPhotoPath = AddTextBox(cx, y, cw);
            y += 38;

            AddLabel("Биография:", lx, y);
            txtBio = new TextBox
            {
                Location = new Point(cx, y),
                Size = new Size(cw, 80),
                Multiline = true,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Vertical
            };
            this.Controls.Add(txtBio);
            y += 90;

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
            txtFullName.Text = _director.FullName;
            if (_director.BirthDate.HasValue)
                dtpBirthDate.Value = _director.BirthDate.Value;
            txtCountry.Text = _director.Country ?? "";
            txtBio.Text = _director.Bio ?? "";
            txtPhotoPath.Text = _director.PhotoPath ?? "";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Укажите ФИО режиссёра", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var director = new Director
            {
                Id = _director?.Id ?? DataStore.NextDirectorId(),
                FullName = txtFullName.Text.Trim(),
                BirthDate = dtpBirthDate.Value,
                Country = string.IsNullOrWhiteSpace(txtCountry.Text) ? null : txtCountry.Text.Trim(),
                Bio = string.IsNullOrWhiteSpace(txtBio.Text) ? null : txtBio.Text.Trim(),
                PhotoPath = string.IsNullOrWhiteSpace(txtPhotoPath.Text) ? null : txtPhotoPath.Text.Trim()
            };

            if (_director == null)
                DataStore.AddDirector(director);
            else
                DataStore.UpdateDirector(director);

            Result = director;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}