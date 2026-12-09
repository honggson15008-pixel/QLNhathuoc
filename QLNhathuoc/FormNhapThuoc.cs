
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QLNhathuoc
{
    public class FormNhapThuoc : Form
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

        private DataGridView dgvPhieuNhap;
        private TextBox txtTimKiem;

        private DateTimePicker dtTuNgay;
        private DateTimePicker dtDenNgay;
        private CheckBox chkLocNgay;

        private Label lblSoPhieu;
        private Label lblTongTien;

        public FormNhapThuoc()
        {
            TaoGiaoDien();

            Load += (s, e) => LoadPhieuNhap();
        }

        // =========================================
        // 2. GIAO DIỆN CHÍNH
        // =========================================

        private void TaoGiaoDien()
        {
            Text = "Quản lý nhà cung cấp và nhập thuốc";
            BackColor = mauNen;
            Font = new Font("Segoe UI", 10);

            TableLayoutPanel layout = TaoLayout(
                1, 5);

            layout.Padding = new Padding(15);

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 90));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Controls.Add(layout);

            Label title = TaoTieuDe(
                "DANH SÁCH PHIẾU NHẬP");

            layout.Controls.Add(title, 0, 0);

            // THANH CHỨC NĂNG

            FlowLayoutPanel tools = TaoThanhNut();

            Button btnNhap = TaoNut(
                "+ Lập phiếu nhập", mauThem, 155);

            Button btnNCC = TaoNut(
                "Quản lý nhà cung cấp", mauXanh, 200);

            Button btnMoi = TaoNut(
                "Làm mới", mauDam, 100);

            btnNhap.Click += (s, e) => MoPhieuNhap();

            btnNCC.Click += (s, e) =>
                MoQuanLyNhaCungCap();

            btnMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                chkLocNgay.Checked = false;
                LoadPhieuNhap();
            };

            tools.Controls.Add(btnNhap);
            tools.Controls.Add(btnNCC);
            tools.Controls.Add(btnMoi);

            layout.Controls.Add(tools, 0, 1);

            // THỐNG KÊ

            TableLayoutPanel cards = TaoLayout(2, 1);

            lblSoPhieu = ThemCard(
                cards,
                0,
                "SỐ PHIẾU NHẬP",
                mauXanh);

            lblTongTien = ThemCard(
                cards,
                1,
                "TỔNG TIỀN NHẬP",
                mauThem);

            layout.Controls.Add(cards, 0, 2);

            // TÌM KIẾM VÀ LỌC

            TableLayoutPanel search = TaoLayout(1, 2);

            search.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            search.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            FlowLayoutPanel hang1 = TaoThanhNut();

            txtTimKiem = new TextBox();
            txtTimKiem.Width = 300;
            txtTimKiem.Margin =
                new Padding(5, 9, 5, 5);

            Button btnTim = TaoNut(
                "Tìm kiếm", mauXanh, 100);

            btnTim.Click += (s, e) =>
                LoadPhieuNhap();

            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    LoadPhieuNhap();
                    e.SuppressKeyPress = true;
                }
            };

            hang1.Controls.Add(TaoNhan("Tìm kiếm:"));
            hang1.Controls.Add(txtTimKiem);
            hang1.Controls.Add(btnTim);

            search.Controls.Add(hang1, 0, 0);

            FlowLayoutPanel hang2 = TaoThanhNut();

            chkLocNgay = new CheckBox();
            chkLocNgay.Text = "Lọc theo ngày";
            chkLocNgay.AutoSize = true;
            chkLocNgay.Margin =
                new Padding(5, 12, 5, 5);

            dtTuNgay = new DateTimePicker();
            dtTuNgay.Format =
                DateTimePickerFormat.Custom;

            dtTuNgay.CustomFormat = "dd/MM/yyyy";
            dtTuNgay.Width = 115;
            dtTuNgay.Value =
                DateTime.Today.AddDays(-30);

            dtDenNgay = new DateTimePicker();
            dtDenNgay.Format =
                DateTimePickerFormat.Custom;

            dtDenNgay.CustomFormat = "dd/MM/yyyy";
            dtDenNgay.Width = 115;

            Button btnLoc = TaoNut(
                "Lọc", mauXanh, 80);

            btnLoc.Click += (s, e) =>
                LoadPhieuNhap();

            hang2.Controls.Add(chkLocNgay);
            hang2.Controls.Add(TaoNhan("Từ:"));
            hang2.Controls.Add(dtTuNgay);
            hang2.Controls.Add(TaoNhan("Đến:"));
            hang2.Controls.Add(dtDenNgay);
            hang2.Controls.Add(btnLoc);

            search.Controls.Add(hang2, 0, 1);

            layout.Controls.Add(search, 0, 3);

            // DANH SÁCH PHIẾU NHẬP

            dgvPhieuNhap = TaoGrid();

            dgvPhieuNhap.CellClick +=
    DgvPhieuNhap_CellContentClick;

            layout.Controls.Add(
                dgvPhieuNhap, 0, 4);
        }

        // =========================================
        // 3. CÁC HÀM TẠO GIAO DIỆN
        // =========================================

        private TableLayoutPanel TaoLayout(
            int columns, int rows)
        {
            TableLayoutPanel p =
                new TableLayoutPanel();

            p.Dock = DockStyle.Fill;
            p.ColumnCount = columns;
            p.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                p.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        100f / columns));
            }

            return p;
        }

        private Label TaoTieuDe(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                ForeColor = mauDam,
                Font = new Font(
                    "Segoe UI", 18,
                    FontStyle.Bold),

                TextAlign =
                    ContentAlignment.MiddleLeft
            };
        }

        private Label TaoNhan(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = mauDam,

                Font = new Font(
                    "Segoe UI", 10,
                    FontStyle.Bold),

                Margin = new Padding(5, 10, 5, 5)
            };
        }

        private Button TaoNut(
            string text, Color color, int width)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Width = width;
            btn.Height = 36;
            btn.Margin = new Padding(5, 4, 5, 4);

            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);

            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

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

        private TextBox TaoTextBox()
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 8, 5, 5)
            };
        }

        private ComboBox TaoComboBox()
        {
            return new ComboBox
            {
                Dock = DockStyle.Fill,

                DropDownStyle =
                    ComboBoxStyle.DropDownList,

                Margin = new Padding(5, 8, 5, 5)
            };
        }

        private NumericUpDown TaoSo(
            decimal min,
            decimal max,
            int decimals)
        {
            return new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = min,
                Maximum = max,
                DecimalPlaces = decimals,
                ThousandsSeparator = true,
                Margin = new Padding(5, 8, 5, 5)
            };
        }

        private DataGridView TaoGrid()
        {
            DataGridView dgv = new DataGridView();

            dgv.Dock = DockStyle.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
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
                new Font(
                    "Segoe UI", 9, FontStyle.Bold);

            dgv.ColumnHeadersHeight = 42;
            dgv.RowTemplate.Height = 38;

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 245);

            dgv.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 252);

            return dgv;
        }

        private Label ThemCard(
            TableLayoutPanel layout,
            int col,
            string title,
            Color color)
        {
            Panel card = new Panel();

            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Margin = new Padding(5);

            Label name = new Label();

            name.Text = title;
            name.AutoSize = true;
            name.ForeColor = Color.Gray;

            name.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);

            name.Location = new Point(15, 10);

            Label value = new Label();

            value.Text = "--";
            value.AutoSize = true;
            value.ForeColor = color;

            value.Font = new Font(
                "Segoe UI", 20, FontStyle.Bold);

            value.Location = new Point(15, 33);

            card.Controls.Add(name);
            card.Controls.Add(value);

            layout.Controls.Add(card, col, 0);

            return value;
        }

        private void ThemCotNut(
            DataGridView dgv,
            string name,
            string text,
            int width,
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

            col.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;

            col.Width = width;

            col.DefaultCellStyle.BackColor = color;
            col.DefaultCellStyle.ForeColor = Color.White;

            col.DefaultCellStyle.SelectionBackColor =
                color;

            col.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgv.Columns.Add(col);
        }

        private Form TaoCuaSo(
            string title,
            int width,
            int height)
        {
            return new Form
            {
                Text = title,
                ClientSize = new Size(width, height),

                StartPosition =
                    FormStartPosition.CenterParent,

                BackColor = mauNen,

                Font = new Font("Segoe UI", 10),

                ShowInTaskbar = false,
                MinimizeBox = false,

                AutoScroll = true
            };
        }

        // =========================================
        // 4. HÀM TRUY VẤN SQL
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
            string sql,
            params SqlParameter[] parameters)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))

            using (SqlCommand cmd =
                new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);

                conn.Open();

                return cmd.ExecuteNonQuery();
            }
        }

        private int ThucThiTran(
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

        // =========================================
        // 5. TẢI DANH SÁCH PHIẾU NHẬP
        // =========================================

        private void LoadPhieuNhap()
        {
            try
            {
                if (chkLocNgay.Checked &&
                    dtTuNgay.Value.Date >
                    dtDenNgay.Value.Date)
                {
                    MessageBox.Show(
                        "Ngày bắt đầu không hợp lệ.");

                    return;
                }

                string sql = @"
                    SELECT
                        pn.MaPN,
                        ncc.TenNCC,
                        pn.NgayNhap,
                        pn.TongTien
                    FROM dbo.PhieuNhap pn
                    INNER JOIN dbo.NhaCungCap ncc
                        ON pn.MaNCC = ncc.MaNCC
                    WHERE
                    (
                        pn.MaPN LIKE @Tim
                        OR ncc.TenNCC LIKE @Tim
                    )
                    AND
                    (
                        @Loc = 0
                        OR
                        (
                            pn.NgayNhap >= @Tu
                            AND pn.NgayNhap < @Den
                        )
                    )
                    ORDER BY pn.NgayNhap DESC";

                DataTable dt = LayDuLieu(
                    sql,

                    P("@Tim",
                        "%" + txtTimKiem.Text.Trim()
                        + "%"),

                    P("@Loc", chkLocNgay.Checked),

                    P("@Tu", dtTuNgay.Value.Date),

                    P("@Den",
                        dtDenNgay.Value.Date.AddDays(1)));

                dgvPhieuNhap.DataSource = null;
                dgvPhieuNhap.Columns.Clear();

                dgvPhieuNhap.DataSource = dt;

                dgvPhieuNhap.Columns["MaPN"]
                    .HeaderText = "Mã phiếu nhập";

                dgvPhieuNhap.Columns["TenNCC"]
                    .HeaderText = "Nhà cung cấp";

                dgvPhieuNhap.Columns["NgayNhap"]
                    .HeaderText = "Ngày nhập";

                dgvPhieuNhap.Columns["TongTien"]
                    .HeaderText = "Tổng tiền (đ)";

                dgvPhieuNhap.Columns["NgayNhap"]
                    .DefaultCellStyle.Format =
                    "dd/MM/yyyy HH:mm";

                dgvPhieuNhap.Columns["TongTien"]
                    .DefaultCellStyle.Format = "N0";

                ThemCotNut(
                    dgvPhieuNhap,
                    "btnChiTiet",
                    "Chi tiết",
                    85,
                    mauXanh);

                ThemCotNut(
                    dgvPhieuNhap,
                    "btnIn",
                    "In phiếu",
                    80,
                    mauThem);

                decimal tong = 0;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["TongTien"] != DBNull.Value)
                    {
                        tong += Convert.ToDecimal(
                            row["TongTien"]);
                    }
                }

                lblSoPhieu.Text =
                    dt.Rows.Count.ToString("N0");

                lblTongTien.Text =
                    tong.ToString("N0") + " đ";
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // =========================================
        // 6. SỰ KIỆN TRÊN TỪNG PHIẾU NHẬP
        // =========================================


        private void DgvPhieuNhap_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            try
            {
                string tenCot =
                    dgvPhieuNhap.Columns[e.ColumnIndex].Name;

                string maPN = Convert.ToString(
                    dgvPhieuNhap.Rows[e.RowIndex]
                    .Cells["MaPN"].Value);

                if (string.IsNullOrWhiteSpace(maPN))
                    return;

                if (tenCot == "btnChiTiet")
                {
                    XemChiTietPhieuNhap(maPN);
                }
                else if (tenCot == "btnIn")
                {
                    InPhieuNhap(maPN);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xử lý phiếu nhập:\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // =========================================
        // 7. QUẢN LÝ NHÀ CUNG CẤP
        // =========================================

        private void MoQuanLyNhaCungCap()
        {
            using (Form f = TaoCuaSo(
                "Quản lý nhà cung cấp", 950, 550))
            {
                TableLayoutPanel layout =
                    TaoLayout(1, 3);

                layout.Padding = new Padding(15);

                layout.RowStyles.Add(
                    new RowStyle(
                        SizeType.Absolute, 55));

                layout.RowStyles.Add(
                    new RowStyle(
                        SizeType.Absolute, 55));

                layout.RowStyles.Add(
                    new RowStyle(
                        SizeType.Percent, 100));

                layout.Controls.Add(
                    TaoTieuDe(
                        "DANH SÁCH NHÀ CUNG CẤP"),
                    0, 0);

                FlowLayoutPanel top =
                    TaoThanhNut();

                TextBox txtTim = new TextBox();
                txtTim.Width = 270;

                Button btnTim = TaoNut(
                    "Tìm kiếm", mauXanh, 100);

                Button btnThem = TaoNut(
                    "+ Thêm nhà cung cấp",
                    mauThem, 180);

                top.Controls.Add(txtTim);
                top.Controls.Add(btnTim);
                top.Controls.Add(btnThem);

                layout.Controls.Add(top, 0, 1);

                DataGridView dgv = TaoGrid();

                layout.Controls.Add(dgv, 0, 2);

                Action taiDuLieu = () =>
                {
                    try
                    {
                        string sql = @"
                            SELECT
                                MaNCC,
                                TenNCC,
                                SDT,
                                DiaChi
                            FROM dbo.NhaCungCap
                            WHERE MaNCC LIKE @Tim
                               OR TenNCC LIKE @Tim
                               OR SDT LIKE @Tim
                            ORDER BY MaNCC";

                        dgv.DataSource = null;
                        dgv.Columns.Clear();

                        dgv.DataSource = LayDuLieu(
                            sql,
                            P("@Tim",
                              "%" + txtTim.Text.Trim()
                              + "%"));

                        dgv.Columns["MaNCC"]
                            .HeaderText = "Mã NCC";

                        dgv.Columns["TenNCC"]
                            .HeaderText =
                            "Tên nhà cung cấp";

                        dgv.Columns["SDT"]
                            .HeaderText =
                            "Số điện thoại";

                        dgv.Columns["DiaChi"]
                            .HeaderText = "Địa chỉ";

                        ThemCotNut(
                            dgv, "Sua",
                            "Sửa", 65, mauXanh);

                        ThemCotNut(
                            dgv, "Xoa",
                            "Xóa", 65, mauXoa);

                        ThemCotNut(
                            dgv, "LichSu",
                            "Lịch sử", 85, mauDam);
                    }
                    catch (Exception ex)
                    {
                        BaoLoi(ex);
                    }
                };

                btnTim.Click += (s, e) =>
                    taiDuLieu();

                btnThem.Click += (s, e) =>
                {
                    if (MoBieuMauNCC(null) != null)
                        taiDuLieu();
                };

                dgv.CellContentClick += (s, e) =>
                {
                    if (e.RowIndex < 0 ||
                        e.ColumnIndex < 0)
                        return;

                    string ma = Convert.ToString(
                        dgv.Rows[e.RowIndex]
                        .Cells["MaNCC"].Value);

                    string ten = Convert.ToString(
                        dgv.Rows[e.RowIndex]
                        .Cells["TenNCC"].Value);

                    string col =
                        dgv.Columns[e.ColumnIndex].Name;

                    if (col == "Sua")
                    {
                        if (MoBieuMauNCC(ma) != null)
                            taiDuLieu();
                    }
                    else if (col == "Xoa")
                    {
                        if (XoaNCC(ma, ten))
                            taiDuLieu();
                    }
                    else if (col == "LichSu")
                    {
                        XemLichSuNhap(ma, ten);
                    }
                };

                f.Controls.Add(layout);

                taiDuLieu();

                f.ShowDialog(this.FindForm());
            }

            LoadPhieuNhap();
        }

        // =========================================
        // 8. THÊM VÀ SỬA NHÀ CUNG CẤP
        // =========================================

        private string MoBieuMauNCC(string maCu)
        {
            bool isEdit = maCu != null;
            string ketQua = null;

            try
            {
                using (Form f = TaoCuaSo(
                    isEdit
                    ? "Sửa nhà cung cấp"
                    : "Thêm nhà cung cấp",
                    580, 360))
                {
                    TableLayoutPanel fields =
                        new TableLayoutPanel();

                    fields.Dock = DockStyle.Fill;
                    fields.Padding = new Padding(20);
                    fields.ColumnCount = 2;
                    fields.RowCount = 6;

                    fields.ColumnStyles.Add(
                        new ColumnStyle(
                            SizeType.Absolute, 155));

                    fields.ColumnStyles.Add(
                        new ColumnStyle(
                            SizeType.Percent, 100));

                    for (int i = 0; i < 5; i++)
                    {
                        fields.RowStyles.Add(
                            new RowStyle(
                                SizeType.Absolute, 45));
                    }

                    fields.RowStyles.Add(
                        new RowStyle(
                            SizeType.Percent, 100));

                    Label title = TaoTieuDe(
                        isEdit
                        ? "SỬA NHÀ CUNG CẤP"
                        : "THÊM NHÀ CUNG CẤP");

                    fields.Controls.Add(title, 0, 0);
                    fields.SetColumnSpan(title, 2);

                    TextBox txtMa = TaoTextBox();
                    TextBox txtTen = TaoTextBox();
                    TextBox txtSDT = TaoTextBox();
                    TextBox txtDiaChi = TaoTextBox();

                    fields.Controls.Add(
                        TaoNhan("Mã nhà cung cấp:"), 0, 1);

                    fields.Controls.Add(txtMa, 1, 1);

                    fields.Controls.Add(
                        TaoNhan("Tên nhà cung cấp:"), 0, 2);

                    fields.Controls.Add(txtTen, 1, 2);

                    fields.Controls.Add(
                        TaoNhan("Số điện thoại:"), 0, 3);

                    fields.Controls.Add(txtSDT, 1, 3);

                    fields.Controls.Add(
                        TaoNhan("Địa chỉ:"), 0, 4);

                    fields.Controls.Add(txtDiaChi, 1, 4);

                    if (isEdit)
                    {
                        DataTable dt = LayDuLieu(
                            @"SELECT MaNCC, TenNCC,
                                     SDT, DiaChi
                              FROM dbo.NhaCungCap
                              WHERE MaNCC = @Ma",
                            P("@Ma", maCu));

                        if (dt.Rows.Count == 0)
                            return null;

                        DataRow r = dt.Rows[0];

                        txtMa.Text =
                            r["MaNCC"].ToString();

                        txtMa.ReadOnly = true;

                        txtTen.Text =
                            r["TenNCC"].ToString();

                        txtSDT.Text =
                            r["SDT"].ToString();

                        txtDiaChi.Text =
                            r["DiaChi"].ToString();
                    }

                    FlowLayoutPanel buttons =
                        TaoThanhNut();

                    buttons.FlowDirection =
                        FlowDirection.RightToLeft;

                    Button btnLuu = TaoNut(
                        "Lưu", mauThem, 110);

                    Button btnHuy = TaoNut(
                        "Hủy", Color.Gray, 90);

                    btnHuy.Click += (s, e) =>
                        f.Close();

                    btnLuu.Click += (s, e) =>
                    {
                        if (string.IsNullOrWhiteSpace(
                                txtMa.Text)
                            ||
                            string.IsNullOrWhiteSpace(
                                txtTen.Text))
                        {
                            MessageBox.Show(
                                "Vui lòng nhập mã và tên nhà cung cấp.");

                            return;
                        }

                        try
                        {
                            string sql = isEdit
                            ? @"UPDATE dbo.NhaCungCap
                                SET TenNCC = @Ten,
                                    SDT = @SDT,
                                    DiaChi = @DiaChi
                                WHERE MaNCC = @Ma"

                            : @"INSERT INTO dbo.NhaCungCap
                                (MaNCC, TenNCC, SDT, DiaChi)
                                VALUES
                                (@Ma, @Ten, @SDT, @DiaChi)";

                            int kq = ThucThi(
                                sql,
                                P("@Ma", txtMa.Text.Trim()),
                                P("@Ten", txtTen.Text.Trim()),
                                P("@SDT", txtSDT.Text.Trim()),
                                P("@DiaChi", txtDiaChi.Text.Trim()));

                            if (kq == 0)
                            {
                                MessageBox.Show(
                                    "Không tìm thấy dữ liệu.");

                                return;
                            }

                            ketQua =
                                txtMa.Text.Trim();

                            MessageBox.Show(
                                "Lưu nhà cung cấp thành công!");

                            f.DialogResult = DialogResult.OK;
                            f.Close();
                        }
                        catch (Exception ex)
                        {
                            BaoLoi(ex);
                        }
                    };

                    buttons.Controls.Add(btnLuu);
                    buttons.Controls.Add(btnHuy);

                    fields.Controls.Add(buttons, 0, 5);
                    fields.SetColumnSpan(buttons, 2);

                    f.Controls.Add(fields);

                    f.AcceptButton = btnLuu;
                    f.CancelButton = btnHuy;

                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }

            return ketQua;
        }

        // =========================================
        // 9. XÓA NHÀ CUNG CẤP
        // =========================================

        private bool XoaNCC(string ma, string ten)
        {
            if (MessageBox.Show(
                "Bạn có muốn xóa nhà cung cấp:\n" + ten,
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)
                != DialogResult.Yes)
                return false;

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
                        string sql = @"
                            IF EXISTS
                            (
                                SELECT 1
                                FROM dbo.PhieuNhap
                                WHERE MaNCC = @Ma
                            )
                            SELECT -1;
                            ELSE
                            BEGIN
                                DELETE FROM dbo.NhaCungCap
                                WHERE MaNCC = @Ma;

                                SELECT @@ROWCOUNT;
                            END";

                        using (SqlCommand cmd =
                            new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add(P("@Ma", ma));

                            int kq = Convert.ToInt32(
                                cmd.ExecuteScalar());

                            tran.Commit();

                            if (kq == -1)
                            {
                                MessageBox.Show(
                                    "Nhà cung cấp đã phát sinh phiếu nhập.\nKhông thể xóa.");

                                return false;
                            }

                            if (kq == 0)
                                return false;
                        }
                    }
                }

                MessageBox.Show(
                    "Xóa nhà cung cấp thành công!");

                return true;
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
                return false;
            }
        }

        // =========================================
        // 10. LỊCH SỬ NHẬP THEO NHÀ CUNG CẤP
        // =========================================

        private void XemLichSuNhap(string ma, string ten)
        {
            try
            {
                using (Form f = TaoCuaSo(
                    "Lịch sử nhập - " + ten, 900, 500))
                {
                    DataGridView dgv = TaoGrid();

                    dgv.AutoGenerateColumns = true;

                    // Thêm bảng vào giao diện trước
                    f.Controls.Add(dgv);

                    // Định dạng sau khi tải dữ liệu hoàn tất
                    dgv.DataBindingComplete += (s, e) =>
                    {
                        if (dgv.Columns.Contains("Ngày nhập"))
                        {
                            dgv.Columns["Ngày nhập"]
                                .DefaultCellStyle.Format =
                                "dd/MM/yyyy HH:mm";
                        }

                        if (dgv.Columns.Contains("Tổng tiền"))
                        {
                            dgv.Columns["Tổng tiền"]
                                .DefaultCellStyle.Format = "N0";
                        }
                    };

                    // Lấy lịch sử nhập từ SQL Server
                    DataTable dt = LayDuLieu(
                        @"SELECT
                    MaPN AS [Mã phiếu nhập],
                    NgayNhap AS [Ngày nhập],
                    TongTien AS [Tổng tiền]
                  FROM dbo.PhieuNhap
                  WHERE MaNCC = @Ma
                  ORDER BY NgayNhap DESC",
                        P("@Ma", ma));

                    dgv.DataSource = dt;

                    // Thông báo nếu chưa có lịch sử
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show(
                            "Nhà cung cấp này chưa có lịch sử nhập thuốc.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }

                    f.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // =========================================
        // 11. LỚP CHI TIẾT THUỐC NHẬP
        // =========================================

        private class DongNhap
        {
            public string MaThuoc;
            public string TenThuoc;
            public string DonVi;
            public string SoLo;
            public DateTime HanSuDung;
            public int SoLuong;
            public decimal DonGia;

            public decimal ThanhTien
            {
                get
                {
                    return SoLuong * DonGia;
                }
            }
        }

        // =========================================
        // 12. LẬP PHIẾU NHẬP THUỐC
        // =========================================

        private void MoPhieuNhap()
        {
            try
            {
                using (Form f = TaoCuaSo(
                    "Lập phiếu nhập thuốc",
                    1100, 720))
                {
                    List<DongNhap> danhSach =
                        new List<DongNhap>();

                    TableLayoutPanel root =
                        TaoLayout(1, 6);

                    root.Padding = new Padding(15);

                    root.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 45));

                    root.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 120));

                    root.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 150));

                    root.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 50));

                    root.RowStyles.Add(
                        new RowStyle(
                            SizeType.Percent, 100));

                    root.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 65));

                    root.Controls.Add(
                        TaoTieuDe(
                            "LẬP PHIẾU NHẬP THUỐC"),
                        0, 0);

                    // THÔNG TIN PHIẾU NHẬP

                    TableLayoutPanel info =
                        TaoLayout(4, 2);

                    info.BackColor = Color.White;

                    TextBox txtMaPN = TaoTextBox();

                    txtMaPN.Text =
                        "PN" + Guid.NewGuid()
                        .ToString("N")
                        .Substring(0, 8)
                        .ToUpper();

                    DateTimePicker dtNgay =
                        new DateTimePicker();

                    dtNgay.Format =
                        DateTimePickerFormat.Custom;

                    dtNgay.CustomFormat =
                        "dd/MM/yyyy HH:mm";

                    dtNgay.Dock = DockStyle.Fill;

                    dtNgay.MaxDate = DateTime.Now;

                    ComboBox cboNCC = TaoComboBox();

                    Action loadNCC = () =>
                    {
                        cboNCC.DisplayMember = "TenNCC";
                        cboNCC.ValueMember = "MaNCC";

                        cboNCC.DataSource = LayDuLieu(
                            @"SELECT MaNCC, TenNCC
                              FROM dbo.NhaCungCap
                              ORDER BY TenNCC");

                        cboNCC.SelectedIndex = -1;
                    };

                    loadNCC();

                    Button btnThemNCC = TaoNut(
                        "+ Thêm NCC", mauThem, 130);

                    btnThemNCC.Click += (s, e) =>
                    {
                        string ma =
                            MoBieuMauNCC(null);

                        if (ma != null)
                        {
                            loadNCC();
                            cboNCC.SelectedValue = ma;
                        }
                    };

                    info.Controls.Add(
                        TaoNhan("Mã phiếu nhập:"), 0, 0);

                    info.Controls.Add(txtMaPN, 1, 0);

                    info.Controls.Add(
                        TaoNhan("Ngày nhập:"), 2, 0);

                    info.Controls.Add(dtNgay, 3, 0);

                    info.Controls.Add(
                        TaoNhan("Nhà cung cấp:"), 0, 1);

                    info.Controls.Add(cboNCC, 1, 1);
                    info.SetColumnSpan(cboNCC, 2);

                    info.Controls.Add(btnThemNCC, 3, 1);

                    root.Controls.Add(info, 0, 1);

                    // THÔNG TIN THUỐC CẦN NHẬP

                    TableLayoutPanel fields =
                        TaoLayout(4, 3);

                    fields.BackColor = Color.White;

                    ComboBox cboThuoc =
                        TaoComboBox();

                    DataTable dtThuoc = LayDuLieu(
                        @"SELECT
                              t.MaThuoc,
                              t.TenThuoc,
                              d.TenDVT
                          FROM dbo.Thuoc t
                          INNER JOIN dbo.DonViTinh d
                              ON t.MaDVT = d.MaDVT
                          WHERE t.TrangThai = 1
                          ORDER BY t.TenThuoc");

                    cboThuoc.DisplayMember = "TenThuoc";
                    cboThuoc.ValueMember = "MaThuoc";
                    cboThuoc.DataSource = dtThuoc;
                    cboThuoc.SelectedIndex = -1;

                    TextBox txtDVT = TaoTextBox();
                    txtDVT.ReadOnly = true;

                    TextBox txtSoLo = TaoTextBox();

                    DateTimePicker dtHSD =
                        new DateTimePicker();

                    dtHSD.Format =
                        DateTimePickerFormat.Custom;

                    dtHSD.CustomFormat = "dd/MM/yyyy";
                    dtHSD.Dock = DockStyle.Fill;
                    dtHSD.Value =
                        DateTime.Today.AddYears(1);

                    NumericUpDown numSL = TaoSo(
                        1, 100000000, 0);

                    NumericUpDown numGia = TaoSo(
                        0, 999999999999M, 2);

                    cboThuoc.SelectedIndexChanged +=
                        (s, e) =>
                        {
                            DataRowView row =
                                cboThuoc.SelectedItem
                                as DataRowView;

                            txtDVT.Text = row == null
                                ? ""
                                : row["TenDVT"].ToString();
                        };

                    fields.Controls.Add(
                        TaoNhan("Tên thuốc:"), 0, 0);

                    fields.Controls.Add(cboThuoc, 1, 0);

                    fields.Controls.Add(
                        TaoNhan("Đơn vị tính:"), 2, 0);

                    fields.Controls.Add(txtDVT, 3, 0);

                    fields.Controls.Add(
                        TaoNhan("Số lô:"), 0, 1);

                    fields.Controls.Add(txtSoLo, 1, 1);

                    fields.Controls.Add(
                        TaoNhan("Hạn sử dụng:"), 2, 1);

                    fields.Controls.Add(dtHSD, 3, 1);

                    fields.Controls.Add(
                        TaoNhan("Số lượng:"), 0, 2);

                    fields.Controls.Add(numSL, 1, 2);

                    fields.Controls.Add(
                        TaoNhan("Đơn giá nhập:"), 2, 2);

                    fields.Controls.Add(numGia, 3, 2);

                    root.Controls.Add(fields, 0, 2);

                    // NÚT THÊM THUỐC VÀO PHIẾU

                    FlowLayoutPanel tools =
                        TaoThanhNut();

                    Button btnThem = TaoNut(
                        "+ Thêm thuốc vào phiếu",
                        mauXanh, 220);

                    Button btnMoi = TaoNut(
                        "Xóa trắng", mauDam, 100);

                    tools.Controls.Add(btnThem);
                    tools.Controls.Add(btnMoi);

                    root.Controls.Add(tools, 0, 3);

                    // DANH SÁCH THUỐC TRONG PHIẾU

                    DataGridView dgv = TaoGrid();

                    root.Controls.Add(dgv, 0, 4);

                    // THANH TỔNG TIỀN

                    TableLayoutPanel footer =
                        TaoLayout(2, 1);

                    Label lblTong = new Label();

                    lblTong.Text = "Tổng tiền: 0 đ";

                    lblTong.Font = new Font(
                        "Segoe UI", 15,
                        FontStyle.Bold);

                    lblTong.ForeColor = mauThem;
                    lblTong.Dock = DockStyle.Fill;

                    FlowLayoutPanel buttons =
                        TaoThanhNut();

                    buttons.FlowDirection =
                        FlowDirection.RightToLeft;

                    Button btnLuu = TaoNut(
                        "Lưu phiếu nhập",
                        mauThem, 155);

                    Button btnHuy = TaoNut(
                        "Hủy", Color.Gray, 90);

                    buttons.Controls.Add(btnLuu);
                    buttons.Controls.Add(btnHuy);

                    footer.Controls.Add(lblTong, 0, 0);
                    footer.Controls.Add(buttons, 1, 0);

                    root.Controls.Add(footer, 0, 5);

                    int viTriSua = -1;

                    // HÀM CẬP NHẬT BẢNG TẠM THỜI

                    Action capNhatBang = () =>
                    {
                        DataTable dt = new DataTable();

                        dt.Columns.Add("MaThuoc");
                        dt.Columns.Add("TenThuoc");
                        dt.Columns.Add("DonVi");
                        dt.Columns.Add("SoLo");

                        dt.Columns.Add(
                            "HanSuDung", typeof(DateTime));

                        dt.Columns.Add(
                            "SoLuong", typeof(int));

                        dt.Columns.Add(
                            "DonGia", typeof(decimal));

                        dt.Columns.Add(
                            "ThanhTien", typeof(decimal));

                        decimal tong = 0;

                        foreach (DongNhap item in danhSach)
                        {
                            dt.Rows.Add(
                                item.MaThuoc,
                                item.TenThuoc,
                                item.DonVi,
                                item.SoLo,
                                item.HanSuDung,
                                item.SoLuong,
                                item.DonGia,
                                item.ThanhTien);

                            tong += item.ThanhTien;
                        }

                        dgv.DataSource = null;
                        dgv.Columns.Clear();

                        dgv.DataSource = dt;

                        dgv.Columns["MaThuoc"]
                            .HeaderText = "Mã thuốc";

                        dgv.Columns["TenThuoc"]
                            .HeaderText = "Tên thuốc";

                        dgv.Columns["DonVi"]
                            .HeaderText = "ĐVT";

                        dgv.Columns["SoLo"]
                            .HeaderText = "Số lô";

                        dgv.Columns["HanSuDung"]
                            .HeaderText = "Hạn sử dụng";

                        dgv.Columns["SoLuong"]
                            .HeaderText = "SL";

                        dgv.Columns["DonGia"]
                            .HeaderText = "Giá nhập";

                        dgv.Columns["ThanhTien"]
                            .HeaderText = "Thành tiền";

                        dgv.Columns["HanSuDung"]
                            .DefaultCellStyle.Format =
                            "dd/MM/yyyy";

                        dgv.Columns["DonGia"]
                            .DefaultCellStyle.Format =
                            "N0";

                        dgv.Columns["ThanhTien"]
                            .DefaultCellStyle.Format =
                            "N0";

                        foreach (DataGridViewColumn col
                            in dgv.Columns)
                        {
                            col.SortMode =
                                DataGridViewColumnSortMode
                                .NotSortable;
                        }

                        ThemCotNut(
                            dgv, "Sua",
                            "Sửa", 60, mauXanh);

                        ThemCotNut(
                            dgv, "Xoa",
                            "Xóa", 60, mauXoa);

                        lblTong.Text =
                            "Tổng tiền: "
                            + tong.ToString("N0")
                            + " đ";
                    };

                    Action xoaTrang = () =>
                    {
                        cboThuoc.SelectedIndex = -1;
                        txtDVT.Clear();
                        txtSoLo.Clear();
                        numSL.Value = 1;
                        numGia.Value = 0;
                        dtHSD.Value =
                            DateTime.Today.AddYears(1);

                        viTriSua = -1;

                        btnThem.Text =
                            "+ Thêm thuốc vào phiếu";
                    };

                    btnMoi.Click += (s, e) =>
                        xoaTrang();

                    // THÊM HOẶC SỬA DÒNG CHI TIẾT

                    btnThem.Click += (s, e) =>
                    {
                        if (cboThuoc.SelectedValue == null)
                        {
                            MessageBox.Show(
                                "Vui lòng chọn thuốc.");

                            return;
                        }

                        if (string.IsNullOrWhiteSpace(
                            txtSoLo.Text))
                        {
                            MessageBox.Show(
                                "Vui lòng nhập số lô.");

                            return;
                        }

                        if (numGia.Value <= 0)
                        {
                            MessageBox.Show(
                                "Đơn giá nhập phải lớn hơn 0.");

                            return;
                        }

                        if (dtHSD.Value.Date <=
                            DateTime.Today)
                        {
                            MessageBox.Show(
                                "Không được nhập thuốc đã hết hạn hoặc hết hạn hôm nay.");

                            return;
                        }

                        DongNhap item = new DongNhap();

                        item.MaThuoc =
                            cboThuoc.SelectedValue.ToString();

                        item.TenThuoc =
                            cboThuoc.Text;

                        item.DonVi =
                            txtDVT.Text;

                        item.SoLo =
                            txtSoLo.Text.Trim();

                        item.HanSuDung =
                            dtHSD.Value.Date;

                        item.SoLuong =
                            Convert.ToInt32(numSL.Value);

                        item.DonGia =
                            numGia.Value;

                        for (int i = 0;
                             i < danhSach.Count; i++)
                        {
                            if (i == viTriSua)
                                continue;

                            if (danhSach[i].MaThuoc ==
                                item.MaThuoc &&
                                string.Equals(
                                    danhSach[i].SoLo,
                                    item.SoLo,
                                    StringComparison.OrdinalIgnoreCase))
                            {
                                MessageBox.Show(
                                    "Thuốc và số lô này đã có trong phiếu.\nHãy sửa dòng hiện tại.");

                                return;
                            }
                        }

                        if (viTriSua >= 0)
                        {
                            danhSach[viTriSua] = item;
                        }
                        else
                        {
                            danhSach.Add(item);
                        }

                        capNhatBang();
                        xoaTrang();
                    };

                    // SỬA VÀ XÓA TỪNG DÒNG

                    dgv.CellContentClick += (s, e) =>
                    {
                        if (e.RowIndex < 0 ||
                            e.ColumnIndex < 0)
                            return;

                        if (e.RowIndex >= danhSach.Count)
                            return;

                        string col =
                            dgv.Columns[e.ColumnIndex].Name;

                        if (col == "Sua")
                        {
                            DongNhap item =
                                danhSach[e.RowIndex];

                            viTriSua = e.RowIndex;

                            cboThuoc.SelectedValue =
                                item.MaThuoc;

                            txtSoLo.Text =
                                item.SoLo;

                            dtHSD.Value =
                                item.HanSuDung;

                            numSL.Value =
                                item.SoLuong;

                            numGia.Value =
                                item.DonGia;

                            btnThem.Text =
                                "Cập nhật dòng thuốc";
                        }
                        else if (col == "Xoa")
                        {
                            danhSach.RemoveAt(
                                e.RowIndex);

                            capNhatBang();
                            xoaTrang();
                        }
                    };

                    btnHuy.Click += (s, e) =>
                        f.Close();

                    f.FormClosing += (s, e) =>
                    {
                        if (danhSach.Count > 0 &&
                            f.DialogResult != DialogResult.OK)
                        {
                            if (MessageBox.Show(
                                "Phiếu nhập chưa được lưu. Bạn có muốn thoát?",
                                "Xác nhận",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question)
                                != DialogResult.Yes)
                            {
                                e.Cancel = true;
                            }
                        }
                    };

                    // LƯU PHIẾU NHẬP

                    btnLuu.Click += (s, e) =>
                    {
                        if (string.IsNullOrWhiteSpace(
                            txtMaPN.Text))
                        {
                            MessageBox.Show(
                                "Vui lòng nhập mã phiếu.");

                            return;
                        }

                        if (cboNCC.SelectedValue == null)
                        {
                            MessageBox.Show(
                                "Vui lòng chọn nhà cung cấp.");

                            return;
                        }

                        if (danhSach.Count == 0)
                        {
                            MessageBox.Show(
                                "Phiếu nhập chưa có thuốc.");

                            return;
                        }

                        if (viTriSua >= 0)
                        {
                            MessageBox.Show(
                                "Vui lòng hoàn tất sửa dòng thuốc trước khi lưu.");

                            return;
                        }

                        if (MessageBox.Show(
                            "Bạn có chắc chắn muốn lưu phiếu và cập nhật tồn kho?",
                            "Xác nhận nhập thuốc",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question)
                            != DialogResult.Yes)
                            return;

                        if (LuuPhieuNhap(
                            txtMaPN.Text.Trim(),
                            cboNCC.SelectedValue.ToString(),
                            dtNgay.Value,
                            danhSach))
                        {
                            MessageBox.Show(
                                "Nhập thuốc thành công!\nTồn kho đã được cập nhật.");

                            f.DialogResult =
                                DialogResult.OK;

                            f.Close();
                        }
                    };

                    f.Controls.Add(root);

                    capNhatBang();

                    if (f.ShowDialog(this) ==
                        DialogResult.OK)
                    {
                        LoadPhieuNhap();
                    }
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // =========================================
        // 13. LƯU PHIẾU NHẬP VÀ CẬP NHẬT KHO
        // =========================================

        private bool LuuPhieuNhap(
            string maPN,
            string maNCC,
            DateTime ngayNhap,
            List<DongNhap> danhSach)
        {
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
                            decimal tongTien = 0;

                            foreach (DongNhap item in danhSach)
                            {
                                if (item.HanSuDung.Date <=
                                    DateTime.Today ||
                                    item.SoLuong <= 0 ||
                                    item.DonGia <= 0)
                                {
                                    throw new Exception(
                                        "Thông tin lô thuốc không hợp lệ.");
                                }

                                tongTien += item.ThanhTien;
                            }

                            // 1. LƯU PHIẾU NHẬP

                            ThucThiTran(
                                conn, tran,

                                @"INSERT INTO dbo.PhieuNhap
                                  (
                                      MaPN,
                                      MaNCC,
                                      NgayNhap,
                                      TongTien
                                  )
                                  VALUES
                                  (
                                      @MaPN,
                                      @MaNCC,
                                      @NgayNhap,
                                      @TongTien
                                  )",

                                P("@MaPN", maPN),
                                P("@MaNCC", maNCC),
                                P("@NgayNhap", ngayNhap),
                                P("@TongTien", tongTien));

                            foreach (DongNhap item
                                in danhSach)
                            {
                                string maLo = null;

                                // 2. KIỂM TRA THUỐC
                                // VẪN ĐANG KINH DOANH

                                using (SqlCommand cmd =
                                    new SqlCommand(
                                        @"SELECT COUNT(*)
                                          FROM dbo.Thuoc
                                          WHERE MaThuoc = @Ma
                                          AND TrangThai = 1",
                                        conn, tran))
                                {
                                    cmd.Parameters.Add(
                                        P("@Ma", item.MaThuoc));

                                    if (Convert.ToInt32(
                                        cmd.ExecuteScalar()) != 1)
                                    {
                                        throw new Exception(
                                            "Thuốc không còn được kinh doanh: "
                                            + item.TenThuoc);
                                    }
                                }

                                // 3. KIỂM TRA LÔ ĐÃ TỒN TẠI

                                using (SqlCommand cmd =
                                    new SqlCommand(
                                        @"SELECT MaLo, HanSuDung
                                          FROM dbo.LoThuoc
                                          WITH (UPDLOCK, HOLDLOCK)
                                          WHERE MaThuoc = @MaThuoc
                                            AND SoLo = @SoLo",
                                        conn, tran))
                                {
                                    cmd.Parameters.Add(
                                        P("@MaThuoc",
                                            item.MaThuoc));

                                    cmd.Parameters.Add(
                                        P("@SoLo",
                                            item.SoLo));

                                    using (SqlDataReader rd =
                                        cmd.ExecuteReader())
                                    {
                                        if (rd.Read())
                                        {
                                            maLo =
                                                rd["MaLo"]
                                                .ToString();

                                            DateTime hsd =
                                                Convert.ToDateTime(
                                                    rd["HanSuDung"]);

                                            if (hsd.Date !=
                                                item.HanSuDung.Date)
                                            {
                                                throw new Exception(
                                                    "Số lô "
                                                    + item.SoLo
                                                    + " đã tồn tại nhưng có hạn sử dụng khác.");
                                            }

                                            if (rd.Read())
                                            {
                                                throw new Exception(
                                                    "Có nhiều lô trùng số lô. Vui lòng kiểm tra dữ liệu kho.");
                                            }
                                        }
                                    }
                                }

                                // 4. TẠO LÔ HOẶC CỘNG TỒN

                                if (maLo == null)
                                {
                                    maLo =
                                        "LO"
                                        + Guid.NewGuid()
                                        .ToString("N")
                                        .Substring(0, 8)
                                        .ToUpper();

                                    ThucThiTran(
                                        conn, tran,

                                        @"INSERT INTO dbo.LoThuoc
                                          (
                                              MaLo,
                                              MaThuoc,
                                              SoLo,
                                              HanSuDung,
                                              SoLuongTon
                                          )
                                          VALUES
                                          (
                                              @MaLo,
                                              @MaThuoc,
                                              @SoLo,
                                              @HSD,
                                              @SL
                                          )",

                                        P("@MaLo", maLo),

                                        P("@MaThuoc",
                                            item.MaThuoc),

                                        P("@SoLo",
                                            item.SoLo),

                                        P("@HSD",
                                            item.HanSuDung),

                                        P("@SL",
                                            item.SoLuong));
                                }
                                else
                                {
                                    ThucThiTran(
                                        conn, tran,

                                        @"UPDATE dbo.LoThuoc
                                          SET SoLuongTon =
                                              SoLuongTon + @SL
                                          WHERE MaLo = @MaLo",

                                        P("@SL",
                                            item.SoLuong),

                                        P("@MaLo", maLo));
                                }

                                // 5. LƯU CHI TIẾT PHIẾU NHẬP

                                ThucThiTran(
                                    conn, tran,

                                    @"INSERT INTO
                                      dbo.ChiTietPhieuNhap
                                      (
                                          MaPN,
                                          MaLo,
                                          SoLuong,
                                          DonGiaNhap
                                      )
                                      VALUES
                                      (
                                          @MaPN,
                                          @MaLo,
                                          @SL,
                                          @Gia
                                      )",

                                    P("@MaPN", maPN),

                                    P("@MaLo", maLo),

                                    P("@SL",
                                        item.SoLuong),

                                    P("@Gia",
                                        item.DonGia));
                            }

                            // HOÀN TẤT GIAO DỊCH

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
                    "Không thể lưu phiếu nhập.\n"
                    + "Dữ liệu chưa được cập nhật.\n\n"
                    + ex.Message,
                    "Lỗi nhập thuốc",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // =========================================
        // 14. LẤY THÔNG TIN CHI TIẾT PHIẾU
        // =========================================

        private DataTable LayThongTinPhieu(
            string maPN)
        {
            return LayDuLieu(
                @"SELECT
                      pn.MaPN,
                      pn.NgayNhap,
                      pn.TongTien,
                      ncc.TenNCC,
                      ncc.SDT,
                      ncc.DiaChi
                  FROM dbo.PhieuNhap pn
                  INNER JOIN dbo.NhaCungCap ncc
                      ON pn.MaNCC = ncc.MaNCC
                  WHERE pn.MaPN = @Ma",
                P("@Ma", maPN));
        }

        private DataTable LayChiTietPhieu(
            string maPN)
        {
            return LayDuLieu(
                @"SELECT
                      t.TenThuoc AS [Tên thuốc],
                      d.TenDVT AS [ĐVT],
                      lt.SoLo AS [Số lô],
                      lt.HanSuDung AS [Hạn sử dụng],
                      ct.SoLuong AS [Số lượng],
                      ct.DonGiaNhap AS [Đơn giá],
                      ct.SoLuong * ct.DonGiaNhap
                          AS [Thành tiền]
                  FROM dbo.ChiTietPhieuNhap ct

                  INNER JOIN dbo.LoThuoc lt
                      ON ct.MaLo = lt.MaLo

                  INNER JOIN dbo.Thuoc t
                      ON lt.MaThuoc = t.MaThuoc

                  INNER JOIN dbo.DonViTinh d
                      ON t.MaDVT = d.MaDVT

                  WHERE ct.MaPN = @Ma",
                P("@Ma", maPN));
        }

        // =========================================
        // 15. XEM CHI TIẾT PHIẾU NHẬP
        // =========================================

        private void XemChiTietPhieuNhap(
            string maPN)
        {
            try
            {
                DataTable info =
                    LayThongTinPhieu(maPN);

                if (info.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy phiếu nhập.");

                    return;
                }

                DataRow r = info.Rows[0];

                using (Form f = TaoCuaSo(
                    "Chi tiết phiếu nhập",
                    1000, 550))
                {
                    TableLayoutPanel layout =
                        TaoLayout(1, 4);

                    layout.Padding = new Padding(15);

                    layout.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 50));

                    layout.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 100));

                    layout.RowStyles.Add(
                        new RowStyle(
                            SizeType.Percent, 100));

                    layout.RowStyles.Add(
                        new RowStyle(
                            SizeType.Absolute, 55));

                    layout.Controls.Add(
                        TaoTieuDe(
                            "CHI TIẾT PHIẾU NHẬP"),
                        0, 0);

                    Label lbl = new Label();

                    lbl.Dock = DockStyle.Fill;

                    lbl.Text =
                        "Mã phiếu: " + maPN
                        + "\nNhà cung cấp: "
                        + r["TenNCC"]
                        + "\nNgày nhập: "
                        + Convert.ToDateTime(
                            r["NgayNhap"])
                            .ToString(
                                "dd/MM/yyyy HH:mm");

                    lbl.Font = new Font(
                        "Segoe UI", 11);

                    layout.Controls.Add(lbl, 0, 1);


                    DataGridView dgv = TaoGrid();

                    dgv.AutoGenerateColumns = true;

                    // Thêm bảng vào giao diện trước
                    layout.Controls.Add(dgv, 0, 2);

                    // Định dạng cột sau khi liên kết dữ liệu hoàn tất
                    dgv.DataBindingComplete += (senderGrid, args) =>
                    {
                        if (dgv.Columns.Contains("Hạn sử dụng"))
                        {
                            dgv.Columns["Hạn sử dụng"]
                                .DefaultCellStyle.Format = "dd/MM/yyyy";
                        }

                        if (dgv.Columns.Contains("Đơn giá"))
                        {
                            dgv.Columns["Đơn giá"]
                                .DefaultCellStyle.Format = "N0";
                        }

                        if (dgv.Columns.Contains("Thành tiền"))
                        {
                            dgv.Columns["Thành tiền"]
                                .DefaultCellStyle.Format = "N0";
                        }
                    };

                    // Tải dữ liệu từ SQL Server
                    dgv.DataSource = LayChiTietPhieu(maPN);


                    FlowLayoutPanel footer =
                        TaoThanhNut();

                    Label tong = TaoNhan(
                        "TỔNG TIỀN: "
                        + Convert.ToDecimal(
                            r["TongTien"])
                            .ToString("N0")
                        + " đ");

                    tong.ForeColor = mauThem;

                    Button btnIn = TaoNut(
                        "In phiếu", mauXanh, 100);

                    btnIn.Click += (s, e) =>
                        InPhieuNhap(maPN);

                    Button btnDong = TaoNut(
                        "Đóng", mauDam, 90);

                    btnDong.Click += (s, e) =>
                        f.Close();

                    footer.Controls.Add(tong);
                    footer.Controls.Add(btnIn);
                    footer.Controls.Add(btnDong);

                    layout.Controls.Add(
                        footer, 0, 3);

                    f.Controls.Add(layout);

                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // =========================================
        // 16. IN PHIẾU NHẬP
        // =========================================

        private void InPhieuNhap(string maPN)
        {
            try
            {
                DataTable info =
                    LayThongTinPhieu(maPN);

                DataTable chiTiet =
                    LayChiTietPhieu(maPN);

                if (info.Rows.Count == 0)
                    return;

                DataRow r = info.Rows[0];

                List<string> lines =
                    new List<string>();

                lines.Add("NHÀ THUỐC");
                lines.Add("PHIẾU NHẬP THUỐC");
                lines.Add("");

                lines.Add(
                    "Mã phiếu: " + maPN);

                lines.Add(
                    "Nhà cung cấp: "
                    + r["TenNCC"]);

                lines.Add(
                    "Địa chỉ: " + r["DiaChi"]);

                lines.Add(
                    "Điện thoại: " + r["SDT"]);

                lines.Add(
                    "Ngày nhập: "
                    + Convert.ToDateTime(
                        r["NgayNhap"])
                        .ToString(
                            "dd/MM/yyyy HH:mm"));

                lines.Add(
                    "----------------------------------------");

                int stt = 1;

                foreach (DataRow item in chiTiet.Rows)
                {
                    lines.Add(
                        stt + ". " + item["Tên thuốc"]);

                    lines.Add(
                        "   ĐVT: " + item["ĐVT"]
                        + " | Số lô: "
                        + item["Số lô"]);

                    lines.Add(
                        "   HSD: "
                        + Convert.ToDateTime(
                            item["Hạn sử dụng"])
                            .ToString("dd/MM/yyyy"));

                    lines.Add(
                        "   SL: " + item["Số lượng"]
                        + " | Đơn giá: "
                        + Convert.ToDecimal(
                            item["Đơn giá"])
                            .ToString("N0")
                        + " đ");

                    lines.Add(
                        "   Thành tiền: "
                        + Convert.ToDecimal(
                            item["Thành tiền"])
                            .ToString("N0")
                        + " đ");

                    lines.Add("");

                    stt++;
                }

                lines.Add(
                    "----------------------------------------");

                lines.Add(
                    "TỔNG TIỀN: "
                    + Convert.ToDecimal(
                        r["TongTien"])
                        .ToString("N0")
                    + " đ");

                lines.Add("");
                lines.Add("Người lập phiếu");
                lines.Add("(Ký và ghi rõ họ tên)");

                int index = 0;

                using (PrintDocument doc =
                    new PrintDocument())

                using (Font font =
                    new Font("Arial", 11))

                using (PrintPreviewDialog preview =
                    new PrintPreviewDialog())
                {
                    doc.DocumentName =
                        "PhieuNhap_" + maPN;

                    doc.BeginPrint += (s, e) =>
                        index = 0;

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

                            float lineHeight =
                                Math.Max(
                                    font.GetHeight(e.Graphics),
                                    size.Height) + 5;

                            if (y + lineHeight >
                                e.MarginBounds.Bottom)
                                break;

                            RectangleF area =
                                new RectangleF(
                                    e.MarginBounds.Left,
                                    y,
                                    e.MarginBounds.Width,
                                    lineHeight);

                            e.Graphics.DrawString(
                                lines[index],
                                font,
                                Brushes.Black,
                                area);

                            y += lineHeight;

                            index++;
                        }

                        e.HasMorePages =
                            index < lines.Count;
                    };

                    preview.Document = doc;

                    preview.Width = 950;
                    preview.Height = 700;

                    preview.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }
    }
}
