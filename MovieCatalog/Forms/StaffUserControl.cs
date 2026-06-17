using MovieCatalog.Data;
using MovieCatalog.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MovieCatalog.Forms
{
    public class StaffUserControl : UserControl
    {
        private DataGridView dgvStaff;
        private bool isAdmin;

        public StaffUserControl()
        {
            var currentUser = DataStore.CurrentUser;
            isAdmin = currentUser != null && currentUser.Role?.Name == "Администратор";
            this.BackColor = AppTheme.DarkBg;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = AppTheme.CardBg };
            this.Controls.Add(pnlTop);

            var lbl = new Label
            {
                Text = "👥 СПИСОК СОТРУДНИКОВ",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = AppTheme.White,
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlTop.Controls.Add(lbl);

            dgvStaff = CreateStyledGrid();
            dgvStaff.Dock = DockStyle.Fill;
            this.Controls.Add(dgvStaff);

            if (isAdmin)
            {
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", Visible = false });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "Login", HeaderText = "ЛОГИН", Width = 150 });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", HeaderText = "ФИО СОТРУДНИКА", Width = 300 });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "Position", HeaderText = "ДОЛЖНОСТЬ", Width = 200 });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "Role", HeaderText = "РОЛЬ", Width = 180 });

                var btnChangeRole = new Button
                {
                    Text = "Изменить роль",
                    Size = new Size(140, 30),
                    BackColor = AppTheme.Orange,
                    ForeColor = AppTheme.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.FontSmall,
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnChangeRole.FlatAppearance.BorderSize = 0;
                btnChangeRole.Location = new Point(pnlTop.Width - 160, 7);
                btnChangeRole.Click += (s, e) => ChangeUserRole();
                pnlTop.Controls.Add(btnChangeRole);

                pnlTop.Resize += (s, e) => { btnChangeRole.Location = new Point(pnlTop.Width - 160, 7); };
            }
            else
            {
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", HeaderText = "ФИО СОТРУДНИКА", Width = 350 });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "Position", HeaderText = "ДОЛЖНОСТЬ", Width = 300 });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "Role", HeaderText = "РОЛЬ", Width = 200 });
            }

            RefreshStaff();
        }

        private void RefreshStaff()
        {
            dgvStaff.Rows.Clear();
            foreach (var u in DataStore.Users)
            {
                string roleName = u.Role?.Name ?? "Сотрудник";
                if (isAdmin)
                    dgvStaff.Rows.Add(u.Id, u.Login, u.FullName, u.Position, roleName);
                else
                    dgvStaff.Rows.Add(u.FullName, u.Position, roleName);
            }
        }

        private void ChangeUserRole()
        {
            if (dgvStaff.SelectedRows.Count == 0) return;
            int id = (int)dgvStaff.SelectedRows[0].Cells["Id"].Value;
            var user = DataStore.Users.Find(u => u.Id == id);
            if (user == null) return;

            var frm = new Form
            {
                Text = "Изменить роль",
                Size = new Size(320, 200),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            var lbl = new Label { Text = $"Пользователь: {user.FullName}", Location = new Point(20, 20), AutoSize = true };
            frm.Controls.Add(lbl);

            var cmb = new ComboBox
            {
                Location = new Point(20, 55),
                Size = new Size(260, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = AppTheme.DarkBg,
                ForeColor = AppTheme.White
            };

            var roles = DataStore.Roles;
            foreach (var role in roles)
                cmb.Items.Add(role.Name);

            int selectedIndex = 0;
            if (user.Role != null)
                selectedIndex = roles.FindIndex(r => r.Id == user.Role.Id);
            if (selectedIndex < 0) selectedIndex = 0;
            cmb.SelectedIndex = selectedIndex;
            frm.Controls.Add(cmb);

            var btn = new Button
            {
                Text = "Сохранить",
                Location = new Point(20, 100),
                Size = new Size(130, 36),
                BackColor = AppTheme.Orange,
                ForeColor = AppTheme.White,
                FlatStyle = FlatStyle.Flat
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s2, e2) =>
            {
                var selectedRole = roles[cmb.SelectedIndex];
                user.RoleId = selectedRole.Id;
                user.Role = selectedRole;
                user.Position = selectedRole.Name;

                DataStore.UpdateUserRole(user.Id, selectedRole.Id);
                RefreshStaff();
                frm.Close();
            };
            frm.Controls.Add(btn);
            frm.ShowDialog();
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