using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        // Khai báo các biến giao diện chính
        private Panel pnlMenu;
        private Panel pnlContent;
        private Button btnTabSinhVien;
        private Button btnTabLopHoc;

        // Khai báo 2 UserControl (được tách ở file khác)
        private ucStudentManagement ucStudent;
        private ucClassManagement ucClass;

        public Form1()
        {
            InitializeComponent();
            SetupMainUI(); // Gọi hàm chạy giao diện form chính
        }

        // --- PHẦN LOGIC TẠO KHUNG FORM CHÍNH ---
        private void SetupMainUI()
        {
            this.Text = "Quản lý Sinh viên và Lớp học";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Nút bấm Menu
            pnlMenu = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.WhiteSmoke };
            btnTabSinhVien = new Button { Text = "Quản lý Sinh Viên", Location = new Point(10, 10), Size = new Size(150, 30), BackColor = Color.LightBlue };
            btnTabLopHoc = new Button { Text = "Quản lý Lớp Học", Location = new Point(170, 10), Size = new Size(150, 30), BackColor = Color.LightGray };

            // Gắn sự kiện click
            btnTabSinhVien.Click += (s, e) => SwitchTab(true);
            btnTabLopHoc.Click += (s, e) => SwitchTab(false);

            pnlMenu.Controls.Add(btnTabSinhVien);
            pnlMenu.Controls.Add(btnTabLopHoc);

            // Khu vực chứa nội dung Tab
            pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlMenu);

            // Khởi tạo các UserControl từ các file class khác
            ucStudent = new ucStudentManagement { Dock = DockStyle.Fill };
            ucClass = new ucClassManagement { Dock = DockStyle.Fill };

            SwitchTab(true); // Mặc định mở tab Sinh viên
        }

        // --- PHẦN LOGIC CHUYỂN TAB ---
        private void SwitchTab(bool isStudentTab)
        {
            pnlContent.Controls.Clear();
            if (isStudentTab)
            {
                pnlContent.Controls.Add(ucStudent);
                btnTabSinhVien.BackColor = Color.LightBlue;
                btnTabLopHoc.BackColor = Color.LightGray;
            }
            else
            {
                pnlContent.Controls.Add(ucClass);
                btnTabSinhVien.BackColor = Color.LightGray;
                btnTabLopHoc.BackColor = Color.LightBlue;
            }
        }
    }
}