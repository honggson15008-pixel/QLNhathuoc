
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace QLNhaThuoc
{
    public partial class FormThongKe : Form
    {
        private readonly string connectionString =
            @"Data Source=.;Initial Catalog=QLNhaThuoc;Integrated Security=True;TrustServerCertificate=True";

        private DateTimePicker dtTuNgay;
        private DateTimePicker dtDenNgay;
        private Button btnThongKe, btnLamMoi, btnXuat;
        private Label lblDoanhThu, lblNhapHang, lblLoiNhuan;
        private Label lblSoHoaDon, lblSoPhieuNhap, lblSoThuoc;
        private DataGridView dgvThuocBanChay, dgvTonKho;
        private Chart chartDoanhThu, chartNhapHang;

        public FormThongKe()
        {
            TaoGiaoDien();

            // Cho phép cuộn nội dung khi form nhỏ hơn giao diện
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(1230, 830);

            Load += (s, e) => ThongKe();
        }

        private void TaoGiaoDien()
        {
            Text = "THỐNG KÊ NHÀ THUỐC";
            Size = new Size(1250, 850);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(242, 246, 250);
            AutoScroll = true;
            AutoScrollMinSize = new Size(1230, 830);

            Label title = new Label()
            {
                Text = "THỐNG KÊ HOẠT ĐỘNG NHÀ THUỐC",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 55, 85),
                Location = new Point(25, 20),
                Size = new Size(700, 40)
            };
            Controls.Add(title);

            // Bộ lọc ngày
            GroupBox gbLoc = new GroupBox()
            {
                Text = "BỘ LỌC THỜI GIAN",
                Location = new Point(25, 75),
                Size = new Size(1180, 85),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            Controls.Add(gbLoc);

            dtTuNgay = new DateTimePicker()
            {
                Format = DateTimePickerFormat.Short,
                Location = new Point(100, 32),
                Size = new Size(140, 28),
                Value = new DateTime(DateTime.Today.Year,
                                     DateTime.Today.Month, 1)
            };

            dtDenNgay = new DateTimePicker()
            {
                Format = DateTimePickerFormat.Short,
                Location = new Point(350, 32),
                Size = new Size(140, 28),
                Value = DateTime.Today
            };

            btnThongKe = new Button()
            {
                Text = "THỐNG KÊ",
                Location = new Point(530, 27),
                Size = new Size(130, 35),
                BackColor = Color.FromArgb(36, 112, 165),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnLamMoi = new Button()
            {
                Text = "LÀM MỚI",
                Location = new Point(675, 27),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(20, 48, 75),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            gbLoc.Controls.AddRange(new Control[]
            {
                new Label { Text = "Từ ngày:", Location = new Point(25, 37),
                            AutoSize = true },
                dtTuNgay,
                new Label { Text = "Đến ngày:", Location = new Point(270, 37),
                            AutoSize = true },
                dtDenNgay,
                btnThongKe,
                btnLamMoi
            });

            btnThongKe.Click += (s, e) => ThongKe();
            btnLamMoi.Click += (s, e) =>
            {
                dtTuNgay.Value = new DateTime(
                    DateTime.Today.Year, DateTime.Today.Month, 1);
                dtDenNgay.Value = DateTime.Today;
                ThongKe();
            };

            // Các thẻ thống kê
            lblDoanhThu = TaoThe("DOANH THU", 25, 180, Color.SeaGreen);
            lblNhapHang = TaoThe("TIỀN NHẬP THUỐC", 415, 180,
                                  Color.FromArgb(36, 112, 165));
            lblLoiNhuan = TaoThe("LỢI NHUẬN DỰ KIẾN", 805, 180,
                                  Color.DarkOrange);

            lblSoHoaDon = TaoSoLieu("Số hóa đơn: 0", 25, 280);
            lblSoPhieuNhap = TaoSoLieu("Số phiếu nhập: 0", 415, 280);
            lblSoThuoc = TaoSoLieu("Số loại thuốc: 0", 805, 280);

            // Biểu đồ
            chartDoanhThu = TaoBieuDo(
                "DOANH THU BÁN THUỐC",
                25, 320, 560, 240);

            chartNhapHang = TaoBieuDo(
                "TIỀN NHẬP THUỐC",
                620, 320, 560, 240);

            // Bảng thuốc bán chạy
            Label lbBanChay = new Label()
            {
                Text = "TOP THUỐC BÁN CHẠY",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(25, 575),
                Size = new Size(400, 25)
            };
            Controls.Add(lbBanChay);

            dgvThuocBanChay = TaoBang(25, 605, 560, 190);

            // Bảng tồn kho
            Label lbTonKho = new Label()
            {
                Text = "TÌNH TRẠNG TỒN KHO",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(620, 575),
                Size = new Size(400, 25)
            };
            Controls.Add(lbTonKho);

            dgvTonKho = TaoBang(620, 605, 560, 190);

            btnXuat = new Button()
            {
                Text = "XUẤT BÁO CÁO CSV",
                Location = new Point(1010, 20),
                Size = new Size(190, 35),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Controls.Add(btnXuat);
            btnXuat.Click += (s, e) => XuatBaoCao();
        }

        private Label TaoThe(string ten, int x, int y, Color mau)
        {
            Panel p = new Panel()
            {
                Location = new Point(x, y),
                Size = new Size(370, 90),
                BackColor = Color.White
            };

            Label lbTen = new Label()
            {
                Text = ten,
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(15, 12),
                AutoSize = true
            };

            Label lbGiaTri = new Label()
            {
                Text = "0 đ",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = mau,
                Location = new Point(15, 40),
                AutoSize = true
            };

            p.Controls.Add(lbTen);
            p.Controls.Add(lbGiaTri);
            Controls.Add(p);

            return lbGiaTri;
        }

        private Label TaoSoLieu(string text, int x, int y)
        {
            Label lb = new Label()
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(370, 25),
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 70, 100)
            };

            Controls.Add(lb);
            return lb;
        }

        private Chart TaoBieuDo(string ten, int x, int y,
                                int w, int h)
        {
            Chart c = new Chart()
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = Color.White
            };

            ChartArea area = new ChartArea("Area");
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -30;
            area.AxisY.LabelStyle.Format = "N0";
            c.ChartAreas.Add(area);

            c.Titles.Add(ten);
            Controls.Add(c);
            return c;
        }

        private DataGridView TaoBang(int x, int y, int w, int h)
        {
            DataGridView dgv = new DataGridView()
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect
            };

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(36, 112, 165);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9, FontStyle.Bold);

            Controls.Add(dgv);
            return dgv;
        }

        private SqlConnection KetNoi()
        {
            return new SqlConnection(connectionString);
        }

        private object LayGiaTri(string sql)
        {
            using (SqlConnection conn = KetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TuNgay", SqlDbType.DateTime)
                    .Value = dtTuNgay.Value.Date;
                cmd.Parameters.Add("@DenNgay", SqlDbType.DateTime)
                    .Value = dtDenNgay.Value.Date.AddDays(1);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        private DataTable LayBang(string sql)
        {
            using (SqlConnection conn = KetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TuNgay", SqlDbType.DateTime)
                    .Value = dtTuNgay.Value.Date;
                cmd.Parameters.Add("@DenNgay", SqlDbType.DateTime)
                    .Value = dtDenNgay.Value.Date.AddDays(1);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private decimal LayTien(string sql)
        {
            object kq = LayGiaTri(sql);
            return kq == DBNull.Value || kq == null
                ? 0 : Convert.ToDecimal(kq);
        }

        private int LaySoLuong(string sql)
        {
            object kq = LayGiaTri(sql);
            return kq == DBNull.Value || kq == null
                ? 0 : Convert.ToInt32(kq);
        }

        private void ThongKe()
        {
            if (dtTuNgay.Value.Date > dtDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!");
                return;
            }

            try
            {
                // 1. Tổng doanh thu bán thuốc
                decimal doanhThu = LayTien(@"
            SELECT ISNULL(SUM(TongTien), 0)
            FROM dbo.HoaDon
            WHERE NgayBan >= @TuNgay
            AND NgayBan < @DenNgay");

                // 2. Tổng tiền nhập thuốc
                // PhieuNhap không có TongTien,
                // phải tính từ ChiTietPhieuNhap
                decimal tienNhap = LayTien(@"
            SELECT ISNULL(SUM(CT.ThanhTien), 0)
            FROM dbo.PhieuNhap PN
            INNER JOIN dbo.ChiTietPhieuNhap CT
                ON PN.MaPN = CT.MaPN
            WHERE PN.NgayNhap >= @TuNgay
            AND PN.NgayNhap < @DenNgay");

                // 3. Số hóa đơn
                int soHD = LaySoLuong(@"
            SELECT COUNT(*)
            FROM dbo.HoaDon
            WHERE NgayBan >= @TuNgay
            AND NgayBan < @DenNgay");

                // 4. Số phiếu nhập
                int soPN = LaySoLuong(@"
            SELECT COUNT(*)
            FROM dbo.PhieuNhap
            WHERE NgayNhap >= @TuNgay
            AND NgayNhap < @DenNgay");

                // 5. Số loại thuốc
                int soThuoc = LaySoLuong(@"
            SELECT COUNT(*)
            FROM dbo.Thuoc");

                // 6. Hiển thị kết quả
                lblDoanhThu.Text = doanhThu.ToString("N0") + " đ";
                lblNhapHang.Text = tienNhap.ToString("N0") + " đ";

                lblLoiNhuan.Text =
                    (doanhThu - tienNhap).ToString("N0") + " đ";

                lblSoHoaDon.Text = "Số hóa đơn: " + soHD;
                lblSoPhieuNhap.Text = "Số phiếu nhập: " + soPN;
                lblSoThuoc.Text = "Số loại thuốc: " + soThuoc;

                // 7. Cập nhật biểu đồ và bảng
                VeBieuDo();
                LoadThuocBanChay();
                LoadTonKho();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thống kê dữ liệu SQL:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void VeBieuDo()
        {
            // Biểu đồ doanh thu theo ngày
            DataTable dtDoanhThu = LayBang(@"
        SELECT
            CONVERT(date, NgayBan) AS Ngay,
            SUM(TongTien) AS DoanhThu
        FROM dbo.HoaDon
        WHERE NgayBan >= @TuNgay
        AND NgayBan < @DenNgay
        GROUP BY CONVERT(date, NgayBan)
        ORDER BY Ngay");

            // Biểu đồ tiền nhập theo ngày
            DataTable dtNhap = LayBang(@"
        SELECT
            CONVERT(date, PN.NgayNhap) AS Ngay,
            SUM(CT.ThanhTien) AS TienNhap
        FROM dbo.PhieuNhap PN
        INNER JOIN dbo.ChiTietPhieuNhap CT
            ON PN.MaPN = CT.MaPN
        WHERE PN.NgayNhap >= @TuNgay
        AND PN.NgayNhap < @DenNgay
        GROUP BY CONVERT(date, PN.NgayNhap)
        ORDER BY Ngay");

            chartDoanhThu.Series.Clear();
            chartNhapHang.Series.Clear();

            Series s1 = new Series("Doanh thu")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            foreach (DataRow row in dtDoanhThu.Rows)
            {
                s1.Points.AddXY(
                    Convert.ToDateTime(row["Ngay"]).ToString("dd/MM"),
                    Convert.ToDecimal(row["DoanhThu"]));
            }

            chartDoanhThu.Series.Add(s1);

            Series s2 = new Series("Tiền nhập")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            foreach (DataRow row in dtNhap.Rows)
            {
                s2.Points.AddXY(
                    Convert.ToDateTime(row["Ngay"]).ToString("dd/MM"),
                    Convert.ToDecimal(row["TienNhap"]));
            }

            chartNhapHang.Series.Add(s2);
        }


        private void LoadThuocBanChay()
        {
            string sql = @"
        SELECT TOP 10
            t.MaThuoc AS [Mã thuốc],
            t.TenThuoc AS [Tên thuốc],
            SUM(ct.SoLuong) AS [Số lượng bán],
            SUM(ct.ThanhTien) AS [Doanh thu]
        FROM dbo.ChiTietHoaDon ct
        INNER JOIN dbo.HoaDon hd
            ON ct.MaHD = hd.MaHD
        INNER JOIN dbo.LoThuoc l
            ON ct.MaLo = l.MaLo
        INNER JOIN dbo.Thuoc t
            ON l.MaThuoc = t.MaThuoc
        WHERE hd.NgayBan >= @TuNgay
        AND hd.NgayBan < @DenNgay
        GROUP BY t.MaThuoc, t.TenThuoc
        ORDER BY SUM(ct.SoLuong) DESC";

            dgvThuocBanChay.DataSource = LayBang(sql);

            if (dgvThuocBanChay.Columns.Contains("Doanh thu"))
            {
                dgvThuocBanChay.Columns["Doanh thu"]
                    .DefaultCellStyle.Format = "N0";
            }
        }


        private void LoadTonKho()
        {
            string sql = @"
                SELECT
                    t.MaThuoc AS [Mã thuốc],
                    t.TenThuoc AS [Tên thuốc],
                    SUM(ISNULL(l.SoLuongTon, 0)) AS [Số lượng tồn],
                    CASE
                        WHEN SUM(ISNULL(l.SoLuongTon, 0)) <= 0
                            THEN N'Hết hàng'
                        WHEN SUM(ISNULL(l.SoLuongTon, 0)) <= 10
                            THEN N'Sắp hết'
                        ELSE N'Còn hàng'
                    END AS [Trạng thái]
                FROM dbo.Thuoc t
                LEFT JOIN dbo.LoThuoc l
                    ON t.MaThuoc = l.MaThuoc
                GROUP BY t.MaThuoc, t.TenThuoc
                ORDER BY SUM(ISNULL(l.SoLuongTon, 0)) ASC";

            // Bảng tồn kho không phụ thuộc thời gian
            using (SqlConnection conn = KetNoi())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTonKho.DataSource = dt;
            }
        }

        private void XuatBaoCao()
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "CSV Files (*.csv)|*.csv";
                    sfd.FileName = "BaoCaoThongKe.csv";

                    if (sfd.ShowDialog() != DialogResult.OK)
                        return;

                    using (System.IO.StreamWriter sw =
                           new System.IO.StreamWriter(
                               sfd.FileName, false,
                               System.Text.Encoding.UTF8))
                    {
                        sw.WriteLine("THONG KE NHA THUOC");
                        sw.WriteLine("Tu ngay;" +
                            dtTuNgay.Value.ToString("dd/MM/yyyy"));
                        sw.WriteLine("Den ngay;" +
                            dtDenNgay.Value.ToString("dd/MM/yyyy"));
                        sw.WriteLine();

                        sw.WriteLine("DOANH THU;" + lblDoanhThu.Text);
                        sw.WriteLine("TIEN NHAP;" + lblNhapHang.Text);
                        sw.WriteLine("LOI NHUAN DU KIEN;" +
                            lblLoiNhuan.Text);
                        sw.WriteLine();

                        sw.WriteLine("TOP THUOC BAN CHAY");
                        GhiBangCSV(sw, dgvThuocBanChay);

                        sw.WriteLine();
                        sw.WriteLine("TINH TRANG TON KHO");
                        GhiBangCSV(sw, dgvTonKho);
                    }

                    MessageBox.Show("Xuất báo cáo thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất báo cáo: " + ex.Message);
            }
        }

        private void GhiBangCSV(System.IO.StreamWriter sw,
                                DataGridView dgv)
        {
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                sw.Write(dgv.Columns[i].HeaderText);
                if (i < dgv.Columns.Count - 1)
                    sw.Write(";");
            }

            sw.WriteLine();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    string value = Convert.ToString(
                        row.Cells[i].Value);

                    value = value.Replace("\"", "\"\"");
                    sw.Write("\"" + value + "\"");

                    if (i < dgv.Columns.Count - 1)
                        sw.Write(";");
                }

                sw.WriteLine();
            }
        }
    }
}
