
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace QLNhathuoc
{
    public partial class Form1 : Form
    {
        // Kết nối SQL Server
        private string connectionString =
            @"Data Source=LAPTOP-H4R6S8JM;Initial Catalog=QLNhaThuoc;Integrated Security=True";

        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Button btnDangNhap;
        private Button btnThoat;

        public Form1()
        {
            InitializeComponent();

            TaoGiaoDien();
        }

        // ===============================
        // 1. TẠO GIAO DIỆN ĐĂNG NHẬP
        // ===============================
        private void TaoGiaoDien()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ NHÀ THUỐC";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 245, 250);

            // Panel bên trái
            Panel pnlTrai = new Panel();
            pnlTrai.Size = new Size(470, 650);
            pnlTrai.Location = new Point(0, 0);
            pnlTrai.BackColor = Color.FromArgb(15, 45, 75);
            this.Controls.Add(pnlTrai);

            // Tiêu đề bên trái
            Label lblLogo = new Label();
            lblLogo.Text = "✚";
            lblLogo.Font = new Font("Arial", 65, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.AutoSize = true;
            lblLogo.Location = new Point(175, 110);
            pnlTrai.Controls.Add(lblLogo);

            Label lblTenHeThong = new Label();
            lblTenHeThong.Text = "QUẢN LÝ NHÀ THUỐC";
            lblTenHeThong.Font = new Font("Arial", 22, FontStyle.Bold);
            lblTenHeThong.ForeColor = Color.White;
            lblTenHeThong.AutoSize = false;
            lblTenHeThong.TextAlign = ContentAlignment.MiddleCenter;
            lblTenHeThong.Size = new Size(440, 50);
            lblTenHeThong.Location = new Point(15, 230);
            pnlTrai.Controls.Add(lblTenHeThong);

            Label lblMoTa = new Label();
            lblMoTa.Text =
                "HỆ THỐNG QUẢN LÝ BÁN THUỐC\n\n" +
                "Quản lý thuốc - Nhập kho - Xuất kho\n" +
                "Quản lý đơn thuốc - Hóa đơn\n" +
                "Theo dõi số lượng và hạn sử dụng";
            lblMoTa.Font = new Font("Arial", 12);
            lblMoTa.ForeColor = Color.FromArgb(210, 225, 240);
            lblMoTa.TextAlign = ContentAlignment.MiddleCenter;
            lblMoTa.Size = new Size(420, 160);
            lblMoTa.Location = new Point(25, 300);
            pnlTrai.Controls.Add(lblMoTa);

            // Panel đăng nhập bên phải
            Panel pnlPhai = new Panel();
            pnlPhai.Size = new Size(530, 650);
            pnlPhai.Location = new Point(470, 0);
            pnlPhai.BackColor = Color.White;
            this.Controls.Add(pnlPhai);

            // Tiêu đề đăng nhập
            Label lblDangNhap = new Label();
            lblDangNhap.Text = "ĐĂNG NHẬP";
            lblDangNhap.Font = new Font("Arial", 25, FontStyle.Bold);
            lblDangNhap.ForeColor = Color.FromArgb(15, 45, 75);
            lblDangNhap.AutoSize = true;
            lblDangNhap.Location = new Point(135, 105);
            pnlPhai.Controls.Add(lblDangNhap);

            Label lblHuongDan = new Label();
            lblHuongDan.Text = "Vui lòng đăng nhập để sử dụng hệ thống";
            lblHuongDan.Font = new Font("Arial", 10);
            lblHuongDan.ForeColor = Color.Gray;
            lblHuongDan.AutoSize = true;
            lblHuongDan.Location = new Point(105, 155);
            pnlPhai.Controls.Add(lblHuongDan);

            // Nhãn tài khoản
            Label lblTaiKhoan = new Label();
            lblTaiKhoan.Text = "Tên đăng nhập";
            lblTaiKhoan.Font = new Font("Arial", 11, FontStyle.Bold);
            lblTaiKhoan.Location = new Point(65, 220);
            lblTaiKhoan.AutoSize = true;
            pnlPhai.Controls.Add(lblTaiKhoan);

            // Ô nhập tài khoản
            txtTenDangNhap = new TextBox();
            txtTenDangNhap.Font = new Font("Arial", 12);
            txtTenDangNhap.Location = new Point(65, 250);
            txtTenDangNhap.Size = new Size(390, 35);
            txtTenDangNhap.BorderStyle = BorderStyle.FixedSingle;
            pnlPhai.Controls.Add(txtTenDangNhap);

            // Nhãn mật khẩu
            Label lblMatKhau = new Label();
            lblMatKhau.Text = "Mật khẩu";
            lblMatKhau.Font = new Font("Arial", 11, FontStyle.Bold);
            lblMatKhau.Location = new Point(65, 315);
            lblMatKhau.AutoSize = true;
            pnlPhai.Controls.Add(lblMatKhau);

            // Ô nhập mật khẩu
            txtMatKhau = new TextBox();
            txtMatKhau.Font = new Font("Arial", 12);
            txtMatKhau.Location = new Point(65, 345);
            txtMatKhau.Size = new Size(390, 35);
            txtMatKhau.UseSystemPasswordChar = true;
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            pnlPhai.Controls.Add(txtMatKhau);

            // Nút đăng nhập
            btnDangNhap = new Button();
            btnDangNhap.Text = "ĐĂNG NHẬP";
            btnDangNhap.Font = new Font("Arial", 12, FontStyle.Bold);
            btnDangNhap.Size = new Size(390, 48);
            btnDangNhap.Location = new Point(65, 420);
            btnDangNhap.BackColor = Color.FromArgb(25, 115, 180);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.Cursor = Cursors.Hand;
            btnDangNhap.Click += btnDangNhap_Click;
            pnlPhai.Controls.Add(btnDangNhap);

            // Nút thoát
            btnThoat = new Button();
            btnThoat.Text = "THOÁT";
            btnThoat.Font = new Font("Arial", 11, FontStyle.Bold);
            btnThoat.Size = new Size(390, 43);
            btnThoat.Location = new Point(65, 485);
            btnThoat.BackColor = Color.FromArgb(235, 240, 245);
            btnThoat.ForeColor = Color.FromArgb(15, 45, 75);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.Click += btnThoat_Click;
            pnlPhai.Controls.Add(btnThoat);

            // Thông tin cuối trang
            Label lblFooter = new Label();
            lblFooter.Text = "PHẦN MỀM QUẢN LÝ BÁN THUỐC";
            lblFooter.Font = new Font("Arial", 9);
            lblFooter.ForeColor = Color.Gray;
            lblFooter.AutoSize = true;
            lblFooter.Location = new Point(120, 570);
            pnlPhai.Controls.Add(lblFooter);

            // Enter để đăng nhập
            this.AcceptButton = btnDangNhap;
        }

        // ===============================
        // 2. MÃ HÓA MẬT KHẨU SHA256
        // ===============================
        private string MaHoaMatKhau(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder result = new StringBuilder();

                foreach (byte b in hash)
                {
                    result.Append(b.ToString("X2"));
                }

                return result.ToString();
            }
        }

        // ===============================
        // 3. XỬ LÝ ĐĂNG NHẬP
        // ===============================
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (tenDangNhap == "" || matKhau == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ thông tin!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        SELECT COUNT(*)
                        FROM TaiKhoan
                        WHERE TenDangNhap = @TenDangNhap
                        AND MatKhauHash = @MatKhauHash";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@TenDangNhap", tenDangNhap
                        );

                        cmd.Parameters.AddWithValue(
                            "@MatKhauHash",
                            MaHoaMatKhau(matKhau)
                        );

                        int ketQua = Convert.ToInt32(
                            cmd.ExecuteScalar()
                        );

                        if (ketQua > 0)
                        {
                            MessageBox.Show(
                                "Đăng nhập thành công!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            // Chuyển sang giao diện chính
                            Form2 frm = new Form2();
                            frm.FormClosed += (s, args) =>
                            {
                                this.Close();
                            };

                            frm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Tên đăng nhập hoặc mật khẩu không đúng!",
                                "Lỗi đăng nhập",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );

                            txtMatKhau.Clear();
                            txtMatKhau.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối SQL Server!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ===============================
        // 4. NÚT THOÁT
        // ===============================

        // NÚT THOÁT
        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Bạn có chắc chắn muốn thoát?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // SỰ KIỆN FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            // Khởi tạo form đăng nhập
        }

    } // Kết thúc class Form1

} // Kết thúc namespace QLNhathuoc
