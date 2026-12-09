using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QLNhathuoc
{
    public class FormBanThuoc : Form
    {
        // =========================================
        // 1. KẾT NỐI SQL SERVER
        // =========================================

        private readonly string connectionString =
            @"Data Source=LAPTOP-H4R6S8JM;
              Initial Catalog=QLNhaThuoc;
              Integrated Security=True;
              TrustServerCertificate=True;";

        private readonly Color mauNen =
            Color.FromArgb(244, 247, 251);

        private readonly Color mauDam =
            Color.FromArgb(15, 45, 75);

        private readonly Color mauXanh =
            Color.FromArgb(35, 105, 155);

        private readonly Color mauThem =
            Color.FromArgb(30, 145, 90);

        private readonly Color mauXoa =
            Color.FromArgb(195, 60, 60);

        private Panel contentPanel;

        private Button btnBanThuoc;
        private Button btnDonThuoc;
        private Button btnHoaDon;
        private Button nutDangChon;

        private RadioButton radTheoDon;
        private RadioButton radKhongDon;

        private TextBox txtMaDon;
        private TextBox txtBenhNhan;
        private TextBox txtBacSi;
        private TextBox txtGhiChu;
        private DateTimePicker dtNgayKe;

        private TextBox txtTimThuoc;
        private ComboBox cboThuoc;

        private TextBox txtDVT;
        private TextBox txtGiaBan;
        private TextBox txtTonKho;

        private NumericUpDown numSoLuong;

        private TextBox txtLieuDung;
        private TextBox txtHuongDan;

        private TableLayoutPanel pnlDonThuoc;
        private FlowLayoutPanel pnlLieuDung;

        private DataGridView dgvGioHang;
        private Label lblTongTien;

        private readonly List<DongBan> gioHang =
            new List<DongBan>();

        private int viTriSua = -1;

        // =========================================
        // 2. ĐỐI TƯỢNG GIỎ HÀNG
        // =========================================

        private class DongBan
        {
            public string MaThuoc;
            public string TenThuoc;
            public string DVT;

            public int SoLuong;
            public decimal GiaBan;
            public bool KeDon;

            public string LieuDung;
            public string HuongDan;

            public decimal ThanhTien
            {
                get
                {
                    return SoLuong * GiaBan;
                }
            }
        }

        private class DongLo
        {
            public string MaLo;
            public int SoLuongTon;
        }

        // =========================================
        // 3. CONSTRUCTOR
        // =========================================

        public FormBanThuoc()
        {
            TaoGiaoDien();

            Load += (s, e) => HienThiBanThuoc();
        }

        // =========================================
        // 4. GIAO DIỆN CHÍNH
        // =========================================

        private void TaoGiaoDien()
        {
            Text = "Quản lý bán thuốc";
            BackColor = mauNen;
            Font = new Font("Segoe UI", 10);

            // Bố cục giống FormNhapThuoc:
            // Dòng 1: tiêu đề
            // Dòng 2: thanh chức năng nằm ngang
            // Dòng 3: vùng nội dung của từng chức năng
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.Padding = new Padding(15);
            layout.Margin = new Padding(0);
            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55F));
            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55F));
            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            // Tiêu đề
            Label title = new Label();
            title.Text = "QUẢN LÝ BÁN THUỐC";
            title.Dock = DockStyle.Fill;
            title.ForeColor = mauDam;
            title.Font = new Font(
                "Segoe UI", 18, FontStyle.Bold);
            title.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(title, 0, 0);

            // Thanh chức năng theo cùng cách tạo với FormNhapThuoc
            FlowLayoutPanel tools = TaoThanhNut();
            tools.Dock = DockStyle.Fill;
            tools.BackColor = Color.White;
            tools.FlowDirection = FlowDirection.LeftToRight;
            tools.WrapContents = false;
            tools.AutoScroll = true;
            tools.Padding = new Padding(0);
            tools.Margin = new Padding(0);

            btnBanThuoc = TaoNut(
                "Bán thuốc", mauThem, 155);
            btnDonThuoc = TaoNut(
                "Quản lý đơn thuốc", mauXanh, 200);
            btnHoaDon = TaoNut(
                "Quản lý hóa đơn", mauXanh, 180);

            Button[] cacNutMenu =
            {
                btnBanThuoc, btnDonThuoc, btnHoaDon
            };

            foreach (Button b in cacNutMenu)
            {
                b.Height = 36;
                b.Margin = new Padding(5, 4, 5, 4);
                b.Visible = true;
                b.Enabled = true;
                b.BringToFront();
            }

            btnBanThuoc.Click += (s, e) =>
            {
                ChonMenu(btnBanThuoc);
                HienThiBanThuoc();
            };

            btnDonThuoc.Click += (s, e) =>
            {
                if (ChuyenTrangDuoc())
                {
                    ChonMenu(btnDonThuoc);
                    HienThiDanhSach(true);
                }
            };

            btnHoaDon.Click += (s, e) =>
            {
                if (ChuyenTrangDuoc())
                {
                    ChonMenu(btnHoaDon);
                    HienThiDanhSach(false);
                }
            };

            tools.Controls.Add(btnBanThuoc);
            tools.Controls.Add(btnDonThuoc);
            tools.Controls.Add(btnHoaDon);
            layout.Controls.Add(tools, 0, 1);

            // Nội dung được thay đổi khi bấm các nút phía trên
            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = mauNen;
            contentPanel.Margin = new Padding(0);
            contentPanel.Padding = new Padding(0);
            layout.Controls.Add(contentPanel, 0, 2);

            Controls.Add(layout);
            layout.BringToFront();

            nutDangChon = btnBanThuoc;
        }

        private void ChonMenu(Button btn)
        {
            if (nutDangChon != null)
                nutDangChon.BackColor = mauXanh;

            nutDangChon = btn;
            btn.BackColor = mauThem;
        }

        private bool ChuyenTrangDuoc()
        {
            if (gioHang.Count == 0 && viTriSua < 0)
                return true;

            if (MessageBox.Show(
                "Giao dịch chưa thanh toán. Bạn có muốn hủy giỏ hàng và chuyển trang?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)
                != DialogResult.Yes)
                return false;

            gioHang.Clear();
            viTriSua = -1;

            return true;
        }

        private void XoaNoiDung()
        {
            while (contentPanel.Controls.Count > 0)
            {
                Control c = contentPanel.Controls[0];
                contentPanel.Controls.Remove(c);
                c.Dispose();
            }
        }

        // =========================================
        // 5. HÀM TẠO CONTROL
        // =========================================

        private TableLayoutPanel TaoLayout(
            int cols, int rows)
        {
            TableLayoutPanel p = new TableLayoutPanel();

            p.Dock = DockStyle.Fill;
            p.ColumnCount = cols;
            p.RowCount = rows;
            p.Margin = new Padding(0);

            for (int i = 0; i < cols; i++)
            {
                p.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent,
                    100f / cols));
            }

            return p;
        }

        private Label TaoNhan(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                ForeColor = mauDam,
                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(8, 2, 4, 2)
            };
        }

        private Label TaoTieuDe(string text)
        {
            Label lbl = TaoNhan(text);

            lbl.Font = new Font(
                "Segoe UI", 18, FontStyle.Bold);

            return lbl;
        }

        private TextBox TaoTextBox()
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 8, 5, 5)
            };
        }

        private Button TaoNut(
            string text, Color color, int width)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Width = width;
            btn.Height = 36;

            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);

            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Margin = new Padding(5);

            return btn;
        }

        private FlowLayoutPanel TaoThanhNut()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                WrapContents = false,
                AutoScroll = true
            };
        }

        private DataGridView TaoGrid()
        {
            DataGridView dgv = new DataGridView();

            dgv.Dock = DockStyle.Fill;
            dgv.BackgroundColor = Color.White;

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;

            dgv.AutoGenerateColumns = true;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                mauXanh;

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgv.ColumnHeadersHeight = 42;
            dgv.RowTemplate.Height = 38;

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 252);

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 245);

            dgv.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            return dgv;
        }

        private void ThemCotNut(
            DataGridView dgv,
            string name,
            string text,
            Color color)
        {
            if (dgv.Columns.Contains(name))
                return;

            DataGridViewButtonColumn col =
                new DataGridViewButtonColumn();

            col.Name = name;
            col.HeaderText = text;
            col.Text = text;

            col.UseColumnTextForButtonValue = true;
            col.FlatStyle = FlatStyle.Flat;

            col.Width = 75;

            col.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;

            col.DefaultCellStyle.BackColor = color;
            col.DefaultCellStyle.ForeColor = Color.White;
            col.DefaultCellStyle.SelectionBackColor = color;
            col.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgv.Columns.Add(col);

            foreach (DataGridViewRow row in dgv.Rows)
            {
                row.Cells[name].Style.BackColor = color;
                row.Cells[name].Style.ForeColor =
                    Color.White;

                row.Cells[name].Style.SelectionBackColor =
                    color;

                row.Cells[name].Style.SelectionForeColor =
                    Color.White;
            }
        }

        private void DinhDangCot(
            DataGridView dgv,
            string name,
            string format)
        {
            if (dgv.Columns.Contains(name))
            {
                dgv.Columns[name]
                    .DefaultCellStyle.Format = format;
            }
        }

        // =========================================
        // 6. KẾT NỐI SQL
        // =========================================

        private SqlParameter P(
            string name, object value)
        {
            return new SqlParameter(
                name, value ?? DBNull.Value);
        }

        private DataTable LayDuLieu(
            string sql,
            params SqlParameter[] parameters)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            using (SqlCommand cmd =
                new SqlCommand(sql, conn))
            using (SqlDataAdapter da =
                new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parameters);

                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        private int ThucThi(
            SqlConnection conn,
            SqlTransaction tran,
            string sql,
            params SqlParameter[] parameters)
        {
            using (SqlCommand cmd =
                new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddRange(parameters);

                return cmd.ExecuteNonQuery();
            }
        }

        private void BaoLoi(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private decimal TinhTongTien()
        {
            decimal tong = 0;

            foreach (DongBan item in gioHang)
                tong += item.ThanhTien;

            return tong;
        }

        // =========================================
        // 7. GIAO DIỆN BÁN THUỐC
        // =========================================

        private void HienThiBanThuoc()
        {
            // Nếu trang bán thuốc đang hiển thị thì không tạo trùng giao diện.
            if (dgvGioHang != null && !dgvGioHang.IsDisposed &&
                dgvGioHang.FindForm() == this &&
                contentPanel.Controls.Contains(dgvGioHang.Parent))
                return;

            dgvGioHang = null;
            XoaNoiDung();

            TableLayoutPanel root =
                TaoLayout(1, 8);

            root.Padding = new Padding(5);

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            RowStyle rowDon =
                new RowStyle(SizeType.Absolute, 0);

            root.RowStyles.Add(rowDon);

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 110));

            RowStyle rowLieu =
                new RowStyle(SizeType.Absolute, 54);

            root.RowStyles.Add(rowLieu);

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            contentPanel.Controls.Add(root);

            root.Controls.Add(
                TaoTieuDe("BÁN THUỐC"), 0, 0);

            // HÌNH THỨC BÁN

            FlowLayoutPanel modes = TaoThanhNut();

            radKhongDon = new RadioButton();

            radKhongDon.Text = "Bán không theo đơn";
            radKhongDon.AutoSize = true;
            radKhongDon.Checked = true;
            radKhongDon.Margin =
                new Padding(10, 10, 15, 5);

            radTheoDon = new RadioButton();

            radTheoDon.Text = "Bán theo đơn";
            radTheoDon.AutoSize = true;
            radTheoDon.Margin =
                new Padding(10, 10, 15, 5);

            modes.Controls.Add(radKhongDon);
            modes.Controls.Add(radTheoDon);

            root.Controls.Add(modes, 0, 1);

            // THÔNG TIN ĐƠN THUỐC

            pnlDonThuoc = TaoLayout(4, 3);
            pnlDonThuoc.BackColor = Color.White;

            txtMaDon = TaoTextBox();
            txtBenhNhan = TaoTextBox();
            txtBacSi = TaoTextBox();
            txtGhiChu = TaoTextBox();

            dtNgayKe = new DateTimePicker();

            dtNgayKe.Dock = DockStyle.Fill;
            dtNgayKe.Format = DateTimePickerFormat.Custom;
            dtNgayKe.CustomFormat = "dd/MM/yyyy";
            dtNgayKe.MaxDate = DateTime.Today;

            pnlDonThuoc.Controls.Add(
                TaoNhan("Mã đơn thuốc:"), 0, 0);

            pnlDonThuoc.Controls.Add(txtMaDon, 1, 0);

            pnlDonThuoc.Controls.Add(
                TaoNhan("Tên người bệnh:"), 2, 0);

            pnlDonThuoc.Controls.Add(txtBenhNhan, 3, 0);

            pnlDonThuoc.Controls.Add(
                TaoNhan("Bác sĩ kê đơn:"), 0, 1);

            pnlDonThuoc.Controls.Add(txtBacSi, 1, 1);

            pnlDonThuoc.Controls.Add(
                TaoNhan("Ngày kê đơn:"), 2, 1);

            pnlDonThuoc.Controls.Add(dtNgayKe, 3, 1);

            pnlDonThuoc.Controls.Add(
                TaoNhan("Ghi chú:"), 0, 2);

            pnlDonThuoc.Controls.Add(txtGhiChu, 1, 2);
            pnlDonThuoc.SetColumnSpan(txtGhiChu, 3);

            pnlDonThuoc.Visible = false;

            root.Controls.Add(pnlDonThuoc, 0, 2);

            // KHU VỰC CHỌN THUỐC

            TableLayoutPanel fields = TaoLayout(6, 2);
            fields.BackColor = Color.White;

            txtTimThuoc = TaoTextBox();

            cboThuoc = new ComboBox();

            cboThuoc.Dock = DockStyle.Fill;
            cboThuoc.DropDownStyle =
                ComboBoxStyle.DropDownList;

            txtDVT = TaoTextBox();
            txtGiaBan = TaoTextBox();
            txtTonKho = TaoTextBox();

            txtDVT.ReadOnly = true;
            txtGiaBan.ReadOnly = true;
            txtTonKho.ReadOnly = true;

            numSoLuong = new NumericUpDown();

            numSoLuong.Dock = DockStyle.Fill;
            numSoLuong.Minimum = 1;
            numSoLuong.Maximum = 1000000;
            numSoLuong.Value = 1;

            fields.Controls.Add(
                TaoNhan("Tìm thuốc:"), 0, 0);

            fields.Controls.Add(txtTimThuoc, 1, 0);

            fields.Controls.Add(
                TaoNhan("Chọn thuốc:"), 2, 0);

            fields.Controls.Add(cboThuoc, 3, 0);
            fields.SetColumnSpan(cboThuoc, 3);

            fields.Controls.Add(
                TaoNhan("Đơn vị:"), 0, 1);

            fields.Controls.Add(txtDVT, 1, 1);

            fields.Controls.Add(
                TaoNhan("Giá bán:"), 2, 1);

            fields.Controls.Add(txtGiaBan, 3, 1);

            fields.Controls.Add(
                TaoNhan("Số lượng tồn:"), 4, 1);

            fields.Controls.Add(txtTonKho, 5, 1);

            root.Controls.Add(fields, 0, 3);

            // LIỀU DÙNG VÀ HƯỚNG DẪN THEO ĐƠN

            pnlLieuDung = TaoThanhNut();

            txtLieuDung = new TextBox();
            txtLieuDung.Width = 220;
            txtLieuDung.Height = 28;
            txtLieuDung.Margin = new Padding(5, 7, 12, 5);

            txtHuongDan = new TextBox();
            txtHuongDan.Width = 320;
            txtHuongDan.Height = 28;
            txtHuongDan.Margin = new Padding(5, 7, 5, 5);

            pnlLieuDung.Controls.Add(
                new Label
                {
                    Text = "Liều dùng / cách dùng:",
                    AutoSize = true,
                    Margin = new Padding(5, 9, 5, 5)
                });

            pnlLieuDung.Controls.Add(txtLieuDung);

            pnlLieuDung.Controls.Add(
                new Label
                {
                    Text = "Hướng dẫn sử dụng:",
                    AutoSize = true,
                    Margin = new Padding(5, 9, 5, 5)
                });

            pnlLieuDung.Controls.Add(txtHuongDan);

            // Liều dùng và hướng dẫn được nhập cho cả hai hình thức bán.
            pnlLieuDung.Visible = true;
            pnlLieuDung.Dock = DockStyle.Fill;

            root.Controls.Add(pnlLieuDung, 0, 4);

            // NÚT THÊM THUỐC

            FlowLayoutPanel tools = TaoThanhNut();

            tools.Controls.Add(
                new Label
                {
                    Text = "Số lượng bán:",
                    AutoSize = true,
                    Margin = new Padding(5, 10, 5, 5)
                });

            numSoLuong.Dock = DockStyle.None;
            numSoLuong.Width = 90;
            numSoLuong.Margin =
                new Padding(5, 8, 5, 5);

            tools.Controls.Add(numSoLuong);

            Button btnThem = TaoNut(
                "+ Thêm / Cập nhật thuốc",
                mauXanh, 210);

            Button btnMoi = TaoNut(
                "Xóa trắng", mauDam, 100);

            tools.Controls.Add(btnThem);
            tools.Controls.Add(btnMoi);

            root.Controls.Add(tools, 0, 5);

            // GIỎ HÀNG

            dgvGioHang = TaoGrid();

            root.Controls.Add(dgvGioHang, 0, 6);

            // TỔNG TIỀN VÀ THANH TOÁN

            TableLayoutPanel footer =
                TaoLayout(2, 1);

            footer.BackColor = Color.White;

            lblTongTien = TaoNhan("TỔNG TIỀN: 0 đ");

            lblTongTien.Font =
                new Font("Segoe UI", 17, FontStyle.Bold);

            lblTongTien.ForeColor = mauThem;

            Button btnThanhToan = TaoNut(
                "THANH TOÁN", mauThem, 180);

            btnThanhToan.Anchor = AnchorStyles.Right;

            footer.Controls.Add(lblTongTien, 0, 0);
            footer.Controls.Add(btnThanhToan, 1, 0);

            root.Controls.Add(footer, 0, 7);

            // SỰ KIỆN THAY ĐỔI HÌNH THỨC BÁN

            bool dangDoi = false;

            radTheoDon.CheckedChanged += (s, e) =>
            {
                if (dangDoi)
                    return;

                if (gioHang.Count > 0 &&
                    MessageBox.Show(
                        "Đổi hình thức bán sẽ xóa giỏ hàng hiện tại. Bạn có muốn tiếp tục?",
                        "Xác nhận",
                        MessageBoxButtons.YesNo)
                        != DialogResult.Yes)
                {
                    dangDoi = true;

                    radTheoDon.Checked =
                        !radTheoDon.Checked;

                    radKhongDon.Checked =
                        !radTheoDon.Checked;

                    dangDoi = false;
                    return;
                }

                gioHang.Clear();
                viTriSua = -1;

                pnlDonThuoc.Visible =
                    radTheoDon.Checked;

                // Liều dùng và hướng dẫn sử dụng luôn hiện,
                // kể cả khi bán không theo đơn.
                pnlLieuDung.Visible = true;

                rowDon.Height = radTheoDon.Checked
                    ? 125 : 0;

                // Luôn giữ khu vực liều dùng và hướng dẫn hiển thị,
                // kể cả khi bán thuốc không theo đơn.
                rowLieu.Height = 54;

                LoadThuoc();
                CapNhatGioHang();
            };

            txtTimThuoc.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    LoadThuoc();
                    e.SuppressKeyPress = true;
                }
            };

            cboThuoc.SelectedIndexChanged +=
                (s, e) => HienThiThongTinThuoc();

            btnThem.Click += (s, e) =>
                ThemVaoGioHang();

            btnMoi.Click += (s, e) =>
                XoaTrangThuoc();

            btnThanhToan.Click += (s, e) =>
                MoThanhToan();

            dgvGioHang.CellClick +=
                DgvGioHang_CellClick;

            LoadThuoc();
            CapNhatGioHang();
        }

        // =========================================
        // 8. TẢI DANH SÁCH THUỐC TỪ SQL
        // =========================================

        private void LoadThuoc()
        {
            try
            {
                string sql = @"
                    SELECT
                        t.MaThuoc,
                        t.TenThuoc,
                        d.TenDVT,
                        t.GiaBan,
                        t.KeDon,
                        ISNULL(SUM(l.SoLuongTon), 0)
                            AS TonKho

                    FROM dbo.Thuoc t

                    INNER JOIN dbo.DonViTinh d
                        ON t.MaDVT = d.MaDVT

                    LEFT JOIN dbo.LoThuoc l
                        ON t.MaThuoc = l.MaThuoc
                        AND l.HanSuDung >= CAST(GETDATE() AS DATE)
                        AND l.SoLuongTon > 0

                    WHERE t.TrangThai = 1

                    AND
                    (
                        @TheoDon = 1
                        OR t.KeDon = 0
                    )

                    AND
                    (
                        t.MaThuoc LIKE @Tim
                        OR t.TenThuoc LIKE @Tim
                    )

                    GROUP BY
                        t.MaThuoc,
                        t.TenThuoc,
                        d.TenDVT,
                        t.GiaBan,
                        t.KeDon

                    HAVING ISNULL(SUM(l.SoLuongTon), 0) > 0

                    ORDER BY t.TenThuoc";

                DataTable dt = LayDuLieu(
                    sql,
                    P("@TheoDon", radTheoDon.Checked),
                    P("@Tim",
                        "%" + txtTimThuoc.Text.Trim() + "%"));

                cboThuoc.DisplayMember = "TenThuoc";
                cboThuoc.ValueMember = "MaThuoc";
                cboThuoc.DataSource = dt;

                cboThuoc.SelectedIndex = -1;

                HienThiThongTinThuoc();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void HienThiThongTinThuoc()
        {
            DataRowView row =
                cboThuoc.SelectedItem as DataRowView;

            if (row == null)
            {
                txtDVT.Clear();
                txtGiaBan.Clear();
                txtTonKho.Clear();
                return;
            }

            txtDVT.Text = row["TenDVT"].ToString();

            txtGiaBan.Text =
                Convert.ToDecimal(row["GiaBan"])
                    .ToString("N0");

            txtTonKho.Text =
                row["TonKho"].ToString();
        }

        // =========================================
        // 9. THÊM VÀ SỬA THUỐC TRONG GIỎ HÀNG
        // =========================================

        private void ThemVaoGioHang()
        {
            DataRowView row =
                cboThuoc.SelectedItem as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc.");
                return;
            }

            bool keDon =
                Convert.ToBoolean(row["KeDon"]);

            if (keDon && !radTheoDon.Checked)
            {
                MessageBox.Show(
                    "Thuốc này phải bán theo đơn.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLieuDung.Text)
                || string.IsNullOrWhiteSpace(txtHuongDan.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập liều dùng và hướng dẫn sử dụng cho thuốc.");

                return;
            }

            int soLuong =
                Convert.ToInt32(numSoLuong.Value);

            int tonKho =
                Convert.ToInt32(row["TonKho"]);

            string maThuoc =
                row["MaThuoc"].ToString();

            // Mỗi thuốc chỉ có một dòng trong giỏ.

            for (int i = 0; i < gioHang.Count; i++)
            {
                if (i != viTriSua &&
                    gioHang[i].MaThuoc == maThuoc)
                {
                    MessageBox.Show(
                        "Thuốc đã có trong giỏ hàng. Hãy nhấn Sửa ở dòng thuốc đó.");

                    return;
                }
            }

            if (soLuong > tonKho)
            {
                MessageBox.Show(
                    "Số lượng bán vượt quá tồn kho còn hạn sử dụng.");

                return;
            }

            DongBan item = new DongBan();

            item.MaThuoc = maThuoc;
            item.TenThuoc =
                row["TenThuoc"].ToString();

            item.DVT =
                row["TenDVT"].ToString();

            item.KeDon = keDon;
            item.SoLuong = soLuong;

            item.GiaBan =
                Convert.ToDecimal(row["GiaBan"]);

            item.LieuDung = txtLieuDung.Text.Trim();
            item.HuongDan = txtHuongDan.Text.Trim();

            if (item.GiaBan <= 0)
            {
                MessageBox.Show(
                    "Giá bán thuốc không hợp lệ.");
                return;
            }

            if (viTriSua >= 0)
                gioHang[viTriSua] = item;
            else
                gioHang.Add(item);

            CapNhatGioHang();
            XoaTrangThuoc();
        }

        private void XoaTrangThuoc()
        {
            cboThuoc.SelectedIndex = -1;

            txtDVT.Clear();
            txtGiaBan.Clear();
            txtTonKho.Clear();
            txtLieuDung.Clear();
            txtHuongDan.Clear();

            numSoLuong.Value = 1;

            viTriSua = -1;
        }

        private void CapNhatGioHang()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("MaThuoc");
            dt.Columns.Add("TenThuoc");
            dt.Columns.Add("DVT");

            dt.Columns.Add(
                "SoLuong", typeof(int));

            dt.Columns.Add(
                "GiaBan", typeof(decimal));

            dt.Columns.Add(
                "ThanhTien", typeof(decimal));

            dt.Columns.Add("LieuDung");
            dt.Columns.Add("HuongDan");

            foreach (DongBan item in gioHang)
            {
                dt.Rows.Add(
                    item.MaThuoc,
                    item.TenThuoc,
                    item.DVT,
                    item.SoLuong,
                    item.GiaBan,
                    item.ThanhTien,
                    item.LieuDung,
                    item.HuongDan);
            }

            dgvGioHang.DataSource = null;
            dgvGioHang.Columns.Clear();

            dgvGioHang.DataSource = dt;

            if (dgvGioHang.Columns.Contains("MaThuoc"))
            {
                dgvGioHang.Columns["MaThuoc"]
                    .HeaderText = "Mã thuốc";

                dgvGioHang.Columns["TenThuoc"]
                    .HeaderText = "Tên thuốc";

                dgvGioHang.Columns["DVT"]
                    .HeaderText = "ĐVT";

                dgvGioHang.Columns["SoLuong"]
                    .HeaderText = "SL";

                dgvGioHang.Columns["GiaBan"]
                    .HeaderText = "Giá bán";

                dgvGioHang.Columns["ThanhTien"]
                    .HeaderText = "Thành tiền";

                dgvGioHang.Columns["LieuDung"]
                    .HeaderText = "Liều dùng";

                dgvGioHang.Columns["HuongDan"]
                    .HeaderText = "Hướng dẫn";

                dgvGioHang.Columns["LieuDung"].Visible = true;
                dgvGioHang.Columns["HuongDan"].Visible = true;
            }

            foreach (DataGridViewColumn c
                in dgvGioHang.Columns)
            {
                c.SortMode =
                    DataGridViewColumnSortMode.NotSortable;
            }

            DinhDangCot(dgvGioHang, "GiaBan", "N0");
            DinhDangCot(dgvGioHang, "ThanhTien", "N0");

            ThemCotNut(
                dgvGioHang, "Sua", "Sửa", mauXanh);

            ThemCotNut(
                dgvGioHang, "Xoa", "Xóa", mauXoa);

            lblTongTien.Text =
                "TỔNG TIỀN: "
                + TinhTongTien().ToString("N0") + " đ";
        }

        private void DgvGioHang_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                e.RowIndex >= gioHang.Count)
                return;

            string cot =
                dgvGioHang.Columns[e.ColumnIndex].Name;

            if (cot == "Xoa")
            {
                gioHang.RemoveAt(e.RowIndex);

                XoaTrangThuoc();
                CapNhatGioHang();
            }
            else if (cot == "Sua")
            {
                DongBan item = gioHang[e.RowIndex];

                txtTimThuoc.Clear();
                LoadThuoc();

                cboThuoc.SelectedValue = item.MaThuoc;

                if (cboThuoc.SelectedIndex < 0)
                {
                    MessageBox.Show(
                        "Thuốc hiện không còn đủ điều kiện bán.");

                    return;
                }

                numSoLuong.Value = item.SoLuong;
                txtLieuDung.Text = item.LieuDung;
                txtHuongDan.Text = item.HuongDan;

                viTriSua = e.RowIndex;
            }
        }

        // =========================================
        // 10. KIỂM TRA TRƯỚC KHI THANH TOÁN
        // =========================================

        private bool KiemTraHoaDon()
        {
            if (gioHang.Count == 0)
            {
                MessageBox.Show(
                    "Giỏ hàng chưa có thuốc.");
                return false;
            }

            if (viTriSua >= 0)
            {
                MessageBox.Show(
                    "Vui lòng hoàn tất sửa dòng thuốc.");
                return false;
            }

            if (radTheoDon.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtMaDon.Text)
                    ||
                    string.IsNullOrWhiteSpace(txtBenhNhan.Text)
                    ||
                    string.IsNullOrWhiteSpace(txtBacSi.Text))
                {
                    MessageBox.Show(
                        "Vui lòng nhập đầy đủ mã đơn, tên người bệnh và bác sĩ kê đơn.");

                    return false;
                }

                foreach (DongBan item in gioHang)
                {
                    if (string.IsNullOrWhiteSpace(
                            item.LieuDung)
                        ||
                        string.IsNullOrWhiteSpace(
                            item.HuongDan))
                    {
                        MessageBox.Show(
                            "Thiếu liều dùng hoặc hướng dẫn theo đơn.");

                        return false;
                    }
                }
            }
            else
            {
                foreach (DongBan item in gioHang)
                {
                    if (item.KeDon)
                    {
                        MessageBox.Show(
                            "Không được bán thuốc kê đơn khi chưa có đơn.");

                        return false;
                    }

                    if (string.IsNullOrWhiteSpace(item.LieuDung)
                        || string.IsNullOrWhiteSpace(item.HuongDan))
                    {
                        MessageBox.Show(
                            "Vui lòng nhập liều dùng và hướng dẫn sử dụng cho tất cả thuốc.");

                        return false;
                    }
                }
            }

            return true;
        }

        // =========================================
        // 11. BIỂU MẪU THANH TOÁN
        // =========================================

        private void MoThanhToan()
        {
            if (!KiemTraHoaDon())
                return;

            decimal tongTien = TinhTongTien();

            using (Form f = new Form())
            {
                f.Text = "Thanh toán hóa đơn";

                f.ClientSize = new Size(520, 390);

                f.StartPosition =
                    FormStartPosition.CenterParent;

                f.FormBorderStyle =
                    FormBorderStyle.FixedDialog;

                f.MaximizeBox = false;
                f.MinimizeBox = false;

                f.BackColor = Color.White;

                TableLayoutPanel root =
                    TaoLayout(1, 7);

                root.Padding = new Padding(20);

                for (int i = 0; i < 6; i++)
                {
                    root.RowStyles.Add(
                        new RowStyle(SizeType.Absolute, 48));
                }

                root.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100));

                root.Controls.Add(
                    TaoTieuDe("THANH TOÁN"), 0, 0);

                Label lblTong = TaoNhan(
                    "TỔNG TIỀN: "
                    + tongTien.ToString("N0") + " đ");

                lblTong.ForeColor = mauThem;

                lblTong.Font =
                    new Font(
                        "Segoe UI", 20,
                        FontStyle.Bold);

                root.Controls.Add(lblTong, 0, 1);

                ComboBox cboPT = new ComboBox();

                cboPT.Dock = DockStyle.Fill;

                cboPT.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cboPT.Items.Add("Tiền mặt");
                cboPT.Items.Add("Chuyển khoản");

                cboPT.SelectedIndex = 0;

                root.Controls.Add(cboPT, 0, 2);

                NumericUpDown numTienKhach =
                    new NumericUpDown();

                numTienKhach.Dock = DockStyle.Fill;
                numTienKhach.Maximum = 999999999999999M;
                numTienKhach.DecimalPlaces = 2;
                numTienKhach.ThousandsSeparator = true;

                numTienKhach.Value =
                    Math.Min(tongTien,
                    numTienKhach.Maximum);

                root.Controls.Add(
                    TaoNhan("Tiền khách đưa:"), 0, 3);

                root.Controls.Add(numTienKhach, 0, 4);

                Label lblTra = TaoNhan(
                    "Tiền trả lại: 0 đ");

                root.Controls.Add(lblTra, 0, 5);

                Action tinhTienTra = () =>
                {
                    bool tienMat =
                        cboPT.SelectedIndex == 0;

                    numTienKhach.Enabled = tienMat;

                    if (!tienMat)
                    {
                        lblTra.Text =
                            "Kiểm tra đã nhận đủ tiền chuyển khoản.";
                    }
                    else if (
                        numTienKhach.Value < tongTien)
                    {
                        lblTra.Text =
                            "Số tiền khách đưa chưa đủ.";
                    }
                    else
                    {
                        lblTra.Text =
                            "Tiền trả lại: "
                            + (numTienKhach.Value - tongTien)
                            .ToString("N0") + " đ";
                    }
                };

                numTienKhach.ValueChanged +=
                    (s, e) => tinhTienTra();

                cboPT.SelectedIndexChanged +=
                    (s, e) => tinhTienTra();

                FlowLayoutPanel buttons =
                    TaoThanhNut();

                Button btnLuu = TaoNut(
                    "Xác nhận thanh toán",
                    mauThem, 210);

                Button btnHuy = TaoNut(
                    "Hủy", Color.Gray, 90);

                buttons.Controls.Add(btnLuu);
                buttons.Controls.Add(btnHuy);

                root.Controls.Add(buttons, 0, 6);

                btnHuy.Click += (s, e) => f.Close();

                btnLuu.Click += (s, e) =>
                {
                    if (cboPT.SelectedIndex == 0 &&
                        numTienKhach.Value < tongTien)
                    {
                        MessageBox.Show(
                            "Tiền khách đưa chưa đủ.");

                        return;
                    }

                    if (MessageBox.Show(
                        "Xác nhận đã nhận đủ tiền và lưu hóa đơn?",
                        "Xác nhận",
                        MessageBoxButtons.YesNo)
                        != DialogResult.Yes)
                        return;

                    string maHD =
                        "HD" + Guid.NewGuid()
                            .ToString("N")
                            .Substring(0, 8)
                            .ToUpper();

                    btnLuu.Enabled = false;

                    if (LuuHoaDon(maHD, cboPT.Text))
                    {
                        MessageBox.Show(
                            "Thanh toán thành công!\nMã hóa đơn: "
                            + maHD);

                        gioHang.Clear();

                        txtMaDon.Clear();
                        txtBenhNhan.Clear();
                        txtBacSi.Clear();
                        txtGhiChu.Clear();

                        XoaTrangThuoc();
                        LoadThuoc();
                        CapNhatGioHang();

                        f.DialogResult = DialogResult.OK;
                        f.Close();

                        if (MessageBox.Show(
                            "Bạn có muốn in hóa đơn không?",
                            "In hóa đơn",
                            MessageBoxButtons.YesNo)
                            == DialogResult.Yes)
                        {
                            XemChiTiet(false, maHD);
                        }
                    }
                    else
                    {
                        btnLuu.Enabled = true;
                    }
                };

                f.Controls.Add(root);

                tinhTienTra();

                f.ShowDialog();
            }
        }

        // =========================================
        // 12. LƯU ĐƠN THUỐC, HÓA ĐƠN VÀ TRỪ KHO
        // =========================================

        private bool LuuHoaDon(
            string maHD,
            string phuongThuc)
        {
            bool theoDon = radTheoDon.Checked;

            string maDon = theoDon
                ? txtMaDon.Text.Trim()
                : null;

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlTransaction tran =
                        conn.BeginTransaction(
                            IsolationLevel.Serializable))
                    {
                        try
                        {
                            // Không cộng/trừ kho hai lần
                            // nếu SQL đã có trigger.

                            using (SqlCommand check =
                                new SqlCommand(
                                @"SELECT COUNT(*)
                                  FROM sys.triggers
                                  WHERE is_disabled = 0
                                  AND parent_id IN
                                  (
                                      OBJECT_ID('dbo.HoaDon'),
                                      OBJECT_ID('dbo.ChiTietHoaDon'),
                                      OBJECT_ID('dbo.LoThuoc')
                                  )",
                                conn, tran))
                            {
                                if (Convert.ToInt32(
                                    check.ExecuteScalar()) > 0)
                                {
                                    throw new Exception(
                                        "Database có trigger trên bảng bán hàng hoặc kho. Cần kiểm tra trigger trước khi trừ tồn kho bằng C#.");
                                }
                            }

                            // 1. LƯU THÔNG TIN ĐƠN THUỐC

                            if (theoDon)
                            {
                                ThucThi(
                                    conn, tran,
                                    @"INSERT INTO dbo.DonThuoc
                                    (
                                        MaDon,
                                        TenBenhNhan,
                                        TenBacSi,
                                        NgayKeDon,
                                        GhiChu
                                    )
                                    VALUES
                                    (
                                        @Ma,
                                        @BenhNhan,
                                        @BacSi,
                                        @Ngay,
                                        @GhiChu
                                    )",

                                    P("@Ma", maDon),

                                    P("@BenhNhan",
                                        txtBenhNhan.Text.Trim()),

                                    P("@BacSi",
                                        txtBacSi.Text.Trim()),

                                    P("@Ngay",
                                        dtNgayKe.Value.Date),

                                    P("@GhiChu",
                                        txtGhiChu.Text.Trim()));
                            }

                            // 2. LƯU HÓA ĐƠN

                            ThucThi(
                                conn, tran,

                                @"INSERT INTO dbo.HoaDon
                                (
                                    MaHD,
                                    MaDon,
                                    NgayBan,
                                    TongTien,
                                    PhuongThucTT
                                )
                                VALUES
                                (
                                    @MaHD,
                                    @MaDon,
                                    GETDATE(),
                                    @TongTien,
                                    @PT
                                )",

                                P("@MaHD", maHD),

                                new SqlParameter(
                                    "@MaDon",
                                    SqlDbType.VarChar)
                                {
                                    Value = theoDon
                                        ? (object)maDon
                                        : DBNull.Value
                                },

                                P("@TongTien",
                                    TinhTongTien()),

                                P("@PT", phuongThuc));

                            // 3. XỬ LÝ TỪNG THUỐC

                            foreach (DongBan item in gioHang)
                            {
                                // Kiểm tra lại thông tin thuốc
                                // ngay trước khi bán.

                                using (SqlCommand cmd =
                                    new SqlCommand(
                                        @"SELECT
                                            GiaBan,
                                            KeDon
                                          FROM dbo.Thuoc
                                          WITH (UPDLOCK, HOLDLOCK)
                                          WHERE MaThuoc = @Ma
                                          AND TrangThai = 1",
                                        conn, tran))
                                {
                                    cmd.Parameters.Add(
                                        P("@Ma", item.MaThuoc));

                                    using (SqlDataReader rd =
                                        cmd.ExecuteReader())
                                    {
                                        if (!rd.Read())
                                        {
                                            throw new Exception(
                                                "Thuốc không còn kinh doanh: "
                                                + item.TenThuoc);
                                        }

                                        decimal gia =
                                            Convert.ToDecimal(
                                                rd["GiaBan"]);

                                        bool keDon =
                                            Convert.ToBoolean(
                                                rd["KeDon"]);

                                        if (keDon && !theoDon)
                                        {
                                            throw new Exception(
                                                "Thuốc phải bán theo đơn: "
                                                + item.TenThuoc);
                                        }

                                        if (gia != item.GiaBan)
                                        {
                                            throw new Exception(
                                                "Giá bán đã thay đổi. Vui lòng cập nhật giỏ hàng: "
                                                + item.TenThuoc);
                                        }
                                    }
                                }

                                // 4. LƯU CHI TIẾT ĐƠN THUỐC

                                if (theoDon)
                                {
                                    ThucThi(
                                        conn, tran,

                                        @"INSERT INTO
                                          dbo.ChiTietDonThuoc
                                        (
                                            MaDon,
                                            MaThuoc,
                                            SoLuong,
                                            LieuDung,
                                            HuongDanSuDung
                                        )
                                        VALUES
                                        (
                                            @MaDon,
                                            @MaThuoc,
                                            @SL,
                                            @LieuDung,
                                            @HuongDan
                                        )",

                                        P("@MaDon", maDon),

                                        P("@MaThuoc",
                                            item.MaThuoc),

                                        P("@SL",
                                            item.SoLuong),

                                        P("@LieuDung",
                                            item.LieuDung),

                                        P("@HuongDan",
                                            item.HuongDan));
                                }

                                // 5. LẤY LÔ THUỐC THEO FEFO
                                // HẠN SỬ DỤNG GẦN NHẤT

                                List<DongLo> cacLo =
                                    new List<DongLo>();

                                using (SqlCommand cmd =
                                    new SqlCommand(
                                    @"SELECT
                                          MaLo,
                                          SoLuongTon

                                      FROM dbo.LoThuoc
                                      WITH (UPDLOCK, HOLDLOCK)

                                      WHERE MaThuoc = @MaThuoc

                                      AND SoLuongTon > 0

                                      AND HanSuDung >=
                                          CAST(GETDATE() AS DATE)

                                      ORDER BY
                                          HanSuDung ASC,
                                          MaLo ASC",

                                    conn, tran))
                                {
                                    cmd.Parameters.Add(
                                        P("@MaThuoc",
                                            item.MaThuoc));

                                    using (SqlDataReader rd =
                                        cmd.ExecuteReader())
                                    {
                                        while (rd.Read())
                                        {
                                            cacLo.Add(
                                                new DongLo
                                                {
                                                    MaLo =
                                                        rd["MaLo"]
                                                        .ToString(),

                                                    SoLuongTon =
                                                        Convert.ToInt32(
                                                        rd["SoLuongTon"])
                                                });
                                        }
                                    }
                                }

                                int conThieu =
                                    item.SoLuong;

                                foreach (DongLo lo in cacLo)
                                {
                                    if (conThieu <= 0)
                                        break;

                                    int slBan = Math.Min(
                                        lo.SoLuongTon,
                                        conThieu);

                                    // 6. TRỪ TỒN KHO

                                    int kq = ThucThi(
                                        conn, tran,

                                        @"UPDATE dbo.LoThuoc

                                          SET SoLuongTon =
                                              SoLuongTon - @SL

                                          WHERE MaLo = @MaLo

                                          AND SoLuongTon >= @SL

                                          AND HanSuDung >=
                                              CAST(GETDATE() AS DATE)",

                                        P("@SL", slBan),

                                        P("@MaLo", lo.MaLo));

                                    if (kq != 1)
                                    {
                                        throw new Exception(
                                            "Không thể cập nhật lô thuốc.");
                                    }

                                    // 7. LƯU CHI TIẾT HÓA ĐƠN

                                    ThucThi(
                                        conn, tran,

                                        @"INSERT INTO
                                          dbo.ChiTietHoaDon
                                        (
                                            MaHD,
                                            MaLo,
                                            SoLuong,
                                            DonGiaBan,
                                            LieuDung,
                                            HuongDanSuDung
                                        )
                                        VALUES
                                        (
                                            @MaHD,
                                            @MaLo,
                                            @SL,
                                            @GiaBan,
                                            @LieuDung,
                                            @HuongDan
                                        )",

                                        P("@MaHD", maHD),

                                        P("@MaLo", lo.MaLo),

                                        P("@SL", slBan),

                                        P("@GiaBan",
                                            item.GiaBan),

                                        P("@LieuDung",
                                            item.LieuDung),

                                        P("@HuongDan",
                                            item.HuongDan));

                                    conThieu -= slBan;
                                }

                                // Không đủ thuốc thì hủy
                                // toàn bộ giao dịch.

                                if (conThieu > 0)
                                {
                                    throw new Exception(
                                        "Không đủ tồn kho còn hạn sử dụng: "
                                        + item.TenThuoc);
                                }
                            }

                            tran.Commit();

                            return true;
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lưu giao dịch.\n\n"
                    + ex.Message,

                    "Lỗi thanh toán",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // =========================================
        // 13. QUẢN LÝ ĐƠN THUỐC VÀ HÓA ĐƠN
        // =========================================

        private void HienThiDanhSach(bool laDonThuoc)
        {
            XoaNoiDung();

            TableLayoutPanel root =
                TaoLayout(1, 4);

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 50));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 50));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 50));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            contentPanel.Controls.Add(root);

            root.Controls.Add(
                TaoTieuDe(
                    laDonThuoc
                    ? "DANH SÁCH ĐƠN THUỐC"
                    : "QUẢN LÝ HÓA ĐƠN"),
                0, 0);

            FlowLayoutPanel search =
                TaoThanhNut();

            TextBox txtTim = new TextBox();
            txtTim.Width = 250;

            Button btnTim = TaoNut(
                "Tìm kiếm", mauXanh, 105);

            Button btnMoi = TaoNut(
                "Làm mới", mauDam, 100);

            search.Controls.Add(txtTim);
            search.Controls.Add(btnTim);
            search.Controls.Add(btnMoi);

            root.Controls.Add(search, 0, 1);

            FlowLayoutPanel filter =
                TaoThanhNut();

            CheckBox chkNgay = new CheckBox();

            chkNgay.Text = "Lọc theo ngày";
            chkNgay.AutoSize = true;

            DateTimePicker dtTu =
                new DateTimePicker();

            dtTu.Format = DateTimePickerFormat.Short;
            dtTu.Value = DateTime.Today.AddDays(-30);
            dtTu.Width = 110;

            DateTimePicker dtDen =
                new DateTimePicker();

            dtDen.Format =
                DateTimePickerFormat.Short;

            dtDen.Width = 110;

            ComboBox cboPT = new ComboBox();

            cboPT.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboPT.Items.Add("Tất cả");
            cboPT.Items.Add("Tiền mặt");
            cboPT.Items.Add("Chuyển khoản");

            cboPT.SelectedIndex = 0;
            cboPT.Width = 125;

            Button btnLoc = TaoNut(
                "Lọc", mauXanh, 75);

            filter.Controls.Add(chkNgay);

            filter.Controls.Add(new Label
            {
                Text = "Từ:",
                AutoSize = true
            });

            filter.Controls.Add(dtTu);

            filter.Controls.Add(new Label
            {
                Text = "Đến:",
                AutoSize = true
            });

            filter.Controls.Add(dtDen);

            if (!laDonThuoc)
                filter.Controls.Add(cboPT);

            filter.Controls.Add(btnLoc);

            root.Controls.Add(filter, 0, 2);

            DataGridView dgv = TaoGrid();

            root.Controls.Add(dgv, 0, 3);

            Action taiDuLieu = () =>
            {
                try
                {
                    if (chkNgay.Checked &&
                        dtTu.Value.Date > dtDen.Value.Date)
                    {
                        MessageBox.Show(
                            "Khoảng thời gian không hợp lệ.");
                        return;
                    }

                    string sql;

                    if (laDonThuoc)
                    {
                        sql = @"
                            SELECT
                                d.MaDon AS [Mã đơn thuốc],
                                d.TenBenhNhan AS [Người bệnh],
                                d.TenBacSi AS [Bác sĩ],
                                d.NgayKeDon AS [Ngày kê đơn]

                            FROM dbo.DonThuoc d

                            WHERE EXISTS
                            (
                                SELECT 1
                                FROM dbo.HoaDon h
                                WHERE h.MaDon = d.MaDon
                            )

                            AND
                            (
                                d.MaDon LIKE @Tim
                                OR d.TenBenhNhan LIKE @Tim
                                OR d.TenBacSi LIKE @Tim
                            )

                            AND
                            (
                                @Loc = 0
                                OR
                                (
                                    d.NgayKeDon >= @Tu
                                    AND d.NgayKeDon < @Den
                                )
                            )

                            ORDER BY d.NgayKeDon DESC";
                    }
                    else
                    {
                        sql = @"
                            SELECT
                                MaHD AS [Mã hóa đơn],
                                NgayBan AS [Ngày bán],
                                MaDon AS [Mã đơn thuốc],
                                CASE WHEN MaDon IS NULL
                                     THEN N'Không theo đơn'
                                     ELSE N'Theo đơn'
                                END AS [Hình thức bán],
                                PhuongThucTT AS [Thanh toán],
                                TongTien AS [Tổng tiền]

                            FROM dbo.HoaDon

                            WHERE
                            (
                                MaHD LIKE @Tim
                                OR MaDon LIKE @Tim
                            )

                            AND
                            (
                                @Loc = 0
                                OR
                                (
                                    NgayBan >= @Tu
                                    AND NgayBan < @Den
                                )
                            )

                            AND
                            (
                                @PT = N'Tất cả'
                                OR PhuongThucTT = @PT
                            )

                            ORDER BY NgayBan DESC";
                    }

                    dgv.DataSource = null;
                    dgv.Columns.Clear();

                    dgv.DataSource = LayDuLieu(
                        sql,

                        P("@Tim",
                            "%" + txtTim.Text.Trim() + "%"),

                        P("@Loc", chkNgay.Checked),

                        P("@Tu", dtTu.Value.Date),

                        P("@Den",
                            dtDen.Value.Date.AddDays(1)),

                        P("@PT", cboPT.Text));

                    DinhDangCot(
                        dgv, "Ngày kê đơn", "dd/MM/yyyy");

                    DinhDangCot(
                        dgv, "Ngày bán", "dd/MM/yyyy HH:mm");

                    DinhDangCot(
                        dgv, "Tổng tiền", "N0");

                    ThemCotNut(
                        dgv, "ChiTiet",
                        "Chi tiết", mauXanh);
                }
                catch (Exception ex)
                {
                    BaoLoi(ex);
                }
            };

            btnTim.Click += (s, e) => taiDuLieu();

            btnLoc.Click += (s, e) => taiDuLieu();

            btnMoi.Click += (s, e) =>
            {
                txtTim.Clear();
                chkNgay.Checked = false;
                cboPT.SelectedIndex = 0;

                taiDuLieu();
            };

            txtTim.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    taiDuLieu();
                    e.SuppressKeyPress = true;
                }
            };

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 ||
                    e.ColumnIndex < 0)
                    return;

                if (dgv.Columns[e.ColumnIndex].Name
                    != "ChiTiet")
                    return;

                string cotMa = laDonThuoc
                    ? "Mã đơn thuốc"
                    : "Mã hóa đơn";

                string ma = Convert.ToString(
                    dgv.Rows[e.RowIndex]
                        .Cells[cotMa].Value);

                XemChiTiet(laDonThuoc, ma);
            };

            taiDuLieu();
        }

        // =========================================
        // 14. XEM CHI TIẾT ĐƠN THUỐC / HÓA ĐƠN
        // =========================================

        private void XemChiTiet(
            bool laDonThuoc,
            string ma)
        {
            try
            {
                DataTable info;
                DataTable chiTiet;

                if (laDonThuoc)
                {
                    info = LayDuLieu(
                        @"SELECT
                              MaDon AS [Mã đơn thuốc],
                              TenBenhNhan AS [Người bệnh],
                              TenBacSi AS [Bác sĩ],
                              NgayKeDon AS [Ngày kê đơn],
                              GhiChu AS [Ghi chú]

                          FROM dbo.DonThuoc
                          WHERE MaDon = @Ma",

                        P("@Ma", ma));

                    chiTiet = LayDuLieu(
                        @"SELECT
                              t.TenThuoc AS [Tên thuốc],
                              d.TenDVT AS [ĐVT],
                              ct.SoLuong AS [Số lượng],
                              ct.LieuDung AS [Liều dùng],
                              ct.HuongDanSuDung
                                  AS [Hướng dẫn sử dụng]

                          FROM dbo.ChiTietDonThuoc ct

                          INNER JOIN dbo.Thuoc t
                              ON ct.MaThuoc = t.MaThuoc

                          INNER JOIN dbo.DonViTinh d
                              ON t.MaDVT = d.MaDVT

                          WHERE ct.MaDon = @Ma",

                        P("@Ma", ma));
                }
                else
                {
                    info = LayDuLieu(
                        @"SELECT
                              MaHD AS [Mã hóa đơn],
                              NgayBan AS [Ngày bán],
                              MaDon AS [Mã đơn thuốc],
                              PhuongThucTT AS [Thanh toán],
                              TongTien AS [Tổng tiền]

                          FROM dbo.HoaDon

                          WHERE MaHD = @Ma",

                        P("@Ma", ma));

                    chiTiet = LayDuLieu(
                        @"SELECT
                              t.TenThuoc AS [Tên thuốc],
                              d.TenDVT AS [ĐVT],
                              l.SoLo AS [Số lô],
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

                          WHERE ct.MaHD = @Ma",

                        P("@Ma", ma));
                }

                if (info.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy dữ liệu.");
                    return;
                }

                List<string> noiDung =
                    new List<string>();

                foreach (DataColumn col in info.Columns)
                {
                    object v =
                        info.Rows[0][col.ColumnName];

                    string value;

                    if (v is DateTime)
                    {
                        value = Convert.ToDateTime(v)
                            .ToString("dd/MM/yyyy HH:mm");
                    }
                    else if (v is decimal)
                    {
                        value = Convert.ToDecimal(v)
                            .ToString("N0") + " đ";
                    }
                    else
                    {
                        value = Convert.ToString(v);
                    }

                    noiDung.Add(
                        col.ColumnName + ": " + value);
                }

                if (laDonThuoc)
                {
                    DataTable hd = LayDuLieu(
                        @"SELECT MaHD
                          FROM dbo.HoaDon
                          WHERE MaDon = @Ma",

                        P("@Ma", ma));

                    foreach (DataRow row in hd.Rows)
                    {
                        noiDung.Add(
                            "Hóa đơn liên quan: "
                            + row["MaHD"]);
                    }
                }

                using (Form f = new Form())
                {
                    f.Text = laDonThuoc
                        ? "Chi tiết đơn thuốc"
                        : "Chi tiết hóa đơn";

                    f.ClientSize = new Size(1000, 600);

                    f.StartPosition =
                        FormStartPosition.CenterScreen;

                    f.BackColor = mauNen;

                    TableLayoutPanel root =
                        TaoLayout(1, 4);

                    root.Padding = new Padding(15);

                    root.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 50));

                    root.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 175));

                    root.RowStyles.Add(
                        new RowStyle(
                            SizeType.Percent, 100));

                    root.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 55));

                    root.Controls.Add(
                        TaoTieuDe(
                            laDonThuoc
                            ? "CHI TIẾT ĐƠN THUỐC"
                            : "CHI TIẾT HÓA ĐƠN"),
                        0, 0);

                    TextBox lblInfo = new TextBox();

                    lblInfo.Multiline = true;
                    lblInfo.ReadOnly = true;
                    lblInfo.Dock = DockStyle.Fill;
                    lblInfo.ScrollBars =
                        ScrollBars.Vertical;

                    lblInfo.Text =
                        string.Join(
                        Environment.NewLine,
                        noiDung.ToArray());

                    root.Controls.Add(lblInfo, 0, 1);

                    DataGridView dgv = TaoGrid();

                    root.Controls.Add(dgv, 0, 2);

                    // Đợi dữ liệu được liên kết xong
                    // mới định dạng để tránh lỗi null.

                    dgv.DataBindingComplete += (s, e) =>
                    {
                        DinhDangCot(
                            dgv, "Đơn giá", "N0");

                        DinhDangCot(
                            dgv, "Thành tiền", "N0");
                    };

                    dgv.DataSource = chiTiet;

                    FlowLayoutPanel buttons =
                        TaoThanhNut();

                    Button btnIn = TaoNut(
                        "In", mauXanh, 100);

                    Button btnDong = TaoNut(
                        "Đóng", mauDam, 90);

                    btnIn.Click += (s, e) =>
                    {
                        InChungTu(
                            laDonThuoc
                            ? "THÔNG TIN ĐƠN THUỐC ĐÃ LƯU"
                            : "HÓA ĐƠN BÁN THUỐC",
                            noiDung,
                            chiTiet);
                    };

                    btnDong.Click +=
                        (s, e) => f.Close();

                    buttons.Controls.Add(btnIn);
                    buttons.Controls.Add(btnDong);

                    root.Controls.Add(
                        buttons, 0, 3);

                    f.Controls.Add(root);

                    f.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // =========================================
        // 15. IN HÓA ĐƠN VÀ ĐƠN THUỐC ĐÃ LƯU
        // =========================================

        private void InChungTu(
            string title,
            List<string> info,
            DataTable chiTiet)
        {
            try
            {
                List<string> lines =
                    new List<string>();

                lines.Add("NHÀ THUỐC");
                lines.Add(title);
                lines.Add("");

                foreach (string line in info)
                    lines.Add(line);

                lines.Add(
                    "---------------------------------------");

                int stt = 1;

                foreach (DataRow row in chiTiet.Rows)
                {
                    lines.Add(
                        stt + ". THÔNG TIN THUỐC");

                    foreach (DataColumn col
                        in chiTiet.Columns)
                    {
                        string value =
                            Convert.ToString(
                                row[col.ColumnName]);

                        if (row[col.ColumnName] is decimal)
                        {
                            value = Convert.ToDecimal(
                                row[col.ColumnName])
                                .ToString("N0");
                        }

                        lines.Add(
                            col.ColumnName + ": " + value);
                    }

                    lines.Add("");
                    stt++;
                }

                lines.Add(
                    "---------------------------------------");

                lines.Add("Người bán: ....................");

                int index = 0;

                using (PrintDocument doc =
                    new PrintDocument())

                using (Font font =
                    new Font("Arial", 11))

                using (PrintPreviewDialog preview =
                    new PrintPreviewDialog())
                {
                    doc.DocumentName = title;

                    doc.BeginPrint +=
                        (s, e) => index = 0;

                    doc.PrintPage += (s, e) =>
                    {
                        float y = e.MarginBounds.Top;

                        while (index < lines.Count)
                        {
                            SizeF size =
                                e.Graphics.MeasureString(
                                    lines[index],
                                    font,
                                    e.MarginBounds.Width);

                            float height =
                                size.Height + 5;

                            if (y + height >
                                e.MarginBounds.Bottom)
                            {
                                // Tránh lặp trang vô hạn
                                // nếu dòng quá dài.

                                if (y == e.MarginBounds.Top)
                                {
                                    height =
                                        e.MarginBounds.Height;
                                }
                                else
                                {
                                    break;
                                }
                            }

                            e.Graphics.DrawString(
                                lines[index],
                                font,
                                Brushes.Black,

                                new RectangleF(
                                    e.MarginBounds.Left,
                                    y,
                                    e.MarginBounds.Width,
                                    height));

                            y += height;
                            index++;
                        }

                        e.HasMorePages =
                            index < lines.Count;
                    };

                    preview.Document = doc;
                    preview.Width = 950;
                    preview.Height = 700;

                    preview.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }
    }
}
