using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLNhathuoc
{
    public class FormKhoThuoc : Form
    {
        // =========================================
        // 1. KẾT NỐI SQL SERVER
        // =========================================

        private readonly string connectionString =
            @"Data Source=LAPTOP-H4R6S8JM;
              Initial Catalog=QLNhaThuoc;
              Integrated Security=True;
              TrustServerCertificate=True;";

        // =========================================
        // 2. MÀU SẮC GIAO DIỆN
        // =========================================

        private readonly Color mauNen =
            Color.FromArgb(244, 247, 251);

        private readonly Color mauXanh =
            Color.FromArgb(35, 105, 155);

        private readonly Color mauXanhDam =
            Color.FromArgb(15, 45, 75);

        private readonly Color mauXanhLa =
            Color.FromArgb(30, 145, 90);

        private readonly Color mauCam =
            Color.FromArgb(220, 150, 35);

        private readonly Color mauDo =
            Color.FromArgb(200, 65, 65);

        // =========================================
        // 3. KHAI BÁO GIAO DIỆN
        // =========================================

        private Panel contentHost;

        private Button btnTonKho;
        private Button btnLoThuoc;
        private Button btnLichSu;

        private DataGridView dgv;

        private TextBox txtTim;
        private ComboBox cboLoai;
        private ComboBox cboTrangThai;

        private DateTimePicker dtTu;
        private DateTimePicker dtDen;

        private CheckBox chkNgay;

        private Label[] lblThongKe;

        private int trangHienTai = 0;

        // Ngưỡng cảnh báo
        private const int NGUONG_TON = 10;
        private const int NGUONG_HSD = 30;

        // =========================================
        // 4. CONSTRUCTOR
        // =========================================

        public FormKhoThuoc()
        {
            this.Text = "Quản lý kho thuốc";

            this.BackColor = mauNen;

            this.Font = new Font("Segoe UI", 10);

            this.FormBorderStyle =
                FormBorderStyle.None;

            TaoGiaoDien();

            this.Load += (s, e) =>
            {
                HienThiTrang(0);
            };
        }

        // =========================================
        // 5. TẠO GIAO DIỆN CHÍNH
        // =========================================

        private void TaoGiaoDien()
        {
            TableLayoutPanel root =
                new TableLayoutPanel();

            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.Padding = new Padding(15);

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60)
            );

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100)
            );

            this.Controls.Add(root);

            // MENU PHỤ NẰM NGANG

            FlowLayoutPanel menu =
                new FlowLayoutPanel();

            menu.Dock = DockStyle.Fill;
            menu.WrapContents = false;
            menu.BackColor = Color.White;
            menu.AutoScroll = true;
            menu.Padding = new Padding(5);

            btnTonKho = TaoNut(
                "Quản lý tồn kho",
                190,
                mauXanh
            );

            btnLoThuoc = TaoNut(
                "Lô thuốc và hạn sử dụng",
                250,
                mauXanhDam
            );

            btnLichSu = TaoNut(
                "Lịch sử nhập - xuất kho",
                245,
                mauXanhDam
            );

            btnTonKho.Click += (s, e) =>
            {
                HienThiTrang(0);
            };

            btnLoThuoc.Click += (s, e) =>
            {
                HienThiTrang(1);
            };

            btnLichSu.Click += (s, e) =>
            {
                HienThiTrang(2);
            };

            menu.Controls.Add(btnTonKho);
            menu.Controls.Add(btnLoThuoc);
            menu.Controls.Add(btnLichSu);

            root.Controls.Add(menu, 0, 0);

            // VÙNG NỘI DUNG

            contentHost = new Panel();

            contentHost.Dock = DockStyle.Fill;
            contentHost.BackColor = mauNen;
            contentHost.Margin =
                new Padding(0, 10, 0, 0);

            root.Controls.Add(contentHost, 0, 1);
        }

        // =========================================
        // 6. CHUYỂN TRANG CHỨC NĂNG
        // =========================================

        private void HienThiTrang(int trang)
        {
            trangHienTai = trang;

            btnTonKho.BackColor =
                trang == 0 ? mauXanh : mauXanhDam;

            btnLoThuoc.BackColor =
                trang == 1 ? mauXanh : mauXanhDam;

            btnLichSu.BackColor =
                trang == 2 ? mauXanh : mauXanhDam;

            // Giải phóng giao diện cũ

            while (contentHost.Controls.Count > 0)
            {
                contentHost.Controls[0].Dispose();
            }

            if (trang == 0)
            {
                TaoTrangTonKho();
            }
            else if (trang == 1)
            {
                TaoTrangLoThuoc();
            }
            else
            {
                TaoTrangLichSu();
            }

            LamMoiDuLieu();
        }

        // =========================================
        // 7. TẠO BUTTON
        // =========================================

        private Button TaoNut(
            string text,
            int width,
            Color color)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Width = width;
            btn.Height = 40;

            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold
            );

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Cursor = Cursors.Hand;

            btn.Margin =
                new Padding(5, 4, 5, 4);

            return btn;
        }

        // =========================================
        // 8. TẠO LABEL
        // =========================================

        private Label TaoLabel(string text)
        {
            Label lbl = new Label();

            lbl.Text = text;
            lbl.AutoSize = true;

            lbl.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold
            );

            lbl.ForeColor = mauXanhDam;

            lbl.Margin =
                new Padding(10, 14, 5, 5);

            return lbl;
        }

        // =========================================
        // 9. TẠO TEXTBOX
        // =========================================

        private TextBox TaoTextBox()
        {
            TextBox txt = new TextBox();

            txt.Width = 240;

            txt.Font =
                new Font("Segoe UI", 10);

            txt.Margin =
                new Padding(5, 11, 5, 5);

            return txt;
        }

        // =========================================
        // 10. TẠO COMBOBOX
        // =========================================

        private ComboBox TaoComboBox(int width)
        {
            ComboBox cbo = new ComboBox();

            cbo.Width = width;

            cbo.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cbo.Font =
                new Font("Segoe UI", 10);

            cbo.Margin =
                new Padding(5, 10, 5, 5);

            return cbo;
        }

        // =========================================
        // 11. TẠO DATAGRIDVIEW
        // =========================================

        private DataGridView TaoGrid()
        {
            DataGridView grid =
                new DataGridView();

            grid.Dock = DockStyle.Fill;

            grid.BackgroundColor = Color.White;

            grid.BorderStyle =
                BorderStyle.FixedSingle;

            grid.ReadOnly = true;

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;

            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;

            grid.AutoGenerateColumns = true;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                mauXanh;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                );

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(215, 233, 247);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 252);

            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 36;

            grid.DataBindingComplete += (s, e) =>
            {
                DinhDangBang(grid);
            };

            return grid;
        }

        // =========================================
        // 12. TẠO BỐ CỤC TRANG
        // =========================================

        private TableLayoutPanel TaoBoCuc(
            string tieuDe,
            int chieuCaoLoc)
        {
            TableLayoutPanel layout =
                new TableLayoutPanel();

            layout.Dock = DockStyle.Fill;

            layout.ColumnCount = 1;
            layout.RowCount = 5;

            layout.Padding = new Padding(0);

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45)
            );

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 110)
            );

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,
                    chieuCaoLoc
                )
            );

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100)
            );

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55)
            );

            Label lbl = new Label();

            lbl.Text = tieuDe;

            lbl.Font = new Font(
                "Segoe UI", 17, FontStyle.Bold
            );

            lbl.ForeColor = mauXanhDam;

            lbl.Dock = DockStyle.Fill;

            lbl.TextAlign =
                ContentAlignment.MiddleLeft;

            layout.Controls.Add(lbl, 0, 0);

            contentHost.Controls.Add(layout);

            return layout;
        }

        // =========================================
        // 13. TẠO THẺ THỐNG KÊ
        // =========================================

        private void TaoThongKe(
            TableLayoutPanel layout,
            string[] titles,
            Color[] colors)
        {
            TableLayoutPanel cards =
                new TableLayoutPanel();

            cards.Dock = DockStyle.Fill;

            cards.ColumnCount = titles.Length;
            cards.RowCount = 1;

            lblThongKe =
                new Label[titles.Length];

            for (int i = 0; i < titles.Length; i++)
            {
                cards.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        100f / titles.Length
                    )
                );

                Panel card = new Panel();

                card.Dock = DockStyle.Fill;
                card.BackColor = Color.White;

                card.Margin =
                    new Padding(5, 5, 5, 10);

                Panel line = new Panel();

                line.Dock = DockStyle.Left;
                line.Width = 5;

                line.BackColor = colors[i];

                Label lblTitle = new Label();

                lblTitle.Text = titles[i];

                lblTitle.Font = new Font(
                    "Segoe UI", 9, FontStyle.Bold
                );

                lblTitle.ForeColor = Color.Gray;

                lblTitle.Location =
                    new Point(15, 15);

                lblTitle.AutoSize = true;

                Label lblValue = new Label();

                lblValue.Text = "--";

                lblValue.Font = new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold
                );

                lblValue.ForeColor = colors[i];

                lblValue.Location =
                    new Point(15, 40);

                lblValue.AutoSize = true;

                card.Controls.Add(lblTitle);
                card.Controls.Add(lblValue);
                card.Controls.Add(line);

                lblThongKe[i] = lblValue;

                cards.Controls.Add(card, i, 0);
            }

            layout.Controls.Add(cards, 0, 1);
        }

        // =========================================
        // 14. TẠO THANH LỌC
        // =========================================

        private FlowLayoutPanel TaoThanhLoc()
        {
            FlowLayoutPanel p =
                new FlowLayoutPanel();

            p.Dock = DockStyle.Fill;
            p.BackColor = Color.White;
            p.WrapContents = true;
            p.AutoScroll = true;

            p.Padding = new Padding(5);

            return p;
        }

        // =========================================
        // 15. TRANG QUẢN LÝ TỒN KHO
        // =========================================

        private void TaoTrangTonKho()
        {
            TableLayoutPanel layout =
                TaoBoCuc("DANH SÁCH TỒN KHO", 100);

            TaoThongKe(
                layout,

                new string[]
                {
                    "TỔNG MẶT HÀNG",
                    "TỒN KHẢ DỤNG",
                    "THUỐC SẮP HẾT HÀNG",
                    "THUỐC HẾT HÀNG"
                },

                new Color[]
                {
                    mauXanh,
                    mauXanhLa,
                    mauCam,
                    mauDo
                }
            );

            FlowLayoutPanel filter = TaoThanhLoc();

            txtTim = TaoTextBox();

            cboLoai = TaoComboBox(180);

            cboTrangThai = TaoComboBox(160);

            cboTrangThai.Items.AddRange(
                new object[]
                {
                    "Tất cả trạng thái",
                    "Còn hàng",
                    "Sắp hết hàng",
                    "Hết hàng",
                    "Ngừng kinh doanh"
                }
            );

            cboTrangThai.SelectedIndex = 0;

            Button btnTim = TaoNut(
                "Tìm kiếm",
                105,
                mauXanh
            );

            Button btnMoi = TaoNut(
                "Làm mới",
                105,
                mauXanhDam
            );

            filter.Controls.Add(TaoLabel("Tìm thuốc:"));
            filter.Controls.Add(txtTim);

            filter.Controls.Add(TaoLabel("Loại thuốc:"));
            filter.Controls.Add(cboLoai);

            filter.Controls.Add(TaoLabel("Trạng thái:"));
            filter.Controls.Add(cboTrangThai);

            filter.Controls.Add(btnTim);
            filter.Controls.Add(btnMoi);

            layout.Controls.Add(filter, 0, 2);

            dgv = TaoGrid();

            layout.Controls.Add(dgv, 0, 3);

            FlowLayoutPanel footer =
                TaoThanhLoc();

            Button btnChiTiet = TaoNut(
                "Xem chi tiết lô thuốc",
                210,
                mauXanh
            );

            footer.Controls.Add(btnChiTiet);

            layout.Controls.Add(footer, 0, 4);

            btnTim.Click += (s, e) =>
            {
                LamMoiDuLieu();
            };

            btnMoi.Click += (s, e) =>
            {
                txtTim.Clear();

                if (cboLoai.Items.Count > 0)
                    cboLoai.SelectedIndex = 0;

                cboTrangThai.SelectedIndex = 0;

                LamMoiDuLieu();
            };

            btnChiTiet.Click += (s, e) =>
            {
                XemLoTheoThuoc();
            };

            dgv.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    XemLoTheoThuoc();
            };

            txtTim.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LamMoiDuLieu();
                }
            };

            LoadLoaiThuoc();
        }

        // =========================================
        // 16. LOAD DANH SÁCH LOẠI THUỐC
        // =========================================

        private void LoadLoaiThuoc()
        {
            try
            {
                DataTable dt = LayDuLieu(
                    @"SELECT MaLoai, TenLoai
                      FROM dbo.LoaiThuoc
                      ORDER BY TenLoai"
                );

                DataRow row = dt.NewRow();

                row["MaLoai"] = "";
                row["TenLoai"] = "Tất cả loại thuốc";

                dt.Rows.InsertAt(row, 0);

                cboLoai.DisplayMember = "TenLoai";
                cboLoai.ValueMember = "MaLoai";

                cboLoai.DataSource = dt;

                cboLoai.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // =========================================
        // 17. LOAD DỮ LIỆU TỒN KHO
        // =========================================

        private void LoadTonKho()
        {
            string sql = @"

                ;WITH Nhap AS
                (
                    SELECT
                        l.MaThuoc,
                        SUM(CAST(ct.SoLuong AS BIGINT))
                            AS TongNhap

                    FROM dbo.ChiTietPhieuNhap ct

                    INNER JOIN dbo.LoThuoc l
                        ON ct.MaLo = l.MaLo

                    GROUP BY l.MaThuoc
                ),

                Xuat AS
                (
                    SELECT
                        l.MaThuoc,
                        SUM(CAST(ct.SoLuong AS BIGINT))
                            AS TongXuat

                    FROM dbo.ChiTietHoaDon ct

                    INNER JOIN dbo.LoThuoc l
                        ON ct.MaLo = l.MaLo

                    GROUP BY l.MaThuoc
                ),

                Ton AS
                (
                    SELECT
                        MaThuoc,

                        SUM(CAST(SoLuongTon AS BIGINT))
                            AS TonThucTe,

                        SUM
                        (
                            CASE
                                WHEN HanSuDung >=
                                    CAST(GETDATE() AS DATE)

                                AND SoLuongTon > 0

                                THEN CAST(SoLuongTon AS BIGINT)

                                ELSE 0
                            END
                        ) AS TonConHan

                    FROM dbo.LoThuoc

                    GROUP BY MaThuoc
                ),

                KQ AS
                (
                    SELECT

                        t.MaThuoc,

                        t.TenThuoc,

                        lt.TenLoai,

                        d.TenDVT,

                        ISNULL(n.TongNhap, 0)
                            AS TongNhap,

                        ISNULL(x.TongXuat, 0)
                            AS TongXuat,

                        ISNULL(k.TonThucTe, 0)
                            AS TonThucTe,

                        CASE
                            WHEN t.TrangThai = 1

                            THEN ISNULL(k.TonConHan, 0)

                            ELSE 0

                        END AS TonKhaDung,

                        CASE

                            WHEN t.TrangThai = 0
                            THEN N'Ngừng kinh doanh'

                            WHEN ISNULL(k.TonConHan, 0) = 0
                            THEN N'Hết hàng'

                            WHEN ISNULL(k.TonConHan, 0)
                                 <= @NguongTon
                            THEN N'Sắp hết hàng'

                            ELSE N'Còn hàng'

                        END AS TrangThaiKho

                    FROM dbo.Thuoc t

                    INNER JOIN dbo.LoaiThuoc lt
                        ON t.MaLoai = lt.MaLoai

                    INNER JOIN dbo.DonViTinh d
                        ON t.MaDVT = d.MaDVT

                    LEFT JOIN Nhap n
                        ON t.MaThuoc = n.MaThuoc

                    LEFT JOIN Xuat x
                        ON t.MaThuoc = x.MaThuoc

                    LEFT JOIN Ton k
                        ON t.MaThuoc = k.MaThuoc

                    WHERE
                    (
                        t.MaThuoc LIKE @Tim
                        OR t.TenThuoc LIKE @Tim
                    )

                    AND
                    (
                        @Loai = ''
                        OR t.MaLoai = @Loai
                    )
                )

                SELECT

                    MaThuoc AS [Mã thuốc],

                    TenThuoc AS [Tên thuốc],

                    TenLoai AS [Loại thuốc],

                    TenDVT AS [ĐVT],

                    TongNhap AS [Đã nhập],

                    TongXuat AS [Đã xuất],

                    TonThucTe AS [Tồn thực tế],

                    TonKhaDung AS [Tồn khả dụng],

                    TrangThaiKho AS [Trạng thái]

                FROM KQ

                WHERE
                (
                    @TrangThai = N'Tất cả trạng thái'
                    OR TrangThaiKho = @TrangThai
                )

                ORDER BY TenThuoc";

            string maLoai =
                cboLoai.SelectedValue == null
                ? ""
                : cboLoai.SelectedValue.ToString();

            DataTable dt = LayDuLieu(
                sql,

                P("@Tim",
                    "%" + txtTim.Text.Trim() + "%"),

                P("@Loai", maLoai),

                P("@TrangThai", cboTrangThai.Text),

                P("@NguongTon", NGUONG_TON)
            );

            dgv.DataSource = dt;

            long tongTon = 0;
            int sapHet = 0;
            int hetHang = 0;

            foreach (DataRow row in dt.Rows)
            {
                tongTon += Convert.ToInt64(
                    row["Tồn khả dụng"]
                );

                string trangThai =
                    row["Trạng thái"].ToString();

                if (trangThai == "Sắp hết hàng")
                    sapHet++;

                if (trangThai == "Hết hàng")
                    hetHang++;
            }

            lblThongKe[0].Text =
                dt.Rows.Count.ToString("N0");

            lblThongKe[1].Text =
                tongTon.ToString("N0");

            lblThongKe[2].Text =
                sapHet.ToString("N0");

            lblThongKe[3].Text =
                hetHang.ToString("N0");
        }

        // =========================================
        // 18. XEM CHI TIẾT LÔ THEO THUỐC
        // =========================================

        private void XemLoTheoThuoc()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn thuốc cần xem."
                );

                return;
            }

            string maThuoc =
                Convert.ToString(
                    dgv.CurrentRow.Cells["Mã thuốc"].Value
                );

            string tenThuoc =
                Convert.ToString(
                    dgv.CurrentRow.Cells["Tên thuốc"].Value
                );

            try
            {
                DataTable dt = LayDuLieu(

                    @"SELECT

                        l.MaLo AS [Mã lô],

                        l.SoLo AS [Số lô],

                        t.TenThuoc AS [Tên thuốc],

                        d.TenDVT AS [ĐVT],

                        l.HanSuDung AS [Hạn sử dụng],

                        l.SoLuongTon AS [Tồn kho],

                        DATEDIFF
                        (
                            DAY,
                            CAST(GETDATE() AS DATE),
                            l.HanSuDung
                        ) AS [Số ngày còn lại],

                        CASE

                            WHEN l.HanSuDung <
                                CAST(GETDATE() AS DATE)

                            THEN N'Hết hạn'

                            WHEN l.HanSuDung <
                                DATEADD
                                (
                                    DAY,
                                    @Nguong + 1,
                                    CAST(GETDATE() AS DATE)
                                )

                            THEN N'Sắp hết hạn'

                            ELSE N'Còn hạn'

                        END AS [Trạng thái]

                      FROM dbo.LoThuoc l

                      INNER JOIN dbo.Thuoc t
                          ON l.MaThuoc = t.MaThuoc

                      INNER JOIN dbo.DonViTinh d
                          ON t.MaDVT = d.MaDVT

                      WHERE l.MaThuoc = @Ma

                      ORDER BY l.HanSuDung",

                    P("@Ma", maThuoc),

                    P("@Nguong", NGUONG_HSD)
                );

                HienThiChiTiet(
                    "CHI TIẾT LÔ THUỐC - " +
                    tenThuoc.ToUpper(),
                    dt
                );
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // =========================================
        // 19. TRANG QUẢN LÝ LÔ THUỐC
        // =========================================

        private void TaoTrangLoThuoc()
        {
            TableLayoutPanel layout =
                TaoBoCuc(
                    "QUẢN LÝ LÔ THUỐC VÀ HẠN SỬ DỤNG",
                    90
                );

            TaoThongKe(
                layout,

                new string[]
                {
                    "TỔNG SỐ LÔ",
                    "LÔ CÒN HẠN CÓ TỒN",
                    "LÔ SẮP HẾT HẠN CÓ TỒN",
                    "LÔ HẾT HẠN CÓ TỒN"
                },

                new Color[]
                {
                    mauXanh,
                    mauXanhLa,
                    mauCam,
                    mauDo
                }
            );

            FlowLayoutPanel filter = TaoThanhLoc();

            txtTim = TaoTextBox();

            cboTrangThai = TaoComboBox(190);

            cboTrangThai.Items.AddRange(
                new object[]
                {
                    "Tất cả trạng thái",
                    "Còn hạn",
                    "Sắp hết hạn",
                    "Hết hạn"
                }
            );

            cboTrangThai.SelectedIndex = 0;

            Button btnTim = TaoNut(
                "Tìm kiếm",
                110,
                mauXanh
            );

            Button btnMoi = TaoNut(
                "Làm mới",
                110,
                mauXanhDam
            );

            filter.Controls.Add(
                TaoLabel("Tìm thuốc hoặc số lô:")
            );

            filter.Controls.Add(txtTim);

            filter.Controls.Add(
                TaoLabel("Hạn sử dụng:")
            );

            filter.Controls.Add(cboTrangThai);

            filter.Controls.Add(btnTim);
            filter.Controls.Add(btnMoi);

            layout.Controls.Add(filter, 0, 2);

            dgv = TaoGrid();

            layout.Controls.Add(dgv, 0, 3);

            Label note = new Label();

            note.Text =
                "Cảnh báo: Lô sắp hết hạn trong 30 ngày. " +
                "Thuốc hết hạn không được phép bán.";

            note.ForeColor = mauDo;

            note.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold
            );

            note.Dock = DockStyle.Fill;

            note.TextAlign =
                ContentAlignment.MiddleLeft;

            layout.Controls.Add(note, 0, 4);

            btnTim.Click += (s, e) =>
            {
                LamMoiDuLieu();
            };

            btnMoi.Click += (s, e) =>
            {
                txtTim.Clear();
                cboTrangThai.SelectedIndex = 0;

                LamMoiDuLieu();
            };

            txtTim.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LamMoiDuLieu();
                }
            };
        }

        // =========================================
        // 20. LOAD DANH SÁCH LÔ THUỐC
        // =========================================

        private void LoadLoThuoc()
        {
            string sql = @"

                ;WITH KQ AS
                (
                    SELECT

                        l.MaLo,

                        l.SoLo,

                        t.MaThuoc,

                        t.TenThuoc,

                        d.TenDVT,

                        l.HanSuDung,

                        l.SoLuongTon,

                        DATEDIFF
                        (
                            DAY,
                            CAST(GETDATE() AS DATE),
                            l.HanSuDung
                        ) AS SoNgay,

                        CASE

                            WHEN l.HanSuDung <
                                CAST(GETDATE() AS DATE)

                            THEN N'Hết hạn'

                            WHEN l.HanSuDung <
                                DATEADD
                                (
                                    DAY,
                                    @Nguong + 1,
                                    CAST(GETDATE() AS DATE)
                                )

                            THEN N'Sắp hết hạn'

                            ELSE N'Còn hạn'

                        END AS TinhTrang

                    FROM dbo.LoThuoc l

                    INNER JOIN dbo.Thuoc t
                        ON l.MaThuoc = t.MaThuoc

                    INNER JOIN dbo.DonViTinh d
                        ON t.MaDVT = d.MaDVT

                    WHERE
                    (
                        l.MaLo LIKE @Tim

                        OR l.SoLo LIKE @Tim

                        OR t.MaThuoc LIKE @Tim

                        OR t.TenThuoc LIKE @Tim
                    )
                )

                SELECT

                    MaLo AS [Mã lô],

                    SoLo AS [Số lô],

                    MaThuoc AS [Mã thuốc],

                    TenThuoc AS [Tên thuốc],

                    TenDVT AS [ĐVT],

                    HanSuDung AS [Hạn sử dụng],

                    SoLuongTon AS [Tồn kho],

                    SoNgay AS [Số ngày còn lại],

                    TinhTrang AS [Trạng thái]

                FROM KQ

                WHERE
                (
                    @TrangThai = N'Tất cả trạng thái'
                    OR TinhTrang = @TrangThai
                )

                ORDER BY HanSuDung ASC, TenThuoc";

            DataTable dt = LayDuLieu(
                sql,

                P("@Tim",
                    "%" + txtTim.Text.Trim() + "%"),

                P("@TrangThai", cboTrangThai.Text),

                P("@Nguong", NGUONG_HSD)
            );

            dgv.DataSource = dt;

            int conHan = 0;
            int sapHet = 0;
            int hetHan = 0;

            foreach (DataRow row in dt.Rows)
            {
                int ton = Convert.ToInt32(
                    row["Tồn kho"]
                );

                if (ton <= 0)
                    continue;

                string trangThai =
                    row["Trạng thái"].ToString();

                if (trangThai == "Còn hạn")
                    conHan++;

                else if (trangThai == "Sắp hết hạn")
                    sapHet++;

                else if (trangThai == "Hết hạn")
                    hetHan++;
            }

            lblThongKe[0].Text =
                dt.Rows.Count.ToString("N0");

            lblThongKe[1].Text =
                conHan.ToString("N0");

            lblThongKe[2].Text =
                sapHet.ToString("N0");

            lblThongKe[3].Text =
                hetHan.ToString("N0");
        }

        // =========================================
        // 21. TRANG LỊCH SỬ NHẬP - XUẤT
        // =========================================

        private void TaoTrangLichSu()
        {
            TableLayoutPanel layout =
                TaoBoCuc(
                    "LỊCH SỬ NHẬP - XUẤT KHO",
                    120
                );

            TaoThongKe(
                layout,

                new string[]
                {
                    "SỐ PHIẾU NHẬP",
                    "SỐ HÓA ĐƠN XUẤT",
                    "TỔNG SỐ LƯỢNG NHẬP",
                    "TỔNG SỐ LƯỢNG XUẤT"
                },

                new Color[]
                {
                    mauXanh,
                    mauXanhDam,
                    mauXanhLa,
                    mauCam
                }
            );

            TableLayoutPanel filters =
                new TableLayoutPanel();

            filters.Dock = DockStyle.Fill;

            filters.ColumnCount = 1;
            filters.RowCount = 2;

            filters.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50)
            );

            filters.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50)
            );

            FlowLayoutPanel f1 = TaoThanhLoc();
            FlowLayoutPanel f2 = TaoThanhLoc();

            // DÒNG TÌM KIẾM

            txtTim = TaoTextBox();

            cboTrangThai = TaoComboBox(160);

            cboTrangThai.Items.AddRange(
                new object[]
                {
                    "Tất cả",
                    "Nhập kho",
                    "Xuất kho"
                }
            );

            cboTrangThai.SelectedIndex = 0;

            Button btnTim = TaoNut(
                "Tìm kiếm",
                110,
                mauXanh
            );

            f1.Controls.Add(TaoLabel("Tìm kiếm:"));
            f1.Controls.Add(txtTim);

            f1.Controls.Add(TaoLabel("Giao dịch:"));
            f1.Controls.Add(cboTrangThai);

            f1.Controls.Add(btnTim);

            // DÒNG LỌC NGÀY

            chkNgay = new CheckBox();

            chkNgay.Text = "Lọc theo ngày";

            chkNgay.AutoSize = true;

            chkNgay.Margin =
                new Padding(8, 13, 8, 5);

            dtTu = new DateTimePicker();

            dtTu.Format =
                DateTimePickerFormat.Custom;

            dtTu.CustomFormat = "dd/MM/yyyy";

            dtTu.Value =
                DateTime.Today.AddDays(-30);

            dtTu.Width = 140;

            dtTu.Margin =
                new Padding(5, 10, 5, 5);

            dtDen = new DateTimePicker();

            dtDen.Format =
                DateTimePickerFormat.Custom;

            dtDen.CustomFormat = "dd/MM/yyyy";

            dtDen.Value = DateTime.Today;

            dtDen.Width = 140;

            dtDen.Margin =
                new Padding(5, 10, 5, 5);

            Button btnLoc = TaoNut(
                "Lọc",
                90,
                mauXanh
            );

            Button btnMoi = TaoNut(
                "Làm mới",
                105,
                mauXanhDam
            );

            f2.Controls.Add(chkNgay);

            f2.Controls.Add(TaoLabel("Từ:"));
            f2.Controls.Add(dtTu);

            f2.Controls.Add(TaoLabel("Đến:"));
            f2.Controls.Add(dtDen);

            f2.Controls.Add(btnLoc);
            f2.Controls.Add(btnMoi);

            filters.Controls.Add(f1, 0, 0);
            filters.Controls.Add(f2, 0, 1);

            layout.Controls.Add(filters, 0, 2);

            dgv = TaoGrid();

            layout.Controls.Add(dgv, 0, 3);

            FlowLayoutPanel footer = TaoThanhLoc();

            Button btnChiTiet = TaoNut(
                "Xem chi tiết chứng từ",
                220,
                mauXanh
            );

            footer.Controls.Add(btnChiTiet);

            layout.Controls.Add(footer, 0, 4);

            btnTim.Click += (s, e) =>
            {
                LamMoiDuLieu();
            };

            btnLoc.Click += (s, e) =>
            {
                chkNgay.Checked = true;

                LamMoiDuLieu();
            };

            btnMoi.Click += (s, e) =>
            {
                txtTim.Clear();

                cboTrangThai.SelectedIndex = 0;

                chkNgay.Checked = false;

                dtTu.Value =
                    DateTime.Today.AddDays(-30);

                dtDen.Value =
                    DateTime.Today;

                LamMoiDuLieu();
            };

            btnChiTiet.Click += (s, e) =>
            {
                XemChiTietChungTu();
            };

            dgv.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    XemChiTietChungTu();
            };

            txtTim.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LamMoiDuLieu();
                }
            };
        }

        // =========================================
        // 22. LOAD LỊCH SỬ NHẬP - XUẤT
        // =========================================

        private void LoadLichSu()
        {
            if (chkNgay.Checked &&
                dtTu.Value.Date > dtDen.Value.Date)
            {
                MessageBox.Show(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc."
                );

                return;
            }

            string sql = @"

                ;WITH LichSu AS
                (
                    -- DỮ LIỆU NHẬP KHO

                    SELECT

                        pn.MaPN AS MaChungTu,

                        pn.NgayNhap AS NgayGiaoDich,

                        N'Nhập kho' AS LoaiGiaoDich,

                        t.MaThuoc,

                        t.TenThuoc,

                        l.MaLo,

                        l.SoLo,

                        d.TenDVT,

                        ct.SoLuong,

                        ct.DonGiaNhap AS DonGia

                    FROM dbo.ChiTietPhieuNhap ct

                    INNER JOIN dbo.PhieuNhap pn
                        ON ct.MaPN = pn.MaPN

                    INNER JOIN dbo.LoThuoc l
                        ON ct.MaLo = l.MaLo

                    INNER JOIN dbo.Thuoc t
                        ON l.MaThuoc = t.MaThuoc

                    INNER JOIN dbo.DonViTinh d
                        ON t.MaDVT = d.MaDVT

                    UNION ALL

                    -- DỮ LIỆU XUẤT KHO

                    SELECT

                        hd.MaHD AS MaChungTu,

                        hd.NgayBan AS NgayGiaoDich,

                        N'Xuất kho' AS LoaiGiaoDich,

                        t.MaThuoc,

                        t.TenThuoc,

                        l.MaLo,

                        l.SoLo,

                        d.TenDVT,

                        ct.SoLuong,

                        ct.DonGiaBan AS DonGia

                    FROM dbo.ChiTietHoaDon ct

                    INNER JOIN dbo.HoaDon hd
                        ON ct.MaHD = hd.MaHD

                    INNER JOIN dbo.LoThuoc l
                        ON ct.MaLo = l.MaLo

                    INNER JOIN dbo.Thuoc t
                        ON l.MaThuoc = t.MaThuoc

                    INNER JOIN dbo.DonViTinh d
                        ON t.MaDVT = d.MaDVT
                )

                SELECT

                    MaChungTu AS [Mã chứng từ],

                    NgayGiaoDich AS [Ngày giao dịch],

                    LoaiGiaoDich AS [Giao dịch],

                    MaThuoc AS [Mã thuốc],

                    TenThuoc AS [Tên thuốc],

                    MaLo AS [Mã lô],

                    SoLo AS [Số lô],

                    TenDVT AS [ĐVT],

                    SoLuong AS [Số lượng],

                    DonGia AS [Đơn giá],

                    SoLuong * DonGia AS [Thành tiền]

                FROM LichSu

                WHERE
                (
                    MaChungTu LIKE @Tim

                    OR MaThuoc LIKE @Tim

                    OR TenThuoc LIKE @Tim

                    OR MaLo LIKE @Tim

                    OR SoLo LIKE @Tim
                )

                AND
                (
                    @Loai = N'Tất cả'

                    OR LoaiGiaoDich = @Loai
                )

                AND
                (
                    @LocNgay = 0

                    OR
                    (
                        NgayGiaoDich >= @Tu

                        AND NgayGiaoDich < @Den
                    )
                )

                ORDER BY
                    NgayGiaoDich DESC,
                    MaChungTu";

            DataTable dt = LayDuLieu(
                sql,

                P("@Tim",
                    "%" + txtTim.Text.Trim() + "%"),

                P("@Loai", cboTrangThai.Text),

                P("@LocNgay", chkNgay.Checked),

                P("@Tu", dtTu.Value.Date),

                P("@Den",
                    dtDen.Value.Date.AddDays(1))
            );

            dgv.DataSource = dt;

            long tongNhap = 0;
            long tongXuat = 0;

            System.Collections.Generic.HashSet<string>
                phieuNhap =
                new System.Collections.Generic.HashSet<string>();

            System.Collections.Generic.HashSet<string>
                hoaDon =
                new System.Collections.Generic.HashSet<string>();

            foreach (DataRow row in dt.Rows)
            {
                string loai =
                    row["Giao dịch"].ToString();

                string ma =
                    row["Mã chứng từ"].ToString();

                long sl = Convert.ToInt64(
                    row["Số lượng"]
                );

                if (loai == "Nhập kho")
                {
                    tongNhap += sl;

                    phieuNhap.Add(ma);
                }
                else
                {
                    tongXuat += sl;

                    hoaDon.Add(ma);
                }
            }

            lblThongKe[0].Text =
                phieuNhap.Count.ToString("N0");

            lblThongKe[1].Text =
                hoaDon.Count.ToString("N0");

            lblThongKe[2].Text =
                tongNhap.ToString("N0");

            lblThongKe[3].Text =
                tongXuat.ToString("N0");
        }

        // =========================================
        // 23. XEM CHI TIẾT CHỨNG TỪ
        // =========================================

        private void XemChiTietChungTu()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn chứng từ."
                );

                return;
            }

            string ma = Convert.ToString(
                dgv.CurrentRow.Cells[
                    "Mã chứng từ"
                ].Value
            );

            string loai = Convert.ToString(
                dgv.CurrentRow.Cells[
                    "Giao dịch"
                ].Value
            );

            try
            {
                string sql;
                string sqlInfo;

                if (loai == "Nhập kho")
                {
                    sqlInfo = @"

                        SELECT

                            pn.MaPN AS [Mã phiếu nhập],

                            pn.NgayNhap AS [Ngày nhập],

                            ncc.TenNCC AS [Nhà cung cấp],

                            pn.TongTien AS [Tổng tiền]

                        FROM dbo.PhieuNhap pn

                        INNER JOIN dbo.NhaCungCap ncc
                            ON pn.MaNCC = ncc.MaNCC

                        WHERE pn.MaPN = @Ma";

                    sql = @"

                        SELECT

                            t.MaThuoc AS [Mã thuốc],

                            t.TenThuoc AS [Tên thuốc],

                            l.SoLo AS [Số lô],

                            d.TenDVT AS [ĐVT],

                            l.HanSuDung AS [Hạn sử dụng],

                            ct.SoLuong AS [Số lượng],

                            ct.DonGiaNhap AS [Đơn giá],

                            ct.SoLuong * ct.DonGiaNhap
                                AS [Thành tiền]

                        FROM dbo.ChiTietPhieuNhap ct

                        INNER JOIN dbo.LoThuoc l
                            ON ct.MaLo = l.MaLo

                        INNER JOIN dbo.Thuoc t
                            ON l.MaThuoc = t.MaThuoc

                        INNER JOIN dbo.DonViTinh d
                            ON t.MaDVT = d.MaDVT

                        WHERE ct.MaPN = @Ma";
                }
                else
                {
                    sqlInfo = @"

                        SELECT

                            MaHD AS [Mã hóa đơn],

                            NgayBan AS [Ngày bán],

                            MaDon AS [Mã đơn thuốc],

                            PhuongThucTT AS [Thanh toán],

                            TongTien AS [Tổng tiền]

                        FROM dbo.HoaDon

                        WHERE MaHD = @Ma";

                    sql = @"

                        SELECT

                            t.MaThuoc AS [Mã thuốc],

                            t.TenThuoc AS [Tên thuốc],

                            l.SoLo AS [Số lô],

                            d.TenDVT AS [ĐVT],

                            ct.SoLuong AS [Số lượng],

                            ct.DonGiaBan AS [Đơn giá],

                            ct.SoLuong * ct.DonGiaBan
                                AS [Thành tiền]

                        FROM dbo.ChiTietHoaDon ct

                        INNER JOIN dbo.LoThuoc l
                            ON ct.MaLo = l.MaLo

                        INNER JOIN dbo.Thuoc t
                            ON l.MaThuoc = t.MaThuoc

                        INNER JOIN dbo.DonViTinh d
                            ON t.MaDVT = d.MaDVT

                        WHERE ct.MaHD = @Ma";
                }

                DataTable info = LayDuLieu(
                    sqlInfo,
                    P("@Ma", ma)
                );

                DataTable dt = LayDuLieu(
                    sql,
                    P("@Ma", ma)
                );

                string thongTin = "";

                if (info.Rows.Count > 0)
                {
                    foreach (
                        DataColumn col in info.Columns
                    )
                    {
                        object value =
                            info.Rows[0][col];

                        string text;

                        if (value == DBNull.Value)
                        {
                            text = "Không có";
                        }
                        else if (value is DateTime)
                        {
                            text =
                                ((DateTime)value)
                                .ToString(
                                    "dd/MM/yyyy HH:mm"
                                );
                        }
                        else if (
                            col.ColumnName == "Tổng tiền"
                        )
                        {
                            text =
                                Convert.ToDecimal(value)
                                .ToString("N0") + " đ";
                        }
                        else
                        {
                            text = value.ToString();
                        }

                        thongTin +=
                            col.ColumnName +
                            ": " +
                            text +
                            Environment.NewLine;
                    }
                }

                HienThiChiTiet(
                    "CHI TIẾT " +
                    loai.ToUpper() +
                    " - " +
                    ma,

                    dt,

                    thongTin
                );
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // =========================================
        // 24. FORM HIỂN THỊ CHI TIẾT
        // =========================================

        private void HienThiChiTiet(
            string title,
            DataTable dt,
            string thongTin = "")
        {
            using (Form f = new Form())
            {
                f.Text = title;

                f.Size = new Size(1150, 650);

                f.MinimumSize =
                    new Size(800, 450);

                f.StartPosition =
                    FormStartPosition.CenterParent;

                f.BackColor = mauNen;

                TableLayoutPanel layout =
                    new TableLayoutPanel();

                layout.Dock = DockStyle.Fill;
                layout.Padding = new Padding(15);

                layout.ColumnCount = 1;
                layout.RowCount = 4;

                layout.RowStyles.Add(
                    new RowStyle(
                        SizeType.Absolute, 55
                    )
                );

                layout.RowStyles.Add(
                    new RowStyle(
                        SizeType.Absolute,
                        string.IsNullOrWhiteSpace(
                            thongTin
                        ) ? 0 : 145
                    )
                );

                layout.RowStyles.Add(
                    new RowStyle(
                        SizeType.Percent, 100
                    )
                );

                layout.RowStyles.Add(
                    new RowStyle(
                        SizeType.Absolute, 55
                    )
                );

                Label lbl = new Label();

                lbl.Text = title;

                lbl.Font = new Font(
                    "Segoe UI", 17, FontStyle.Bold
                );

                lbl.ForeColor = mauXanhDam;

                lbl.Dock = DockStyle.Fill;

                lbl.TextAlign =
                    ContentAlignment.MiddleLeft;

                layout.Controls.Add(lbl, 0, 0);

                TextBox txtInfo = new TextBox();

                txtInfo.Multiline = true;
                txtInfo.ReadOnly = true;

                txtInfo.Text = thongTin;

                txtInfo.BackColor = Color.White;

                txtInfo.Font =
                    new Font("Segoe UI", 11);

                txtInfo.ScrollBars =
                    ScrollBars.Vertical;

                txtInfo.Dock = DockStyle.Fill;

                layout.Controls.Add(txtInfo, 0, 1);

                DataGridView grid = TaoGrid();

                // Thêm grid vào layout trước
                // khi gán DataSource.

                layout.Controls.Add(grid, 0, 2);

                FlowLayoutPanel footer =
                    new FlowLayoutPanel();

                footer.Dock = DockStyle.Fill;

                footer.FlowDirection =
                    FlowDirection.RightToLeft;

                Button btnDong = TaoNut(
                    "Đóng",
                    120,
                    mauXanhDam
                );

                btnDong.Click += (s, e) =>
                {
                    f.Close();
                };

                footer.Controls.Add(btnDong);

                layout.Controls.Add(footer, 0, 3);

                f.Controls.Add(layout);

                grid.DataSource = dt;

                Form owner = this.FindForm();

                f.ShowDialog(owner ?? this);
            }
        }

        // =========================================
        // 25. ĐỊNH DẠNG BẢNG
        // =========================================

        private void DinhDangBang(DataGridView grid)
        {
            foreach (
                DataGridViewColumn col in grid.Columns
            )
            {
                string name = col.HeaderText;

                if (name == "Hạn sử dụng")
                {
                    col.DefaultCellStyle.Format =
                        "dd/MM/yyyy";
                }
                else if (name == "Ngày giao dịch")
                {
                    col.DefaultCellStyle.Format =
                        "dd/MM/yyyy HH:mm";
                }
                else if (
                    name == "Đơn giá" ||
                    name == "Thành tiền" ||
                    name == "Đã nhập" ||
                    name == "Đã xuất" ||
                    name == "Số lượng" ||
                    name == "Tồn kho" ||
                    name == "Tồn thực tế" ||
                    name == "Tồn khả dụng"
                )
                {
                    col.DefaultCellStyle.Format = "N0";

                    col.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment
                        .MiddleRight;
                }

                if (name == "Tên thuốc")
                {
                    col.FillWeight = 180;
                }

                if (name == "Mã thuốc" ||
                    name == "ĐVT")
                {
                    col.FillWeight = 70;
                }
            }

            // ĐỔI MÀU TRẠNG THÁI

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (grid.Columns.Contains("Trạng thái"))
                {
                    DataGridViewCell cell =
                        row.Cells["Trạng thái"];

                    string status =
                        Convert.ToString(cell.Value);

                    Color bg = Color.White;
                    Color fg = Color.Black;

                    if (
                        status == "Hết hàng" ||
                        status == "Hết hạn"
                    )
                    {
                        bg = Color.FromArgb(
                            255, 225, 225
                        );

                        fg = mauDo;
                    }
                    else if (
                        status == "Sắp hết hàng" ||
                        status == "Sắp hết hạn"
                    )
                    {
                        bg = Color.FromArgb(
                            255, 241, 205
                        );

                        fg = Color.FromArgb(
                            150, 95, 0
                        );
                    }
                    else if (
                        status == "Còn hàng" ||
                        status == "Còn hạn"
                    )
                    {
                        bg = Color.FromArgb(
                            220, 245, 230
                        );

                        fg = mauXanhLa;
                    }
                    else if (
                        status == "Ngừng kinh doanh"
                    )
                    {
                        bg = Color.Gainsboro;
                        fg = Color.DimGray;
                    }

                    cell.Style.BackColor = bg;
                    cell.Style.ForeColor = fg;

                    cell.Style.SelectionBackColor =
                        bg;

                    cell.Style.SelectionForeColor =
                        fg;
                }

                // MÀU NHẬP - XUẤT

                if (grid.Columns.Contains("Giao dịch"))
                {
                    DataGridViewCell cell =
                        row.Cells["Giao dịch"];

                    string loai =
                        Convert.ToString(cell.Value);

                    if (loai == "Nhập kho")
                    {
                        cell.Style.BackColor =
                            Color.FromArgb(
                                220, 245, 230
                            );

                        cell.Style.ForeColor =
                            mauXanhLa;
                    }
                    else
                    {
                        cell.Style.BackColor =
                            Color.FromArgb(
                                220, 235, 250
                            );

                        cell.Style.ForeColor =
                            mauXanh;
                    }

                    cell.Style.SelectionBackColor =
                        cell.Style.BackColor;

                    cell.Style.SelectionForeColor =
                        cell.Style.ForeColor;
                }
            }
        }

        // =========================================
        // 26. LÀM MỚI DỮ LIỆU
        // =========================================

        public void LamMoiDuLieu()
        {
            try
            {
                if (dgv == null || dgv.IsDisposed)
                    return;

                if (trangHienTai == 0)
                {
                    LoadTonKho();
                }
                else if (trangHienTai == 1)
                {
                    LoadLoThuoc();
                }
                else
                {
                    LoadLichSu();
                }
            }
            catch (Exception ex)
            {
                dgv.DataSource = null;

                if (lblThongKe != null)
                {
                    foreach (Label lbl in lblThongKe)
                    {
                        lbl.Text = "--";
                    }
                }

                BaoLoi(ex);
            }
        }

        // =========================================
        // 27. TẠO THAM SỐ SQL
        // =========================================

        private SqlParameter P(
            string name,
            object value)
        {
            return new SqlParameter(
                name,
                value ?? DBNull.Value
            );
        }

        // =========================================
        // 28. LẤY DỮ LIỆU SQL SERVER
        // =========================================

        private DataTable LayDuLieu(
            string sql,
            params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd =
                    new SqlCommand(sql, conn))
                {
                    if (parameters != null &&
                        parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(
                            parameters
                        );
                    }

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // =========================================
        // 29. HIỂN THỊ LỖI
        // =========================================

        private void BaoLoi(Exception ex)
        {
            MessageBox.Show(
                this,

                "Không thể tải dữ liệu kho thuốc.\n\n"
                + ex.Message,

                "Lỗi SQL Server",

                MessageBoxButtons.OK,

                MessageBoxIcon.Error
            );
        }
    }
}