
using QLNhaThuoc;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLNhathuoc
{
    public class Form2 : Form
    {
        // ==========================================
        // 1. KET NOI SQL SERVER
        // ==========================================

        private readonly string connectionString =
            @"Data Source=LAPTOP-H4R6S8JM;
              Initial Catalog=QLNhaThuoc;
              Integrated Security=True;
              TrustServerCertificate=True;";

        // ==========================================
        // 2. CAC THANH PHAN GIAO DIEN
        // ==========================================

        private TableLayoutPanel rootLayout;
        private Panel sidebar;
        private Panel mainPanel;
        private Panel header;
        private Panel contentHost;

        private Label lblTieuDe;
        private Label lblNgay;
        private Label lblTaiKhoan;

        private Label lblTongThuoc;
        private Label lblTonKho;
        private Label lblSapHetHan;
        private Label lblHetHan;
        private Label lblDoanhThu;
        private Label lblSoHoaDon;
        private Label lblTrangThai;

        private DataGridView dgvSapHetHan;
        private DataGridView dgvHetHan;
        private DataGridView dgvHoaDon;
        private DataGridView dgvPhieuNhap;

        private Timer clockTimer;

        private Button nutDangChon;

        private string trangHienTai = "Trang chủ";

        // ==========================================
        // 3. CONSTRUCTOR
        // ==========================================

        public Form2()
        {
            TaoGiaoDienChinh();

            this.Load += Form2_Load;

            clockTimer = new Timer();
            clockTimer.Interval = 1000;

            clockTimer.Tick += (s, e) =>
            {
                if (lblNgay != null)
                {
                    lblNgay.Text = DateTime.Now.ToString(
                        "dddd, dd/MM/yyyy HH:mm:ss"
                    );
                }
            };

            clockTimer.Start();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            HienThiTrangChu();
        }

        // ==========================================
        // 4. TAO BO CUC CHINH
        // ==========================================

        private void TaoGiaoDienChinh()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ NHÀ THUỐC";
            this.Size = new Size(1400, 850);
            this.MinimumSize = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 247, 251);

            rootLayout = new TableLayoutPanel();
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Padding = new Padding(0);
            rootLayout.ColumnCount = 2;
            rootLayout.RowCount = 1;

            rootLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 260)
            );

            rootLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100)
            );

            rootLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100)
            );

            this.Controls.Add(rootLayout);

            // SIDEBAR

            sidebar = new Panel();
            sidebar.Dock = DockStyle.Fill;
            sidebar.BackColor = Color.FromArgb(15, 45, 75);
            sidebar.Margin = new Padding(0);

            rootLayout.Controls.Add(sidebar, 0, 0);

            TaoMenu();

            // MAIN PANEL

            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.FromArgb(244, 247, 251);
            mainPanel.Margin = new Padding(0);

            rootLayout.Controls.Add(mainPanel, 1, 0);

            // HEADER

            header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 75;
            header.BackColor = Color.White;

            mainPanel.Controls.Add(header);

            TaoHeader();

            // VUNG NOI DUNG

            contentHost = new Panel();
            contentHost.Dock = DockStyle.Fill;
            contentHost.BackColor = Color.FromArgb(244, 247, 251);
            contentHost.Padding = new Padding(0);

            mainPanel.Controls.Add(contentHost);

            header.BringToFront();
        }

        // ==========================================
        // 5. TAO MENU BEN TRAI
        // ==========================================

        private void TaoMenu()
        {
            sidebar.Controls.Clear();
            sidebar.BackColor = Color.FromArgb(15, 45, 75);

            Label title = new Label();

            title.Text = "QUẢN LÝ\nNHÀ THUỐC";
            title.Font = new Font("Arial", 21, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.TextAlign = ContentAlignment.MiddleCenter;
            title.Dock = DockStyle.Top;
            title.Height = 145;

            sidebar.Controls.Add(title);

            string[] menus =
            {
                "Trang chủ",
                "Quản lý danh mục thuốc",
                "Quản lý nhà cung cấp và nhập thuốc",
                "Quản lý bán thuốc",
                "Quản lý kho thuốc",
                "Thống kê"
            };

            string[] icons =
            {
                "🏠",
                "💊",
                "📦",
                "🛒",
                "🏥",
                "📊"
            };

            int y = 155;

            for (int i = 0; i < menus.Length; i++)
            {
                string tenChucNang = menus[i];

                Button btn = new Button();

                btn.Text = "  " + icons[i] + "  " + tenChucNang;
                btn.Font = new Font("Arial", 9, FontStyle.Bold);
                btn.ForeColor = Color.White;
                btn.BackColor = Color.FromArgb(15, 45, 75);

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Size = new Size(250, 55);
                btn.Location = new Point(5, y);
                btn.Padding = new Padding(8, 0, 5, 0);
                btn.Cursor = Cursors.Hand;

                btn.Tag = tenChucNang;
                btn.Click += Menu_Click;

                sidebar.Controls.Add(btn);

                y += 62;

                if (i == 0)
                {
                    nutDangChon = btn;
                    btn.BackColor = Color.FromArgb(35, 105, 155);
                }
            }
        }

        // ==========================================
        // 6. XU LY KHI NHAN MENU
        // ==========================================


        private void Menu_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (btn == null || btn.Tag == null)
                return;

            string page = btn.Tag.ToString();

            if (nutDangChon != null)
            {
                nutDangChon.BackColor = Color.FromArgb(15, 45, 75);
            }

            nutDangChon = btn;
            nutDangChon.BackColor = Color.FromArgb(35, 105, 155);

            trangHienTai = page;
            lblTieuDe.Text = page.ToUpper();

            if (page == "Trang chủ")
            {
                HienThiTrangChu();
            }
            else if (page == "Quản lý danh mục thuốc")
            {
                HienThiFormCon(new FormDanhMucThuoc());
            }
            else if (page == "Quản lý nhà cung cấp và nhập thuốc")
            {
                HienThiFormCon(new FormNhapThuoc());
            }
            else if (page == "Quản lý bán thuốc")
            {
                HienThiFormCon(new FormBanThuoc());
            }
            else if (page == "Quản lý kho thuốc")
            {
                lblTieuDe.Text = "QUẢN LÝ KHO THUỐC";
                HienThiFormCon(new FormKhoThuoc());
            }
            else if (page == "Thống kê")
            {
                lblTieuDe.Text = "THỐNG KÊ";
                HienThiFormCon(new FormThongKe());
            }
            else
            {
                HienThiTrangChucNang(page);
            }
        }


        // ==========================================
        // 7. TAO HEADER
        // ==========================================

        private void TaoHeader()
        {
            lblTieuDe = new Label();

            lblTieuDe.Text = "TRANG CHỦ";
            lblTieuDe.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(20, 55, 85);
            lblTieuDe.Location = new Point(25, 10);
            lblTieuDe.AutoSize = true;

            header.Controls.Add(lblTieuDe);

            lblNgay = new Label();

            lblNgay.Font = new Font("Arial", 9);
            lblNgay.ForeColor = Color.Gray;
            lblNgay.Location = new Point(25, 43);
            lblNgay.AutoSize = true;

            lblNgay.Text = DateTime.Now.ToString(
                "dddd, dd/MM/yyyy HH:mm:ss"
            );

            header.Controls.Add(lblNgay);

            lblTaiKhoan = new Label();

            lblTaiKhoan.Text = "Tài khoản: admin";
            lblTaiKhoan.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTaiKhoan.ForeColor = Color.FromArgb(30, 90, 140);
            lblTaiKhoan.AutoSize = true;
            lblTaiKhoan.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            lblTaiKhoan.Location = new Point(
                header.ClientSize.Width - 300, 28
            );

            header.Controls.Add(lblTaiKhoan);

            Button btnLamMoi = new Button();

            btnLamMoi.Text = "LÀM MỚI";
            btnLamMoi.Size = new Size(100, 35);

            btnLamMoi.Location = new Point(
                header.ClientSize.Width - 125, 20
            );

            btnLamMoi.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            btnLamMoi.BackColor = Color.FromArgb(35, 105, 155);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.FlatAppearance.BorderSize = 0;



            btnLamMoi.Click += (s, e) =>
            {
                if (trangHienTai == "Trang chủ")
                {
                    HienThiTrangChu();
                }
                else if (trangHienTai == "Quản lý danh mục thuốc")
                {
                    HienThiFormCon(new FormDanhMucThuoc());
                }
                else if (trangHienTai == "Quản lý nhà cung cấp và nhập thuốc")
                {
                    HienThiFormCon(new FormNhapThuoc());
                }
                else if (trangHienTai == "Quản lý bán thuốc")
                {
                    MessageBox.Show(
                        "Để tránh mất giỏ hàng, hãy hoàn tất giao dịch trước khi tải lại trang bán thuốc.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else if (trangHienTai == "Quản lý kho thuốc")
                {
                    HienThiFormCon(new FormKhoThuoc());
                }
                else if (trangHienTai == "Thống kê")
                {
                    HienThiFormCon(new FormThongKe());
                }
            };



            header.Controls.Add(btnLamMoi);
        }

        // ==========================================
        // 8. HIEN THI TRANG CHU
        // ==========================================

        private void HienThiTrangChu()
        {
            trangHienTai = "Trang chủ";

            lblTieuDe.Text = "TRANG CHỦ";

            contentHost.Controls.Clear();

            FlowLayoutPanel body = new FlowLayoutPanel();

            body.Dock = DockStyle.Fill;
            body.AutoScroll = true;
            body.FlowDirection = FlowDirection.TopDown;
            body.WrapContents = false;
            body.Padding = new Padding(20);
            body.BackColor = Color.FromArgb(244, 247, 251);

            contentHost.Controls.Add(body);

            TaoDashboard(body);

            LoadDashboardData();
        }

        // ==========================================
        // 9. TAO DASHBOARD
        // ==========================================

        private void TaoDashboard(FlowLayoutPanel body)
        {
            Label welcome = new Label();

            welcome.Text = "TỔNG QUAN HOẠT ĐỘNG NHÀ THUỐC";
            welcome.Font = new Font("Arial", 16, FontStyle.Bold);
            welcome.ForeColor = Color.FromArgb(20, 55, 85);
            welcome.AutoSize = true;
            welcome.Margin = new Padding(5, 5, 5, 18);

            body.Controls.Add(welcome);

            // 6 THE THONG KE

            TableLayoutPanel cards = new TableLayoutPanel();

            cards.ColumnCount = 3;
            cards.RowCount = 2;
            cards.Width = 1050;
            cards.Height = 230;
            cards.Margin = new Padding(0, 0, 0, 15);

            for (int i = 0; i < 3; i++)
            {
                cards.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 33.33f)
                );
            }

            for (int i = 0; i < 2; i++)
            {
                cards.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 50)
                );
            }

            body.Controls.Add(cards);

            lblTongThuoc = ThemCard(
                cards, 0, 0,
                "TỔNG SỐ THUỐC", "0",
                Color.FromArgb(45, 125, 200)
            );

            lblTonKho = ThemCard(
                cards, 1, 0,
                "TỔNG SỐ LƯỢNG TỒN", "0",
                Color.FromArgb(30, 155, 110)
            );

            lblSapHetHan = ThemCard(
                cards, 2, 0,
                "LÔ SẮP HẾT HẠN", "0",
                Color.FromArgb(220, 155, 40)
            );

            lblHetHan = ThemCard(
                cards, 0, 1,
                "LÔ ĐÃ HẾT HẠN", "0",
                Color.FromArgb(205, 75, 75)
            );

            lblDoanhThu = ThemCard(
                cards, 1, 1,
                "DOANH THU HÔM NAY", "0 đ",
                Color.FromArgb(45, 125, 200)
            );

            lblSoHoaDon = ThemCard(
                cards, 2, 1,
                "HÓA ĐƠN HÔM NAY", "0",
                Color.FromArgb(125, 95, 190)
            );

            // BANG CANH BAO

            TableLayoutPanel alertLayout = new TableLayoutPanel();

            alertLayout.ColumnCount = 2;
            alertLayout.RowCount = 1;
            alertLayout.Width = 1050;
            alertLayout.Height = 300;
            alertLayout.Margin = new Padding(0, 0, 0, 15);

            alertLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50)
            );

            alertLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50)
            );

            body.Controls.Add(alertLayout);

            Panel pnlSapHetHan = TaoSection("THUỐC SẮP HẾT HẠN");
            Panel pnlHetHan = TaoSection("THUỐC ĐÃ HẾT HẠN");

            dgvSapHetHan = TaoDataGridView();
            dgvHetHan = TaoDataGridView();

            pnlSapHetHan.Controls.Add(dgvSapHetHan);
            pnlHetHan.Controls.Add(dgvHetHan);

            alertLayout.Controls.Add(pnlSapHetHan, 0, 0);
            alertLayout.Controls.Add(pnlHetHan, 1, 0);

            // HOA DON VA PHIEU NHAP

            TableLayoutPanel recentLayout = new TableLayoutPanel();

            recentLayout.ColumnCount = 2;
            recentLayout.RowCount = 1;
            recentLayout.Width = 1050;
            recentLayout.Height = 300;
            recentLayout.Margin = new Padding(0, 0, 0, 15);

            recentLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50)
            );

            recentLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50)
            );

            body.Controls.Add(recentLayout);

            Panel pnlHoaDon = TaoSection("5 HÓA ĐƠN GẦN ĐÂY");
            Panel pnlPhieuNhap = TaoSection("5 PHIẾU NHẬP GẦN ĐÂY");

            dgvHoaDon = TaoDataGridView();
            dgvPhieuNhap = TaoDataGridView();

            pnlHoaDon.Controls.Add(dgvHoaDon);
            pnlPhieuNhap.Controls.Add(dgvPhieuNhap);

            recentLayout.Controls.Add(pnlHoaDon, 0, 0);
            recentLayout.Controls.Add(pnlPhieuNhap, 1, 0);

            // TRANG THAI KET NOI

            lblTrangThai = new Label();

            lblTrangThai.Text = "Đang tải dữ liệu...";
            lblTrangThai.AutoSize = true;
            lblTrangThai.ForeColor = Color.Gray;
            lblTrangThai.Margin = new Padding(5, 10, 5, 20);

            body.Controls.Add(lblTrangThai);

            // CO GIAN THEO KICH THUOC

            body.Resize += (s, e) =>
            {
                int w = Math.Max(650, body.ClientSize.Width - 65);

                cards.Width = w;
                alertLayout.Width = w;
                recentLayout.Width = w;
            };
        }

        // ==========================================
        // 10. TAO THE THONG KE
        // ==========================================

        private Label ThemCard(
            TableLayoutPanel layout,
            int column,
            int row,
            string title,
            string value,
            Color color)
        {
            Panel card = new Panel();

            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(7);
            card.BackColor = Color.White;

            Label lblTitle = new Label();

            lblTitle.Text = title;
            lblTitle.Font = new Font("Arial", 9, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gray;
            lblTitle.Location = new Point(15, 18);
            lblTitle.AutoSize = true;

            card.Controls.Add(lblTitle);

            Label lblValue = new Label();

            lblValue.Text = value;
            lblValue.Font = new Font("Arial", 20, FontStyle.Bold);
            lblValue.ForeColor = color;
            lblValue.Location = new Point(15, 55);
            lblValue.AutoSize = true;

            card.Controls.Add(lblValue);

            Panel line = new Panel();

            line.Dock = DockStyle.Left;
            line.Width = 5;
            line.BackColor = color;

            card.Controls.Add(line);

            layout.Controls.Add(card, column, row);

            return lblValue;
        }

        // ==========================================
        // 11. TAO KHUNG SECTION
        // ==========================================

        private Panel TaoSection(string title)
        {
            Panel panel = new Panel();

            panel.Dock = DockStyle.Fill;
            panel.Margin = new Padding(5);
            panel.BackColor = Color.White;

            Label lbl = new Label();

            lbl.Text = title;
            lbl.Font = new Font("Arial", 10, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(25, 60, 90);
            lbl.Dock = DockStyle.Top;
            lbl.Height = 40;
            lbl.Padding = new Padding(12, 0, 0, 0);
            lbl.TextAlign = ContentAlignment.MiddleLeft;

            panel.Controls.Add(lbl);

            return panel;
        }

        // ==========================================
        // 12. TAO DATAGRIDVIEW
        // ==========================================

        private DataGridView TaoDataGridView()
        {
            DataGridView dgv = new DataGridView();

            dgv.Dock = DockStyle.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(225, 235, 245);

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(20, 50, 80);

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9, FontStyle.Bold);

            dgv.DefaultCellStyle.Font = new Font("Arial", 9);
            dgv.ColumnHeadersHeight = 38;
            dgv.RowTemplate.Height = 32;
            dgv.AutoGenerateColumns = true;

            return dgv;
        }

        // ==========================================
        // 13. HAM TRUY VAN SQL SERVER
        // ==========================================

        private DataTable LayDuLieu(string sql)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            using (SqlDataAdapter adapter =
                new SqlDataAdapter(sql, conn))
            {
                conn.Open();
                adapter.Fill(dt);
            }

            return dt;
        }

        private object LayGiaTri(string sql)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            using (SqlCommand cmd =
                new SqlCommand(sql, conn))
            {
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        // ==========================================
        // 14. TAI DU LIEU DASHBOARD
        // ==========================================

        private void LoadDashboardData()
        {
            if (lblTrangThai == null)
                return;

            try
            {
                lblTrangThai.Text = "Đang kết nối SQL Server...";

                // TONG SO THUOC

                int tongThuoc = Convert.ToInt32(
                    LayGiaTri(
                        @"SELECT COUNT(*)
                          FROM Thuoc
                          WHERE TrangThai = 1"
                    )
                );

                // TONG SO LUONG TON

                int tonKho = Convert.ToInt32(
                    LayGiaTri(
                        @"SELECT ISNULL(SUM(SoLuongTon), 0)
                          FROM LoThuoc
                          WHERE HanSuDung >= CAST(GETDATE() AS DATE)"
                    )
                );

                // LO SAP HET HAN

                int sapHetHan = Convert.ToInt32(
                    LayGiaTri(
                        @"SELECT COUNT(*)
                          FROM LoThuoc
                          WHERE HanSuDung >= CAST(GETDATE() AS DATE)
                          AND HanSuDung <= DATEADD(
                              DAY, 30, CAST(GETDATE() AS DATE)
                          )
                          AND SoLuongTon > 0"
                    )
                );

                // LO DA HET HAN

                int hetHan = Convert.ToInt32(
                    LayGiaTri(
                        @"SELECT COUNT(*)
                          FROM LoThuoc
                          WHERE HanSuDung < CAST(GETDATE() AS DATE)
                          AND SoLuongTon > 0"
                    )
                );

                // DOANH THU HOM NAY

                decimal doanhThu = Convert.ToDecimal(
                    LayGiaTri(
                        @"SELECT ISNULL(SUM(TongTien), 0)
                          FROM HoaDon
                          WHERE NgayBan >= CAST(GETDATE() AS DATE)
                          AND NgayBan < DATEADD(
                              DAY, 1, CAST(GETDATE() AS DATE)
                          )"
                    )
                );

                // SO HOA DON HOM NAY

                int soHoaDon = Convert.ToInt32(
                    LayGiaTri(
                        @"SELECT COUNT(*)
                          FROM HoaDon
                          WHERE NgayBan >= CAST(GETDATE() AS DATE)
                          AND NgayBan < DATEADD(
                              DAY, 1, CAST(GETDATE() AS DATE)
                          )"
                    )
                );

                // HIEN THI DU LIEU

                lblTongThuoc.Text = tongThuoc.ToString("N0");
                lblTonKho.Text = tonKho.ToString("N0");
                lblSapHetHan.Text = sapHetHan.ToString("N0");
                lblHetHan.Text = hetHan.ToString("N0");
                lblDoanhThu.Text = doanhThu.ToString("N0") + " đ";
                lblSoHoaDon.Text = soHoaDon.ToString("N0");

                // TAI CAC BANG

                LoadCanhBaoSapHetHan();
                LoadCanhBaoHetHan();
                LoadHoaDonGanDay();
                LoadPhieuNhapGanDay();

                lblTrangThai.Text =
                    "Kết nối SQL Server thành công. " +
                    "Dữ liệu lấy trực tiếp từ QLNhaThuoc.";

                lblTrangThai.ForeColor =
                    Color.FromArgb(25, 145, 90);
            }
            catch (Exception ex)
            {
                lblTrangThai.Text =
                    "Không thể tải dữ liệu từ SQL Server.";

                lblTrangThai.ForeColor = Color.Red;

                MessageBox.Show(
                    "Lỗi tải Dashboard:\n\n" +
                    ex.Message +
                    "\n\nKiểm tra tên Server, database, bảng và tên cột trong SQL Server.",
                    "Lỗi SQL Server",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 15. THUOC SAP HET HAN
        // ==========================================

        private void LoadCanhBaoSapHetHan()
        {
            string sql = @"
                SELECT
                    lt.MaLo AS [Mã lô],
                    t.TenThuoc AS [Tên thuốc],
                    lt.SoLo AS [Số lô],
                    lt.SoLuongTon AS [Tồn kho],
                    lt.HanSuDung AS [Hạn sử dụng],
                    DATEDIFF(
                        DAY,
                        CAST(GETDATE() AS DATE),
                        lt.HanSuDung
                    ) AS [Còn lại (ngày)]
                FROM LoThuoc lt
                INNER JOIN Thuoc t
                    ON lt.MaThuoc = t.MaThuoc
                WHERE
                    lt.HanSuDung >= CAST(GETDATE() AS DATE)
                    AND lt.HanSuDung <= DATEADD(
                        DAY, 30, CAST(GETDATE() AS DATE)
                    )
                    AND lt.SoLuongTon > 0
                ORDER BY lt.HanSuDung ASC";

            dgvSapHetHan.DataSource = LayDuLieu(sql);

            if (dgvSapHetHan.Columns["Hạn sử dụng"] != null)
            {
                dgvSapHetHan.Columns["Hạn sử dụng"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        // ==========================================
        // 16. THUOC DA HET HAN
        // ==========================================

        private void LoadCanhBaoHetHan()
        {
            string sql = @"
                SELECT
                    lt.MaLo AS [Mã lô],
                    t.TenThuoc AS [Tên thuốc],
                    lt.SoLo AS [Số lô],
                    lt.SoLuongTon AS [Tồn kho],
                    lt.HanSuDung AS [Hạn sử dụng]
                FROM LoThuoc lt
                INNER JOIN Thuoc t
                    ON lt.MaThuoc = t.MaThuoc
                WHERE
                    lt.HanSuDung < CAST(GETDATE() AS DATE)
                    AND lt.SoLuongTon > 0
                ORDER BY lt.HanSuDung ASC";

            dgvHetHan.DataSource = LayDuLieu(sql);

            if (dgvHetHan.Columns["Hạn sử dụng"] != null)
            {
                dgvHetHan.Columns["Hạn sử dụng"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        // ==========================================
        // 17. HOA DON GAN DAY
        // ==========================================

        private void LoadHoaDonGanDay()
        {
            string sql = @"
                SELECT TOP 5
                    hd.MaHD AS [Mã hóa đơn],
                    hd.NgayBan AS [Ngày bán],
                    hd.TongTien AS [Tổng tiền],
                    hd.PhuongThucTT AS [Thanh toán]
                FROM HoaDon hd
                ORDER BY hd.NgayBan DESC";

            dgvHoaDon.DataSource = LayDuLieu(sql);

            if (dgvHoaDon.Columns["Ngày bán"] != null)
            {
                dgvHoaDon.Columns["Ngày bán"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            if (dgvHoaDon.Columns["Tổng tiền"] != null)
            {
                dgvHoaDon.Columns["Tổng tiền"]
                    .DefaultCellStyle.Format = "N0";
            }
        }

        // ==========================================
        // 18. PHIEU NHAP GAN DAY
        // ==========================================

        private void LoadPhieuNhapGanDay()
        {
            string sql = @"
                SELECT TOP 5
                    pn.MaPN AS [Mã phiếu nhập],
                    pn.NgayNhap AS [Ngày nhập],
                    ncc.TenNCC AS [Nhà cung cấp],
                    pn.TongTien AS [Tổng tiền]
                FROM PhieuNhap pn
                INNER JOIN NhaCungCap ncc
                    ON pn.MaNCC = ncc.MaNCC
                ORDER BY pn.NgayNhap DESC";

            dgvPhieuNhap.DataSource = LayDuLieu(sql);

            if (dgvPhieuNhap.Columns["Ngày nhập"] != null)
            {
                dgvPhieuNhap.Columns["Ngày nhập"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            if (dgvPhieuNhap.Columns["Tổng tiền"] != null)
            {
                dgvPhieuNhap.Columns["Tổng tiền"]
                    .DefaultCellStyle.Format = "N0";
            }
        }

        // ==========================================
        // 19. HIEN THI CAC TRANG CHUC NANG
        // ==========================================

        private void HienThiTrangChucNang(string tenTrang)
        {
            trangHienTai = tenTrang;

            lblTieuDe.Text = tenTrang.ToUpper();

            // CHI XOA NOI DUNG BEN PHAI
            // KHONG XOA SIDEBAR VA HEADER

            contentHost.Controls.Clear();

            Panel page = new Panel();

            page.Dock = DockStyle.Fill;
            page.Padding = new Padding(25);
            page.BackColor = Color.FromArgb(244, 247, 251);

            contentHost.Controls.Add(page);

            // TIEU DE TRANG

            Label title = new Label();

            title.Text = tenTrang.ToUpper();
            title.Font = new Font("Arial", 19, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(20, 55, 85);
            title.Location = new Point(20, 20);
            title.AutoSize = true;

            page.Controls.Add(title);

            // KHUNG NOI DUNG

            Panel content = new Panel();

            content.Location = new Point(20, 75);
            content.Size = new Size(900, 550);

            content.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            content.BackColor = Color.White;

            page.Controls.Add(content);

            // THONG BAO

            Label message = new Label();

            message.Text =
                "KHU VỰC NỘI DUNG: " + tenTrang +
                "\n\nTrang này hiện là giao diện khung. " +
                "\nCác chức năng nghiệp vụ và dữ liệu SQL Server sẽ được tích hợp tiếp.";

            message.Font = new Font("Arial", 12);
            message.ForeColor = Color.Gray;
            message.TextAlign = ContentAlignment.MiddleCenter;
            message.Dock = DockStyle.Fill;

            content.Controls.Add(message);
        }

        // ==========================================
        // 20. NHUNG FORM CHUC NANG VAO CONTENT
        // ==========================================

        private void HienThiFormCon(Form childForm)
        {
            contentHost.Controls.Clear();

            childForm.TopLevel = false;

            childForm.FormBorderStyle =
                FormBorderStyle.None;

            childForm.Dock = DockStyle.Fill;

            contentHost.Controls.Add(childForm);

            childForm.Show();
        }

        // ==========================================
        // 21. GIAI PHONG TAI NGUYEN
        // ==========================================

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (clockTimer != null)
            {
                clockTimer.Stop();
                clockTimer.Dispose();
            }

            base.OnFormClosed(e);
        }
    }
}
