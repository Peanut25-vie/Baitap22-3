using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public class ucClassManagement : UserControl
    {
        // Khai báo các biến control ra toàn cục để các hàm có thể truy cập được
        TextBox txtMaID, txtMaLop, txtTenLop, txtGhiChu, txtTimKiem;
        DataGridView dgvClass;
        Button btnThem, btnSua, btnXoa, btnLamMoi, btnTim;

        // Khởi tạo kết nối LINQ to SQL
        DataClasses1DataContext db = new DataClasses1DataContext();

        public ucClassManagement()
        {
            SetupUI();      // Hàm tự tạo giao diện
            LoadData();     // Hàm tải dữ liệu từ CSDL lên DataGridView
        }

        private void SetupUI()
        {
            SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 350, BackColor = Color.LightGray };
            Panel pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(235, 245, 235), Padding = new Padding(15) };

            pnlLeft.Controls.Add(new Label { Text = "Thông tin lớp học", Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(15, 15) });

            int startY = 50; int spacing = 50;

            pnlLeft.Controls.Add(new Label { Text = "Mã ID (Tự động):", Location = new Point(15, startY), AutoSize = true });
            txtMaID = new TextBox { Location = new Point(15, startY + 20), Width = 300, ReadOnly = true, BackColor = Color.LightGray }; // ID tự tăng nên khóa lại
            pnlLeft.Controls.Add(txtMaID);

            pnlLeft.Controls.Add(new Label { Text = "Mã lớp:", Location = new Point(15, startY + spacing), AutoSize = true });
            txtMaLop = new TextBox { Location = new Point(15, startY + 20 + spacing), Width = 300 };
            pnlLeft.Controls.Add(txtMaLop);

            pnlLeft.Controls.Add(new Label { Text = "Tên lớp:", Location = new Point(15, startY + spacing * 2), AutoSize = true });
            txtTenLop = new TextBox { Location = new Point(15, startY + 20 + spacing * 2), Width = 300 };
            pnlLeft.Controls.Add(txtTenLop);

            pnlLeft.Controls.Add(new Label { Text = "Ghi chú:", Location = new Point(15, startY + spacing * 3), AutoSize = true });
            txtGhiChu = new TextBox { Location = new Point(15, startY + 20 + spacing * 3), Width = 300 };
            pnlLeft.Controls.Add(txtGhiChu);

            int btnStartY = 270;
            btnThem = new Button { Text = "Thêm", Location = new Point(15, btnStartY), Size = new Size(140, 40), BackColor = Color.FromArgb(90, 150, 220), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSua = new Button { Text = "Sửa", Location = new Point(170, btnStartY), Size = new Size(140, 40), BackColor = Color.FromArgb(100, 200, 100), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnXoa = new Button { Text = "Xóa", Location = new Point(15, btnStartY + 50), Size = new Size(140, 40), BackColor = Color.FromArgb(220, 100, 100), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(170, btnStartY + 50), Size = new Size(140, 40), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            pnlLeft.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi });

            Panel pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            Panel pnlSearch = new Panel { Dock = DockStyle.Top, Height = 60 };
            pnlSearch.Controls.Add(new Label { Text = "Tìm kiếm:", Location = new Point(10, 20), AutoSize = true });
            txtTimKiem = new TextBox { Location = new Point(80, 18), Width = 300 };
            btnTim = new Button { Text = "Tìm", Location = new Point(390, 16), Width = 80, BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            pnlSearch.Controls.AddRange(new Control[] { txtTimKiem, btnTim });

            dgvClass = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.FromArgb(220, 240, 230), AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvClass.EnableHeadersVisualStyles = false;
            dgvClass.ColumnHeadersDefaultCellStyle.BackColor = Color.LightBlue;

            pnlRight.Controls.Add(dgvClass);
            pnlRight.Controls.Add(pnlSearch);

            split.Panel1.Controls.Add(pnlLeft);
            split.Panel2.Controls.Add(pnlRight);
            this.Controls.Add(split);

            // === GẮN SỰ KIỆN CHO CÁC NÚT ===
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => ClearInput();
            btnTim.Click += BtnTim_Click;
            dgvClass.CellClick += DgvClass_CellClick;
        }

        // --- CÁC HÀM XỬ LÝ LOGIC ---

        private void LoadData()
        {
            dgvClass.DataSource = db.LopHocs.Select(l => new { l.MaID, l.MaLop, l.TenLop, l.GhiChu }).ToList();
        }

        private void ClearInput()
        {
            txtMaID.Clear(); txtMaLop.Clear(); txtTenLop.Clear(); txtGhiChu.Clear();
            txtMaLop.Focus();
        }

        private void DgvClass_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Khi click vào 1 dòng, đẩy dữ liệu ngược lên TextBox
            {
                DataGridViewRow row = dgvClass.Rows[e.RowIndex];
                txtMaID.Text = row.Cells["MaID"].Value?.ToString();
                txtMaLop.Text = row.Cells["MaLop"].Value?.ToString();
                txtTenLop.Text = row.Cells["TenLop"].Value?.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaLop.Text) || string.IsNullOrEmpty(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ Mã lớp và Tên lớp!"); return;
            }
            try
            {
                // Dùng luồng kết nối mới để thêm Lớp Học
                using (var tempDb = new DataClasses1DataContext())
                {
                    LopHoc newLop = new LopHoc
                    {
                        MaLop = txtMaLop.Text.Trim(),
                        TenLop = txtTenLop.Text.Trim(),
                        GhiChu = txtGhiChu.Text.Trim()
                    };
                    tempDb.LopHocs.InsertOnSubmit(newLop);
                    tempDb.SubmitChanges();
                }

                MessageBox.Show("Thêm lớp học thành công!");
                db = new DataClasses1DataContext(); // Làm mới bộ nhớ
                LoadData();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: Mã lớp có thể đã tồn tại!\nChi tiết: " + ex.Message);
                db = new DataClasses1DataContext(); // Xóa rác nếu bị lỗi
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            var lop = db.LopHocs.FirstOrDefault(l => l.MaLop == txtMaLop.Text);
            if (lop != null)
            {
                lop.TenLop = txtTenLop.Text;
                lop.GhiChu = txtGhiChu.Text;
                db.SubmitChanges();
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            else { MessageBox.Show("Không tìm thấy mã lớp để sửa!"); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            var lop = db.LopHocs.FirstOrDefault(l => l.MaLop == txtMaLop.Text);
            if (lop != null)
            {
                if (MessageBox.Show("Bạn có chắc chắn xóa lớp này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        db.LopHocs.DeleteOnSubmit(lop);
                        db.SubmitChanges();
                        MessageBox.Show("Xóa thành công!");
                        LoadData(); ClearInput();
                    }
                    catch { MessageBox.Show("Không thể xóa lớp này vì đang có sinh viên học!"); }
                }
            }
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.ToLower();
            dgvClass.DataSource = db.LopHocs.Where(l => l.MaLop.ToLower().Contains(keyword) || l.TenLop.ToLower().Contains(keyword))
                                            .Select(l => new { l.MaID, l.MaLop, l.TenLop, l.GhiChu }).ToList();
        }
    }
}