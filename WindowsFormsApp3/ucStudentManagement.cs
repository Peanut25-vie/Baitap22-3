using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public class ucStudentManagement : UserControl
    {
        TextBox txtMaSV, txtTenSV, txtLop, txtTimKiem;
        ComboBox cbGioiTinh;
        DateTimePicker dtpNgaySinh;
        DataGridView dgvSV;
        Button btnThem, btnSua, btnXoa, btnLamMoi, btnTim;

        DataClasses1DataContext db = new DataClasses1DataContext();

        public ucStudentManagement()
        {
            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 180 };

            pnlTop.Controls.Add(new Label { Text = "Mã SV:", Location = new Point(20, 20), AutoSize = true });
            txtMaSV = new TextBox { Location = new Point(90, 18), Width = 200 };
            pnlTop.Controls.Add(txtMaSV);

            pnlTop.Controls.Add(new Label { Text = "Tên SV:", Location = new Point(20, 60), AutoSize = true });
            txtTenSV = new TextBox { Location = new Point(90, 58), Width = 200 };
            pnlTop.Controls.Add(txtTenSV);

            pnlTop.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(20, 100), AutoSize = true });
            cbGioiTinh = new ComboBox { Location = new Point(90, 98), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cbGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ", "Khác" });
            pnlTop.Controls.Add(cbGioiTinh);

            pnlTop.Controls.Add(new Label { Text = "Ngày sinh:", Location = new Point(350, 20), AutoSize = true });
            dtpNgaySinh = new DateTimePicker { Location = new Point(420, 18), Width = 200, Format = DateTimePickerFormat.Short };
            pnlTop.Controls.Add(dtpNgaySinh);

            pnlTop.Controls.Add(new Label { Text = "Mã Lớp:", Location = new Point(350, 60), AutoSize = true });
            txtLop = new TextBox { Location = new Point(420, 58), Width = 200 };
            pnlTop.Controls.Add(txtLop);

            txtTimKiem = new TextBox { Location = new Point(640, 18), Width = 200 };
            pnlTop.Controls.Add(txtTimKiem);
            btnTim = new Button { Text = "Tìm kiếm", Location = new Point(640, 57), Width = 80 };
            pnlTop.Controls.Add(btnTim);

            int btnY = 140;
            btnThem = new Button { Text = "Thêm", Location = new Point(20, btnY), Width = 80 };
            btnSua = new Button { Text = "Sửa", Location = new Point(110, btnY), Width = 80 };
            btnXoa = new Button { Text = "Xóa", Location = new Point(200, btnY), Width = 80 };
            btnLamMoi = new Button { Text = "Làm Mới", Location = new Point(290, btnY), Width = 80 };
            pnlTop.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi });

            dgvSV = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

            this.Controls.Add(dgvSV);
            this.Controls.Add(pnlTop);

            // Gắn sự kiện
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => ClearInput();
            btnTim.Click += BtnTim_Click;
            dgvSV.CellClick += DgvSV_CellClick;
        }

        private void LoadData()
        {
            dgvSV.DataSource = db.SinhViens.Select(s => new { s.MaSV, s.TenSV, s.GioiTinh, s.NgaySinh, s.MaLop }).ToList();
        }

        private void ClearInput()
        {
            txtMaSV.Clear(); txtTenSV.Clear(); txtLop.Clear(); cbGioiTinh.SelectedIndex = -1; txtMaSV.Focus();
        }

        private void DgvSV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSV.Rows[e.RowIndex];
                txtMaSV.Text = row.Cells["MaSV"].Value?.ToString();
                txtTenSV.Text = row.Cells["TenSV"].Value?.ToString();
                cbGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();
                txtLop.Text = row.Cells["MaLop"].Value?.ToString();
                if (row.Cells["NgaySinh"].Value != null)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                SinhVien sv = new SinhVien
                {
                    MaSV = txtMaSV.Text,
                    TenSV = txtTenSV.Text,
                    GioiTinh = cbGioiTinh.Text,
                    NgaySinh = dtpNgaySinh.Value,
                    MaLop = txtLop.Text
                };
                db.SinhViens.InsertOnSubmit(sv);
                db.SubmitChanges();
                MessageBox.Show("Thêm sinh viên thành công!");
                LoadData(); ClearInput();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: Kiểm tra lại Mã SV (có thể trùng) hoặc Mã Lớp (phải tồn tại).\n" + ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            var sv = db.SinhViens.FirstOrDefault(s => s.MaSV == txtMaSV.Text);
            if (sv != null)
            {
                sv.TenSV = txtTenSV.Text;
                sv.GioiTinh = cbGioiTinh.Text;
                sv.NgaySinh = dtpNgaySinh.Value;
                sv.MaLop = txtLop.Text;
                db.SubmitChanges();
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            var sv = db.SinhViens.FirstOrDefault(s => s.MaSV == txtMaSV.Text);
            if (sv != null && MessageBox.Show("Xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.SinhViens.DeleteOnSubmit(sv);
                db.SubmitChanges();
                MessageBox.Show("Đã xóa!");
                LoadData(); ClearInput();
            }
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            string key = txtTimKiem.Text.ToLower();
            dgvSV.DataSource = db.SinhViens.Where(s => s.MaSV.ToLower().Contains(key) || s.TenSV.ToLower().Contains(key))
                                           .Select(s => new { s.MaSV, s.TenSV, s.GioiTinh, s.NgaySinh, s.MaLop }).ToList();
        }
    }
}