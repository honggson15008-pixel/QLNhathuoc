
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLNhathuoc
{
    public class FormDanhMucThuoc : Form
    {
        // 1. KẾT NỐI SQL SERVER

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

        private DataGridView dgvThuoc;
        private TextBox txtTimKiem;
        private Label lblTongSo;

        // 2. CONSTRUCTOR

        public FormDanhMucThuoc()
        {
            KhoiTaoGiaoDien();

            Load += (s, e) => LoadDanhSachThuoc();
        }

        // 3. GIAO DIỆN CHÍNH

        private void KhoiTaoGiaoDien()
        {
            Text = "Quản lý danh mục thuốc";
            BackColor = mauNen;
            Font = new Font("Segoe UI", 10);

            TableLayoutPanel layout =
                new TableLayoutPanel();

            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(15);
            layout.ColumnCount = 1;
            layout.RowCount = 5;

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

            Controls.Add(layout);

            // TIÊU ĐỀ

            Label title = new Label();

            title.Text = "DANH SÁCH THUỐC";
            title.Font = new Font(
                "Segoe UI", 22, FontStyle.Bold);

            title.ForeColor = mauDam;
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleLeft;

            layout.Controls.Add(title, 0, 0);

            // THANH CÔNG CỤ

            FlowLayoutPanel tools =
                new FlowLayoutPanel();

            tools.Dock = DockStyle.Fill;
            tools.WrapContents = false;
            tools.AutoScroll = true;
            tools.BackColor = Color.White;

            Button btnThemThuoc =
                TaoNut("+ Thêm thuốc", mauThem, 135);

            Button btnLoaiThuoc =
                TaoNut("Quản lý loại thuốc", mauXanh, 170);

            Button btnDonViTinh =
                TaoNut("Quản lý đơn vị tính", mauXanh, 170);

            Button btnLamMoi =
                TaoNut("Làm mới", mauDam, 100);

            btnThemThuoc.Click += (s, e) =>
                MoBieuMauThuoc(null);

            btnLoaiThuoc.Click += (s, e) =>
                MoQuanLyDanhMuc(true);

            btnDonViTinh.Click += (s, e) =>
                MoQuanLyDanhMuc(false);

            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                LoadDanhSachThuoc();
            };

            tools.Controls.Add(btnThemThuoc);
            tools.Controls.Add(btnLoaiThuoc);
            tools.Controls.Add(btnDonViTinh);
            tools.Controls.Add(btnLamMoi);

            layout.Controls.Add(tools, 0, 1);

            // TÌM KIẾM

            TableLayoutPanel search =
                new TableLayoutPanel();

            search.Dock = DockStyle.Fill;
            search.ColumnCount = 2;
            search.RowCount = 1;
            search.BackColor = Color.White;

            search.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            search.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 120));

            txtTimKiem = new TextBox();

            txtTimKiem.Font = new Font("Segoe UI", 11);
            txtTimKiem.Dock = DockStyle.Fill;
            txtTimKiem.Margin = new Padding(8, 10, 8, 8);

            Button btnTim =
                TaoNut("Tìm kiếm", mauXanh, 105);

            btnTim.Dock = DockStyle.Fill;

            btnTim.Click += (s, e) =>
                LoadDanhSachThuoc();

            txtTimKiem.TextChanged += (s, e) =>
                LoadDanhSachThuoc();

            search.Controls.Add(txtTimKiem, 0, 0);
            search.Controls.Add(btnTim, 1, 0);

            layout.Controls.Add(search, 0, 2);

            // BẢNG DANH SÁCH THUỐC

            dgvThuoc = TaoDataGridView();

            dgvThuoc.CellContentClick +=
                DgvThuoc_CellContentClick;

            layout.Controls.Add(dgvThuoc, 0, 3);

            // TỔNG SỐ THUỐC

            lblTongSo = new Label();

            lblTongSo.Text = "Tổng số thuốc: --";
            lblTongSo.ForeColor = mauDam;
            lblTongSo.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold);

            lblTongSo.Dock = DockStyle.Fill;
            lblTongSo.TextAlign =
                ContentAlignment.MiddleLeft;

            layout.Controls.Add(lblTongSo, 0, 4);
        }

        // 4. TẠO NÚT

        private Button TaoNut(
            string text,
            Color color,
            int width)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Width = width;
            btn.Height = 38;
            btn.Margin = new Padding(5, 7, 5, 5);

            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;

            btn.Cursor = Cursors.Hand;

            return btn;
        }

        // 5. TẠO BẢNG DỮ LIỆU

        private DataGridView TaoDataGridView()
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
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgv.ColumnHeadersDefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgv.ColumnHeadersHeight = 45;
            dgv.RowTemplate.Height = 42;

            dgv.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 245);

            dgv.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(246, 249, 252);

            dgv.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgv.GridColor =
                Color.FromArgb(225, 230, 235);

            return dgv;
        }

        // 6. THÊM NÚT SỬA VÀ XÓA VÀO TỪNG DÒNG

        private void ThemCotThaoTac(DataGridView dgv)
        {
            if (!dgv.Columns.Contains("btnSua"))
            {
                DataGridViewButtonColumn sua =
                    new DataGridViewButtonColumn();

                sua.Name = "btnSua";
                sua.HeaderText = "Sửa";
                sua.Text = "Sửa";
                sua.UseColumnTextForButtonValue = true;
                sua.FlatStyle = FlatStyle.Flat;

                sua.DefaultCellStyle.BackColor =
                    mauXanh;

                sua.DefaultCellStyle.ForeColor =
                    Color.White;

                sua.DefaultCellStyle.SelectionBackColor =
                    mauXanh;

                sua.DefaultCellStyle.SelectionForeColor =
                    Color.White;

                sua.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;

                sua.Width = 65;

                dgv.Columns.Add(sua);
            }

            if (!dgv.Columns.Contains("btnXoa"))
            {
                DataGridViewButtonColumn xoa =
                    new DataGridViewButtonColumn();

                xoa.Name = "btnXoa";
                xoa.HeaderText = "Xóa";
                xoa.Text = "Xóa";
                xoa.UseColumnTextForButtonValue = true;
                xoa.FlatStyle = FlatStyle.Flat;

                xoa.DefaultCellStyle.BackColor =
                    mauXoa;

                xoa.DefaultCellStyle.ForeColor =
                    Color.White;

                xoa.DefaultCellStyle.SelectionBackColor =
                    mauXoa;

                xoa.DefaultCellStyle.SelectionForeColor =
                    Color.White;

                xoa.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;

                xoa.Width = 65;

                dgv.Columns.Add(xoa);
            }

            dgv.Columns["btnSua"].DisplayIndex =
                dgv.Columns.Count - 2;

            dgv.Columns["btnXoa"].DisplayIndex =
                dgv.Columns.Count - 1;
        }

        // 7. HÀM KẾT NỐI SQL SERVER

        private DataTable LayDuLieu(
            string sql,
            params SqlParameter[] parameters)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            using (SqlCommand cmd =
                new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter =
                new SqlDataAdapter(cmd))
            {
                if (parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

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
                if (parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();

                return cmd.ExecuteNonQuery();
            }
        }

        // 8. HIỂN THỊ DANH SÁCH THUỐC
        // JOIN 3 BẢNG THÀNH 1 BẢNG DUY NHẤT

        private void LoadDanhSachThuoc()
        {
            try
            {
                string sql = @"
                    SELECT
                        t.MaThuoc,
                        t.TenThuoc,
                        l.TenLoai,
                        d.TenDVT,
                        t.GiaBan,

                        CASE WHEN t.KeDon = 1
                             THEN N'Kê đơn'
                             ELSE N'Không kê đơn'
                        END AS PhanLoai,

                        CASE WHEN t.TrangThai = 1
                             THEN N'Đang kinh doanh'
                             ELSE N'Ngừng kinh doanh'
                        END AS TrangThai

                    FROM dbo.Thuoc t

                    INNER JOIN dbo.LoaiThuoc l
                        ON t.MaLoai = l.MaLoai

                    INNER JOIN dbo.DonViTinh d
                        ON t.MaDVT = d.MaDVT

                    WHERE t.MaThuoc LIKE @Tim
                       OR t.TenThuoc LIKE @Tim
                       OR l.TenLoai LIKE @Tim
                       OR d.TenDVT LIKE @Tim

                    ORDER BY t.MaThuoc";

                DataTable dt = LayDuLieu(
                    sql,
                    new SqlParameter(
                        "@Tim",
                        "%" + txtTimKiem.Text.Trim() + "%"));

                dgvThuoc.Columns.Clear();
                dgvThuoc.DataSource = null;
                dgvThuoc.DataSource = dt;

                dgvThuoc.Columns["MaThuoc"].HeaderText =
                    "Mã thuốc";

                dgvThuoc.Columns["TenThuoc"].HeaderText =
                    "Tên thuốc";

                dgvThuoc.Columns["TenLoai"].HeaderText =
                    "Loại thuốc";

                dgvThuoc.Columns["TenDVT"].HeaderText =
                    "ĐVT";

                dgvThuoc.Columns["GiaBan"].HeaderText =
                    "Giá bán (đ)";

                dgvThuoc.Columns["PhanLoai"].HeaderText =
                    "Phân loại";

                dgvThuoc.Columns["TrangThai"].HeaderText =
                    "Trạng thái";

                dgvThuoc.Columns["GiaBan"]
                    .DefaultCellStyle.Format = "N0";

                dgvThuoc.Columns["GiaBan"]
                    .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvThuoc.Columns["TenThuoc"].FillWeight = 160;
                dgvThuoc.Columns["MaThuoc"].FillWeight = 85;
                dgvThuoc.Columns["TenDVT"].FillWeight = 70;

                ThemCotThaoTac(dgvThuoc);

                foreach (DataGridViewRow row in dgvThuoc.Rows)
                {
                    string trangThai = Convert.ToString(
                        row.Cells["TrangThai"].Value);

                    row.Cells["TrangThai"]
                        .Style.ForeColor =
                        trangThai == "Đang kinh doanh"
                        ? mauThem
                        : mauXoa;
                }

                lblTongSo.Text =
                    "Số thuốc hiển thị: " +
                    dt.Rows.Count.ToString("N0");
            }
            catch (Exception ex)
            {
                lblTongSo.Text = "Không tải được dữ liệu.";

                MessageBox.Show(
                    "Lỗi tải danh sách thuốc:\n" + ex.Message,
                    "Lỗi SQL Server",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // 9. NHẤN SỬA HOẶC XÓA TRÊN TỪNG DÒNG

        private void DgvThuoc_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string maThuoc = Convert.ToString(
                dgvThuoc.Rows[e.RowIndex]
                .Cells["MaThuoc"].Value);

            string tenThuoc = Convert.ToString(
                dgvThuoc.Rows[e.RowIndex]
                .Cells["TenThuoc"].Value);

            string cot =
                dgvThuoc.Columns[e.ColumnIndex].Name;

            if (cot == "btnSua")
            {
                MoBieuMauThuoc(maThuoc);
            }
            else if (cot == "btnXoa")
            {
                XoaThuoc(maThuoc, tenThuoc);
            }
        }

        // 10. TẠO CỬA SỔ BIỂU MẪU

        private Form TaoCuaSo(
            string title,
            int width,
            int height)
        {
            Form f = new Form();

            f.Text = title;
            f.ClientSize = new Size(width, height);
            f.StartPosition = FormStartPosition.CenterParent;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;

            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ShowInTaskbar = false;

            f.BackColor = Color.White;
            f.Font = new Font("Segoe UI", 10);

            return f;
        }

        private Label TaoNhan(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = mauDam,
                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold)
            };
        }

        private TextBox TaoOText()
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 8, 5, 5),
                Font = new Font("Segoe UI", 10)
            };
        }

        private ComboBox TaoCombo()
        {
            return new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle =
                    ComboBoxStyle.DropDownList,
                Margin = new Padding(5, 8, 5, 5)
            };
        }

        // 11. BIỂU MẪU THÊM VÀ SỬA THUỐC

        private void MoBieuMauThuoc(string maThuoc)
        {
            bool isEdit = maThuoc != null;

            try
            {
                using (Form f = TaoCuaSo(
                    isEdit ? "Sửa thông tin thuốc"
                           : "Thêm thuốc mới",
                    620, 520))
                {
                    TableLayoutPanel fields =
                        new TableLayoutPanel();

                    fields.Dock = DockStyle.Fill;
                    fields.Padding = new Padding(20);
                    fields.ColumnCount = 2;
                    fields.RowCount = 9;

                    fields.ColumnStyles.Add(
                        new ColumnStyle(
                            SizeType.Absolute, 150));

                    fields.ColumnStyles.Add(
                        new ColumnStyle(
                            SizeType.Percent, 100));

                    fields.RowStyles.Add(
                        new RowStyle(SizeType.Absolute, 55));

                    for (int i = 0; i < 7; i++)
                    {
                        fields.RowStyles.Add(
                            new RowStyle(
                                SizeType.Absolute, 48));
                    }

                    fields.RowStyles.Add(
                        new RowStyle(SizeType.Percent, 100));

                    // TIÊU ĐỀ

                    Label title = new Label();

                    title.Text = isEdit
                        ? "SỬA THÔNG TIN THUỐC"
                        : "THÊM THUỐC MỚI";

                    title.Font = new Font(
                        "Segoe UI", 18, FontStyle.Bold);

                    title.ForeColor = mauDam;
                    title.Dock = DockStyle.Fill;
                    title.TextAlign =
                        ContentAlignment.MiddleLeft;

                    fields.Controls.Add(title, 0, 0);
                    fields.SetColumnSpan(title, 2);

                    // CÁC TRƯỜNG NHẬP LIỆU

                    TextBox txtMa = TaoOText();
                    TextBox txtTen = TaoOText();

                    ComboBox cboLoai = TaoCombo();
                    ComboBox cboDVT = TaoCombo();

                    NumericUpDown numGia =
                        new NumericUpDown();

                    numGia.Dock = DockStyle.Fill;
                    numGia.Margin =
                        new Padding(5, 8, 5, 5);

                    numGia.Minimum = 0;
                    numGia.Maximum =
                        9999999999999999M;

                    numGia.DecimalPlaces = 2;
                    numGia.ThousandsSeparator = true;

                    ComboBox cboKeDon = TaoCombo();

                    cboKeDon.Items.Add("Không kê đơn");
                    cboKeDon.Items.Add("Kê đơn");
                    cboKeDon.SelectedIndex = 0;

                    ComboBox cboTrangThai = TaoCombo();

                    cboTrangThai.Items.Add(
                        "Đang kinh doanh");

                    cboTrangThai.Items.Add(
                        "Ngừng kinh doanh");

                    cboTrangThai.SelectedIndex = 0;

                    LoadComboDanhMuc(cboLoai, true);
                    LoadComboDanhMuc(cboDVT, false);

                    // MÃ THUỐC

                    fields.Controls.Add(
                        TaoNhan("Mã thuốc:"), 0, 1);

                    fields.Controls.Add(txtMa, 1, 1);

                    // TÊN THUỐC

                    fields.Controls.Add(
                        TaoNhan("Tên thuốc:"), 0, 2);

                    fields.Controls.Add(txtTen, 1, 2);

                    // LOẠI THUỐC VÀ NÚT THÊM NHANH

                    Button btnThemLoai =
                        TaoNut("+ Thêm", mauThem, 80);

                    btnThemLoai.Click += (s, e) =>
                    {
                        string maMoi =
                            MoBieuMauDanhMuc(true, null);

                        if (maMoi != null)
                        {
                            LoadComboDanhMuc(cboLoai, true);
                            cboLoai.SelectedValue = maMoi;
                        }
                    };

                    fields.Controls.Add(
                        TaoNhan("Loại thuốc:"), 0, 3);

                    fields.Controls.Add(
                        TaoHangCombo(cboLoai, btnThemLoai),
                        1, 3);

                    // ĐƠN VỊ TÍNH VÀ NÚT THÊM NHANH

                    Button btnThemDVT =
                        TaoNut("+ Thêm", mauThem, 80);

                    btnThemDVT.Click += (s, e) =>
                    {
                        string maMoi =
                            MoBieuMauDanhMuc(false, null);

                        if (maMoi != null)
                        {
                            LoadComboDanhMuc(cboDVT, false);
                            cboDVT.SelectedValue = maMoi;
                        }
                    };

                    fields.Controls.Add(
                        TaoNhan("Đơn vị tính:"), 0, 4);

                    fields.Controls.Add(
                        TaoHangCombo(cboDVT, btnThemDVT),
                        1, 4);

                    // GIÁ BÁN

                    fields.Controls.Add(
                        TaoNhan("Giá bán (đ):"), 0, 5);

                    fields.Controls.Add(numGia, 1, 5);

                    // PHÂN LOẠI KÊ ĐƠN

                    fields.Controls.Add(
                        TaoNhan("Phân loại:"), 0, 6);

                    fields.Controls.Add(cboKeDon, 1, 6);

                    // TRẠNG THÁI

                    fields.Controls.Add(
                        TaoNhan("Trạng thái:"), 0, 7);

                    fields.Controls.Add(cboTrangThai, 1, 7);

                    // NẾU SỬA, TẢI DỮ LIỆU CŨ

                    if (isEdit)
                    {
                        DataTable dt = LayDuLieu(
                            @"SELECT MaThuoc, TenThuoc,
                                     MaLoai, MaDVT,
                                     GiaBan, KeDon, TrangThai
                              FROM dbo.Thuoc
                              WHERE MaThuoc = @Ma",
                            new SqlParameter("@Ma", maThuoc));

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy thuốc.");

                            return;
                        }

                        DataRow r = dt.Rows[0];

                        txtMa.Text =
                            r["MaThuoc"].ToString();

                        txtMa.ReadOnly = true;

                        txtTen.Text =
                            r["TenThuoc"].ToString();

                        cboLoai.SelectedValue =
                            r["MaLoai"];

                        cboDVT.SelectedValue =
                            r["MaDVT"];

                        numGia.Value =
                            Convert.ToDecimal(r["GiaBan"]);

                        cboKeDon.SelectedIndex =
                            Convert.ToBoolean(r["KeDon"])
                            ? 1 : 0;

                        cboTrangThai.SelectedIndex =
                            Convert.ToBoolean(r["TrangThai"])
                            ? 0 : 1;
                    }

                    // NÚT LƯU VÀ HỦY

                    FlowLayoutPanel buttons =
                        new FlowLayoutPanel();

                    buttons.Dock = DockStyle.Fill;
                    buttons.FlowDirection =
                        FlowDirection.RightToLeft;

                    Button btnLuu =
                        TaoNut("Lưu thuốc", mauThem, 125);

                    Button btnHuy =
                        TaoNut("Hủy", Color.Gray, 90);

                    btnHuy.Click += (s, e) =>
                    {
                        f.DialogResult = DialogResult.Cancel;
                        f.Close();
                    };

                    btnLuu.Click += (s, e) =>
                    {
                        if (string.IsNullOrWhiteSpace(txtMa.Text)
                            || string.IsNullOrWhiteSpace(txtTen.Text))
                        {
                            MessageBox.Show(
                                "Vui lòng nhập mã và tên thuốc.");

                            return;
                        }

                        if (cboLoai.SelectedValue == null
                            || cboDVT.SelectedValue == null)
                        {
                            MessageBox.Show(
                                "Vui lòng chọn loại thuốc và đơn vị tính.");

                            return;
                        }

                        if (numGia.Value <= 0)
                        {
                            MessageBox.Show(
                                "Giá bán phải lớn hơn 0.");

                            return;
                        }

                        try
                        {
                            string sql;

                            if (isEdit)
                            {
                                sql = @"
                                    UPDATE dbo.Thuoc SET
                                        TenThuoc = @Ten,
                                        MaLoai = @Loai,
                                        MaDVT = @DVT,
                                        GiaBan = @Gia,
                                        KeDon = @KeDon,
                                        TrangThai = @TrangThai
                                    WHERE MaThuoc = @Ma";
                            }
                            else
                            {
                                sql = @"
                                    INSERT INTO dbo.Thuoc
                                    (
                                        MaThuoc,
                                        TenThuoc,
                                        MaLoai,
                                        MaDVT,
                                        GiaBan,
                                        KeDon,
                                        TrangThai
                                    )
                                    VALUES
                                    (
                                        @Ma,
                                        @Ten,
                                        @Loai,
                                        @DVT,
                                        @Gia,
                                        @KeDon,
                                        @TrangThai
                                    )";
                            }

                            int kq = ThucThi(
                                sql,
                                new SqlParameter(
                                    "@Ma", txtMa.Text.Trim()),

                                new SqlParameter(
                                    "@Ten", txtTen.Text.Trim()),

                                new SqlParameter(
                                    "@Loai", cboLoai.SelectedValue),

                                new SqlParameter(
                                    "@DVT", cboDVT.SelectedValue),

                                new SqlParameter(
                                    "@Gia", numGia.Value),

                                new SqlParameter(
                                    "@KeDon",
                                    cboKeDon.SelectedIndex == 1),

                                new SqlParameter(
                                    "@TrangThai",
                                    cboTrangThai.SelectedIndex == 0));

                            if (kq == 0)
                            {
                                MessageBox.Show(
                                    "Không tìm thấy dữ liệu cần sửa.");

                                return;
                            }

                            MessageBox.Show(
                                isEdit
                                ? "Cập nhật thuốc thành công!"
                                : "Thêm thuốc thành công!");

                            f.DialogResult = DialogResult.OK;
                            f.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "Không thể lưu thuốc:\n" +
                                ex.Message);
                        }
                    };

                    buttons.Controls.Add(btnLuu);
                    buttons.Controls.Add(btnHuy);

                    fields.Controls.Add(buttons, 0, 8);
                    fields.SetColumnSpan(buttons, 2);

                    f.Controls.Add(fields);

                    f.AcceptButton = btnLuu;
                    f.CancelButton = btnHuy;

                    if (f.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadDanhSachThuoc();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi mở biểu mẫu thuốc:\n" +
                    ex.Message);
            }
        }

        // 12. TẠO HÀNG COMBOBOX VÀ NÚT THÊM

        private Control TaoHangCombo(
            ComboBox combo,
            Button button)
        {
            TableLayoutPanel row =
                new TableLayoutPanel();

            row.Dock = DockStyle.Fill;
            row.ColumnCount = 2;
            row.RowCount = 1;
            row.Margin = new Padding(0);

            row.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            row.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 85));

            button.Dock = DockStyle.Fill;

            row.Controls.Add(combo, 0, 0);
            row.Controls.Add(button, 1, 0);

            return row;
        }

        // 13. TẢI COMBOBOX LOẠI THUỐC VÀ ĐƠN VỊ

        private void LoadComboDanhMuc(
            ComboBox combo,
            bool laLoaiThuoc)
        {
            if (laLoaiThuoc)
            {
                combo.DisplayMember = "TenLoai";
                combo.ValueMember = "MaLoai";

                combo.DataSource = LayDuLieu(
                    @"SELECT MaLoai, TenLoai
                      FROM dbo.LoaiThuoc
                      ORDER BY TenLoai");
            }
            else
            {
                combo.DisplayMember = "TenDVT";
                combo.ValueMember = "MaDVT";

                combo.DataSource = LayDuLieu(
                    @"SELECT MaDVT, TenDVT
                      FROM dbo.DonViTinh
                      ORDER BY TenDVT");
            }

            combo.SelectedIndex = -1;
        }

        // 14. XÓA THUỐC

        private void XoaThuoc(
            string maThuoc,
            string tenThuoc)
        {
            if (MessageBox.Show(
                "Bạn có muốn xóa thuốc:\n" + tenThuoc +
                "\n\nChỉ xóa thuốc chưa phát sinh giao dịch.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)
                != DialogResult.Yes)
            {
                return;
            }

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
                            IF EXISTS (
                                SELECT 1
                                FROM dbo.LoThuoc
                                WHERE MaThuoc = @Ma
                            )
                            BEGIN
                                SELECT -1;
                            END
                            ELSE
                            BEGIN
                                DELETE FROM dbo.Thuoc
                                WHERE MaThuoc = @Ma;

                                SELECT @@ROWCOUNT;
                            END";

                        using (SqlCommand cmd =
                            new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@Ma", maThuoc);

                            int kq = Convert.ToInt32(
                                cmd.ExecuteScalar());

                            tran.Commit();

                            if (kq == -1)
                            {
                                MessageBox.Show(
                                    "Thuốc này đã có lô thuốc.\n" +
                                    "Không được xóa.\n\n" +
                                    "Hãy chuyển sang Ngừng kinh doanh.");

                                return;
                            }

                            MessageBox.Show(
                                kq > 0
                                ? "Xóa thuốc thành công!"
                                : "Không tìm thấy thuốc.");
                        }
                    }
                }

                LoadDanhSachThuoc();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Thuốc đang được sử dụng trong dữ liệu liên quan.\n" +
                        "Không thể xóa thuốc đã phát sinh giao dịch.\n\n" +
                        "Hãy sửa trạng thái thành Ngừng kinh doanh.");
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi xóa thuốc:\n" + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa thuốc:\n" + ex.Message);
            }
        }

        // 15. CỬA SỔ QUẢN LÝ LOẠI THUỐC
        // VÀ ĐƠN VỊ TÍNH

        private void MoQuanLyDanhMuc(bool laLoaiThuoc)
        {
            string tenDanhMuc = laLoaiThuoc
                ? "loại thuốc"
                : "đơn vị tính";

            string bang = laLoaiThuoc
                ? "dbo.LoaiThuoc"
                : "dbo.DonViTinh";

            string cotMa = laLoaiThuoc
                ? "MaLoai"
                : "MaDVT";

            string cotTen = laLoaiThuoc
                ? "TenLoai"
                : "TenDVT";

            using (Form f = TaoCuaSo(
                "Quản lý " + tenDanhMuc,
                780, 500))
            {
                TableLayoutPanel layout =
                    new TableLayoutPanel();

                layout.Dock = DockStyle.Fill;
                layout.Padding = new Padding(15);
                layout.ColumnCount = 1;
                layout.RowCount = 4;

                layout.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 55));

                layout.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 55));

                layout.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100));

                layout.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 45));

                Label title = new Label();

                title.Text =
                    "DANH SÁCH " + tenDanhMuc.ToUpper();

                title.Font = new Font(
                    "Segoe UI", 18, FontStyle.Bold);

                title.ForeColor = mauDam;
                title.Dock = DockStyle.Fill;

                layout.Controls.Add(title, 0, 0);

                FlowLayoutPanel top =
                    new FlowLayoutPanel();

                top.Dock = DockStyle.Fill;
                top.WrapContents = false;

                TextBox txtTim = new TextBox();

                txtTim.Width = 290;
                txtTim.Margin =
                    new Padding(5, 12, 5, 5);

                Button btnThem = TaoNut(
                    "+ Thêm " + tenDanhMuc,
                    mauThem, 160);

                Button btnTim =
                    TaoNut("Tìm kiếm", mauXanh, 105);

                top.Controls.Add(txtTim);
                top.Controls.Add(btnTim);
                top.Controls.Add(btnThem);

                layout.Controls.Add(top, 0, 1);

                DataGridView dgv = TaoDataGridView();

                layout.Controls.Add(dgv, 0, 2);

                Button btnDong =
                    TaoNut("Đóng", mauDam, 100);

                btnDong.Anchor = AnchorStyles.Right;

                btnDong.Click += (s, e) => f.Close();

                layout.Controls.Add(btnDong, 0, 3);

                // HÀM TẢI DANH SÁCH

                Action taiDuLieu = () =>
                {
                    try
                    {
                        string sql =
                            "SELECT " + cotMa + ", " + cotTen
                            + (laLoaiThuoc ? ", MoTa" : "")
                            + " FROM " + bang
                            + " WHERE " + cotMa + " LIKE @Tim"
                            + " OR " + cotTen + " LIKE @Tim"
                            + " ORDER BY " + cotMa;

                        DataTable dt = LayDuLieu(
                            sql,
                            new SqlParameter(
                                "@Tim",
                                "%" + txtTim.Text.Trim() + "%"));

                        dgv.Columns.Clear();
                        dgv.DataSource = null;
                        dgv.DataSource = dt;

                        dgv.Columns[cotMa].HeaderText =
                            laLoaiThuoc
                            ? "Mã loại"
                            : "Mã đơn vị";

                        dgv.Columns[cotTen].HeaderText =
                            laLoaiThuoc
                            ? "Tên loại thuốc"
                            : "Tên đơn vị tính";

                        if (laLoaiThuoc)
                            dgv.Columns["MoTa"].HeaderText =
                                "Mô tả";

                        ThemCotThaoTac(dgv);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Lỗi tải dữ liệu:\n" + ex.Message);
                    }
                };

                btnTim.Click += (s, e) =>
                    taiDuLieu();

                txtTim.TextChanged += (s, e) =>
                    taiDuLieu();

                btnThem.Click += (s, e) =>
                {
                    if (MoBieuMauDanhMuc(
                        laLoaiThuoc, null) != null)
                    {
                        taiDuLieu();
                    }
                };

                // SỬA VÀ XÓA TRÊN TỪNG DÒNG

                dgv.CellContentClick += (s, e) =>
                {
                    if (e.RowIndex < 0
                        || e.ColumnIndex < 0)
                        return;

                    string ma = Convert.ToString(
                        dgv.Rows[e.RowIndex]
                        .Cells[cotMa].Value);

                    string ten = Convert.ToString(
                        dgv.Rows[e.RowIndex]
                        .Cells[cotTen].Value);

                    string cot =
                        dgv.Columns[e.ColumnIndex].Name;

                    if (cot == "btnSua")
                    {
                        if (MoBieuMauDanhMuc(
                            laLoaiThuoc, ma) != null)
                        {
                            taiDuLieu();
                        }
                    }
                    else if (cot == "btnXoa")
                    {
                        if (XoaDanhMuc(
                            laLoaiThuoc, ma, ten))
                        {
                            taiDuLieu();
                        }
                    }
                };

                f.Controls.Add(layout);

                taiDuLieu();

                f.ShowDialog(this);
            }

            LoadDanhSachThuoc();
        }

        // 16. BIỂU MẪU THÊM/SỬA LOẠI THUỐC
        // HOẶC ĐƠN VỊ TÍNH

        private string MoBieuMauDanhMuc(
            bool laLoaiThuoc,
            string maCu)
        {
            bool isEdit = maCu != null;

            string tenDanhMuc = laLoaiThuoc
                ? "loại thuốc"
                : "đơn vị tính";

            string bang = laLoaiThuoc
                ? "dbo.LoaiThuoc"
                : "dbo.DonViTinh";

            string cotMa = laLoaiThuoc
                ? "MaLoai"
                : "MaDVT";

            string cotTen = laLoaiThuoc
                ? "TenLoai"
                : "TenDVT";

            string maKetQua = null;

            try
            {
                using (Form f = TaoCuaSo(
                    (isEdit ? "Sửa " : "Thêm ") + tenDanhMuc,
                    500,
                    laLoaiThuoc ? 340 : 250))
                {
                    TableLayoutPanel fields =
                        new TableLayoutPanel();

                    fields.Dock = DockStyle.Fill;
                    fields.Padding = new Padding(20);
                    fields.ColumnCount = 2;
                    fields.RowCount =
                        laLoaiThuoc ? 5 : 4;

                    fields.ColumnStyles.Add(
                        new ColumnStyle(
                            SizeType.Absolute, 110));

                    fields.ColumnStyles.Add(
                        new ColumnStyle(
                            SizeType.Percent, 100));

                    fields.RowStyles.Add(
                        new RowStyle(SizeType.Absolute, 50));

                    fields.RowStyles.Add(
                        new RowStyle(SizeType.Absolute, 45));

                    fields.RowStyles.Add(
                        new RowStyle(SizeType.Absolute, 45));

                    if (laLoaiThuoc)
                    {
                        fields.RowStyles.Add(
                            new RowStyle(
                                SizeType.Absolute, 85));
                    }

                    fields.RowStyles.Add(
                        new RowStyle(SizeType.Percent, 100));

                    Label title = new Label();

                    title.Text = (isEdit ? "SỬA " : "THÊM ")
                        + tenDanhMuc.ToUpper();

                    title.Font = new Font(
                        "Segoe UI", 17, FontStyle.Bold);

                    title.ForeColor = mauDam;
                    title.Dock = DockStyle.Fill;

                    fields.Controls.Add(title, 0, 0);
                    fields.SetColumnSpan(title, 2);

                    TextBox txtMa = TaoOText();
                    TextBox txtTen = TaoOText();
                    TextBox txtMoTa = TaoOText();

                    txtMoTa.Multiline = true;
                    txtMoTa.ScrollBars = ScrollBars.Vertical;

                    fields.Controls.Add(
                        TaoNhan("Mã:"), 0, 1);

                    fields.Controls.Add(txtMa, 1, 1);

                    fields.Controls.Add(
                        TaoNhan("Tên:"), 0, 2);

                    fields.Controls.Add(txtTen, 1, 2);

                    if (laLoaiThuoc)
                    {
                        fields.Controls.Add(
                            TaoNhan("Mô tả:"), 0, 3);

                        fields.Controls.Add(
                            txtMoTa, 1, 3);
                    }

                    if (isEdit)
                    {
                        DataTable dt = LayDuLieu(
                            "SELECT * FROM " + bang
                            + " WHERE " + cotMa + " = @Ma",
                            new SqlParameter("@Ma", maCu));

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy dữ liệu.");

                            return null;
                        }

                        txtMa.Text =
                            dt.Rows[0][cotMa].ToString();

                        txtTen.Text =
                            dt.Rows[0][cotTen].ToString();

                        txtMa.ReadOnly = true;

                        if (laLoaiThuoc)
                        {
                            txtMoTa.Text =
                                dt.Rows[0]["MoTa"].ToString();
                        }
                    }

                    FlowLayoutPanel buttons =
                        new FlowLayoutPanel();

                    buttons.Dock = DockStyle.Fill;
                    buttons.FlowDirection =
                        FlowDirection.RightToLeft;

                    Button btnLuu =
                        TaoNut("Lưu", mauThem, 110);

                    Button btnHuy =
                        TaoNut("Hủy", Color.Gray, 90);

                    btnHuy.Click += (s, e) =>
                    {
                        f.DialogResult = DialogResult.Cancel;
                        f.Close();
                    };

                    btnLuu.Click += (s, e) =>
                    {
                        if (string.IsNullOrWhiteSpace(txtMa.Text)
                            || string.IsNullOrWhiteSpace(txtTen.Text))
                        {
                            MessageBox.Show(
                                "Vui lòng nhập đầy đủ mã và tên.");

                            return;
                        }

                        try
                        {
                            string sql;

                            if (isEdit)
                            {
                                sql =
                                    "UPDATE " + bang
                                    + " SET " + cotTen + " = @Ten"
                                    + (laLoaiThuoc
                                        ? ", MoTa = @MoTa" : "")
                                    + " WHERE " + cotMa + " = @Ma";
                            }
                            else
                            {
                                sql =
                                    "INSERT INTO " + bang
                                    + " (" + cotMa + ", " + cotTen
                                    + (laLoaiThuoc ? ", MoTa" : "")
                                    + ") VALUES (@Ma, @Ten"
                                    + (laLoaiThuoc ? ", @MoTa" : "")
                                    + ")";
                            }

                            int kq;

                            if (laLoaiThuoc)
                            {
                                kq = ThucThi(
                                    sql,

                                    new SqlParameter(
                                        "@Ma", txtMa.Text.Trim()),

                                    new SqlParameter(
                                        "@Ten", txtTen.Text.Trim()),

                                    new SqlParameter(
                                        "@MoTa", txtMoTa.Text.Trim()));
                            }
                            else
                            {
                                kq = ThucThi(
                                    sql,

                                    new SqlParameter(
                                        "@Ma", txtMa.Text.Trim()),

                                    new SqlParameter(
                                        "@Ten", txtTen.Text.Trim()));
                            }

                            if (kq == 0)
                            {
                                MessageBox.Show(
                                    "Không tìm thấy dữ liệu.");

                                return;
                            }

                            maKetQua = txtMa.Text.Trim();

                            MessageBox.Show(
                                isEdit
                                ? "Cập nhật thành công!"
                                : "Thêm thành công!");

                            f.DialogResult = DialogResult.OK;
                            f.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "Không thể lưu dữ liệu:\n" +
                                ex.Message);
                        }
                    };

                    buttons.Controls.Add(btnLuu);
                    buttons.Controls.Add(btnHuy);

                    int rowNut = laLoaiThuoc ? 4 : 3;

                    fields.Controls.Add(buttons, 0, rowNut);

                    fields.SetColumnSpan(buttons, 2);

                    f.Controls.Add(fields);

                    f.AcceptButton = btnLuu;
                    f.CancelButton = btnHuy;

                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi mở biểu mẫu:\n" + ex.Message);
            }

            return maKetQua;
        }

        // 17. XÓA LOẠI THUỐC HOẶC ĐƠN VỊ TÍNH

        private bool XoaDanhMuc(
            bool laLoaiThuoc,
            string ma,
            string ten)
        {
            string bang = laLoaiThuoc
                ? "dbo.LoaiThuoc"
                : "dbo.DonViTinh";

            string cotMa = laLoaiThuoc
                ? "MaLoai"
                : "MaDVT";

            string tenDanhMuc = laLoaiThuoc
                ? "loại thuốc"
                : "đơn vị tính";

            if (MessageBox.Show(
                "Bạn có chắc chắn muốn xóa " +
                tenDanhMuc + ":\n" + ten + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)
                != DialogResult.Yes)
            {
                return false;
            }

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
                        string sql =
                            "IF EXISTS (SELECT 1 FROM dbo.Thuoc"
                            + " WHERE " + cotMa + " = @Ma)"
                            + " SELECT -1;"
                            + " ELSE BEGIN DELETE FROM " + bang
                            + " WHERE " + cotMa + " = @Ma;"
                            + " SELECT @@ROWCOUNT; END";

                        using (SqlCommand cmd =
                            new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@Ma", ma);

                            int kq = Convert.ToInt32(
                                cmd.ExecuteScalar());

                            tran.Commit();

                            if (kq == -1)
                            {
                                MessageBox.Show(
                                    "Không thể xóa vì " +
                                    tenDanhMuc +
                                    " đang được thuốc sử dụng.");

                                return false;
                            }

                            if (kq == 0)
                            {
                                MessageBox.Show(
                                    "Không tìm thấy dữ liệu.");

                                return false;
                            }
                        }
                    }
                }

                MessageBox.Show("Xóa thành công!");

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa dữ liệu:\n" +
                    ex.Message);

                return false;
            }
        }
    }
}
