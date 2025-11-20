using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BTLs
{
    public partial class GioHang : Form
    {
        private string maHoaDonTam = "HD_TAM"; // Mã hóa đơn tạm
        private ProcessDataBase db = new ProcessDataBase();
        private FlowLayoutPanel flowPanel;
        private Label lblTongTien;
        private Button btnXemGioHang;
        private Button btnThanhToan;
        private string tenDangNhap;

        public GioHang( string tenDN)
        {
            InitializeComponent();
            tenDangNhap = tenDN;
            this.Load += GioHang_Load;
        }

        private void GioHang_Load(object sender, EventArgs e)
        {
            LoadGioHang(); // ✅ Tự động tải dữ liệu giỏ hàng
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        // ✅ Hàm hiển thị danh sách sản phẩm trong giỏ
        private void LoadGioHang()
        {
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.AutoScroll = true;

            string sql = @"
SELECT CTHD.MaSP, CTHD.TenSP, CTHD.SoLuong, CTHD.DonGia, 
       (CTHD.SoLuong * CTHD.DonGia) AS ThanhTien, SP.Anh
FROM ChiTietHoaDon CTHD
JOIN SanPham SP ON CTHD.MaSP = SP.MaSP
WHERE MaHD = @MaHD";

            using (SqlConnection conn = new SqlConnection(db.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHD", maHoaDonTam);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // ------------------- PANEL TỔNG TIỀN + NHẬP ĐỊA CHỈ + SDT -------------------
                Panel pnlTongTien = new Panel
                {
                    Width = 530,
                    Height = 100,
                    BackColor = Color.LightGray,
                    Margin = new Padding(10),
                    BorderStyle = BorderStyle.FixedSingle
                };

                // TextBox địa chỉ
                Label lblDiaChi = new Label { Text = "Địa chỉ:", Location = new Point(10, 10), AutoSize = true, ForeColor = Color.Black };
                TextBox txtDiaChi = new TextBox { Size = new Size(350, 25), Location = new Point(80, 5) };
                pnlTongTien.Controls.Add(lblDiaChi);
                pnlTongTien.Controls.Add(txtDiaChi);

                // TextBox số điện thoại
                Label lblSDT = new Label { Text = "SĐT:", Location = new Point(10, 35), AutoSize = true, ForeColor = Color.Black };
                TextBox txtSDT = new TextBox { Size = new Size(150, 25), Location = new Point(80, 30) };
                pnlTongTien.Controls.Add(lblSDT);
                pnlTongTien.Controls.Add(txtSDT);

                // Label tổng tiền
                Label lblTong = new Label
                {
                    Text = $"TỔNG GIÁ TRỊ: 0 đ",
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = Color.Black,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Size = new Size(350, 30),
                    Location = new Point(10, 50)
                };
                pnlTongTien.Controls.Add(lblTong);

                // Load thông tin sẵn từ TaiKhoan
                DataTable dtTK = db.DocBang2(
                    "SELECT DiaChi, SDT FROM TaiKhoan WHERE TenDangNhap=@TenDN",
                    new SqlParameter[] { new SqlParameter("@TenDN", tenDangNhap) }
                );
                if (dtTK.Rows.Count > 0)
                {
                    if (dtTK.Rows[0]["DiaChi"] != DBNull.Value)
                        txtDiaChi.Text = dtTK.Rows[0]["DiaChi"].ToString();
                    if (dtTK.Rows[0]["SDT"] != DBNull.Value)
                        txtSDT.Text = dtTK.Rows[0]["SDT"].ToString();
                }

                // Nút thanh toán
                Button btnThanhToanCuoi = new Button
                {
                    Text = "THANH TOÁN",
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    BackColor = Color.Black,
                    ForeColor = Color.White,
                    Size = new Size(120, 40),
                    Location = new Point(370, 50)
                };

                // ------------------- SỰ KIỆN THANH TOÁN -------------------
                btnThanhToanCuoi.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtDiaChi.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
                    {
                        MessageBox.Show("⚠️ Vui lòng nhập đầy đủ Địa chỉ và SĐT!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Cập nhật TaiKhoan
                    db.CapNhat(
                        "UPDATE TaiKhoan SET DiaChi=@DiaChi, SDT=@SDT WHERE TenDangNhap=@TenDN",
                        new SqlParameter[]
                        {
                    new SqlParameter("@DiaChi", txtDiaChi.Text.Trim()),
                    new SqlParameter("@SDT", txtSDT.Text.Trim()),
                    new SqlParameter("@TenDN", tenDangNhap)
                        }
                    );

                    try
                    {
                        // Kiểm tra giỏ hàng
                        DataTable dtCheck = db.DocBang2("SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHD=@MaHD",
                            new SqlParameter[] { new SqlParameter("@MaHD", maHoaDonTam) });
                        if (Convert.ToInt32(dtCheck.Rows[0][0]) == 0)
                        {
                            MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Cập nhật số lượng từ TextBox vào DB
                        foreach (Control ctrl in flowLayoutPanel1.Controls)
                        {
                            if (ctrl is Panel p && p.Controls.Count > 0)
                            {
                                TextBox txtSL = p.Controls.OfType<TextBox>().FirstOrDefault(tb => tb.Tag != null);
                                if (txtSL != null)
                                {
                                    string maSP = txtSL.Tag.ToString();
                                    int sl = int.Parse(txtSL.Text);
                                    db.CapNhat(
                                        "UPDATE ChiTietHoaDon SET SoLuong=@SoLuong WHERE MaHD=@MaHDTam AND MaSP=@MaSP",
                                        new SqlParameter[]
                                        {
                                    new SqlParameter("@SoLuong", sl),
                                    new SqlParameter("@MaHDTam", maHoaDonTam),
                                    new SqlParameter("@MaSP", maSP)
                                        }
                                    );
                                }
                            }
                        }

                        // Tính tổng tiền
                        DataTable dtTongTien = db.DocBang2(
                            "SELECT SUM(SoLuong*DonGia) FROM ChiTietHoaDon WHERE MaHD=@MaHD",
                            new SqlParameter[] { new SqlParameter("@MaHD", maHoaDonTam) });
                        int tongTien1 = (dtTongTien.Rows[0][0] != DBNull.Value) ? Convert.ToInt32(dtTongTien.Rows[0][0]) : 0;

                        // Lấy MaKH
                        string maKH = db.DocBang2("SELECT MaKH FROM TaiKhoan WHERE TenDangNhap=@TenDN",
                            new SqlParameter[] { new SqlParameter("@TenDN", tenDangNhap) }).Rows[0]["MaKH"].ToString().Trim();

                        // Tạo MaHD mới
                        string tenHD = tenDangNhap.Replace(" ", "");
                        DataTable dtMax = db.DocBang("SELECT MAX(MaHD) FROM HoaDon WHERE MaHD LIKE 'HD%'");
                        int stt = 1;
                        if (dtMax.Rows[0][0] != DBNull.Value)
                        {
                            string lastHD = dtMax.Rows[0][0].ToString();
                            string numPart = new string(lastHD.Skip(2).TakeWhile(char.IsDigit).ToArray());
                            if (int.TryParse(numPart, out int lastNum)) stt = lastNum + 1;
                        }
                        string maHDMoi = $"HD{stt:00}_{tenHD}";

                        // Thêm hóa đơn mới
                        db.CapNhat(
                            "INSERT INTO HoaDon (MaHD, MaKH, TongTien, NgayLap) VALUES (@MaHD, @MaKH, @TongTien, GETDATE())",
                            new SqlParameter[]
                            {
                        new SqlParameter("@MaHD", maHDMoi),
                        new SqlParameter("@MaKH", maKH),
                        new SqlParameter("@TongTien", tongTien1)
                            }
                        );

                        // Copy chi tiết
                        db.CapNhat(
                            "INSERT INTO ChiTietHoaDon (MaHD, MaSP, TenSP, SoLuong, DonGia) " +
                            "SELECT @MaHDMoi, MaSP, TenSP, SoLuong, DonGia FROM ChiTietHoaDon WHERE MaHD=@MaHDTam",
                            new SqlParameter[]
                            {
                        new SqlParameter("@MaHDMoi", maHDMoi),
                        new SqlParameter("@MaHDTam", maHoaDonTam)
                            }
                        );

                        // Trừ kho
                        DataTable dtChiTiet = db.DocBang2(
                            "SELECT MaSP, SoLuong FROM ChiTietHoaDon WHERE MaHD=@MaHD",
                            new SqlParameter[] { new SqlParameter("@MaHD", maHDMoi) });
                        foreach (DataRow r in dtChiTiet.Rows)
                        {
                            db.CapNhat(
                                "UPDATE SanPham SET SoLuong = SoLuong - @SLMua WHERE MaSP=@MaSP",
                                new SqlParameter[]
                                {
                            new SqlParameter("@SLMua", Convert.ToInt32(r["SoLuong"])),
                            new SqlParameter("@MaSP", r["MaSP"].ToString().Trim())
                                }
                            );
                        }

                        // Thông báo
                        MessageBox.Show($"✅ Thanh toán thành công!\nMã hóa đơn: {maHDMoi}\nTổng tiền: {tongTien1:#,##0} đ",
                                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Xóa hóa đơn tạm cũ
                        db.CapNhat("DELETE FROM ChiTietHoaDon WHERE MaHD=@MaHDTam",
                            new SqlParameter[] { new SqlParameter("@MaHDTam", maHoaDonTam) });
                        db.CapNhat("DELETE FROM HoaDon WHERE MaHD=@MaHDTam",
                            new SqlParameter[] { new SqlParameter("@MaHDTam", maHoaDonTam) });

                        // Tạo hóa đơn tạm mới
                        maHoaDonTam = "HD_TAM_" + DateTime.Now.ToString("yyyyMMddHHmmss");
                        db.CapNhat("INSERT INTO HoaDon (MaHD, NgayLap, MaKH, TongTien) VALUES (@MaHD, GETDATE(), NULL, 0)",
                            new SqlParameter[] { new SqlParameter("@MaHD", maHoaDonTam) });

                        // Reload giỏ hàng
                        LoadGioHang();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                pnlTongTien.Controls.Add(btnThanhToanCuoi);
                flowLayoutPanel1.Controls.Add(pnlTongTien);

                // --------------------- HIỂN THỊ DANH SÁCH SẢN PHẨM ---------------------
                foreach (DataRow row in dt.Rows)
                {
                    Panel pnl = new Panel
                    {
                        Width = 520,
                        Height = 130,
                        BackColor = Color.WhiteSmoke,
                        Margin = new Padding(10),
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    PictureBox pic = new PictureBox
                    {
                        Size = new Size(100, 100),
                        Location = new Point(10, 15),
                        SizeMode = PictureBoxSizeMode.Zoom
                    };
                    if (row["Anh"] != DBNull.Value)
                    {
                        byte[] img = (byte[])row["Anh"];
                        using (MemoryStream ms = new MemoryStream(img))
                            pic.Image = Image.FromStream(ms);
                    }
                    pnl.Controls.Add(pic);

                    Label lblTen = new Label
                    {
                        Text = row["TenSP"].ToString().Trim(),
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Size = new Size(180, 40),
                        Location = new Point(120, 10),
                        AutoSize = false
                    };
                    pnl.Controls.Add(lblTen);

                    int donGia = Convert.ToInt32(row["DonGia"]);
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    Label lblGia = new Label
                    {
                        Text = $"{donGia * soLuong:#,##0} đ",
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Location = new Point(120, 80),
                        AutoSize = true
                    };
                    pnl.Controls.Add(lblGia);

                    TextBox txtSL = new TextBox
                    {
                        Text = soLuong.ToString(),
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        TextAlign = HorizontalAlignment.Center,
                        Size = new Size(30, 25),
                        Location = new Point(355, 40),
                        ForeColor = Color.Black,
                        ReadOnly = true,
                        BorderStyle = BorderStyle.FixedSingle,
                        Tag = row["MaSP"].ToString().Trim() // <-- thêm Tag
                    };
                    pnl.Controls.Add(txtSL);

                    // Nút giảm
                    Button btnGiam = new Button { Text = "-", Size = new Size(30, 25), Location = new Point(320, 40), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat };
                    btnGiam.Click += (s, e) =>
                    {
                        int sl = int.Parse(txtSL.Text);
                        if (sl > 1)
                        {
                            sl--;
                            txtSL.Text = sl.ToString();
                            lblGia.Text = $"{donGia * sl:#,##0} đ";
                            UpdateTongTien();
                        }
                    };
                    pnl.Controls.Add(btnGiam);

                    // Nút tăng
                    Button btnTang = new Button { Text = "+", Size = new Size(30, 25), Location = new Point(390, 40), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat };
                    string maSP = row["MaSP"].ToString().Trim();
                    btnTang.Click += (s, e) =>
                    {
                        int sl = int.Parse(txtSL.Text);
                        using (SqlConnection conn2 = new SqlConnection(db.ConnectionString))
                        {
                            conn2.Open();
                            string sqlCheck = "SELECT SoLuong FROM SanPham WHERE MaSP=@MaSP";
                            using (SqlCommand cmd2 = new SqlCommand(sqlCheck, conn2))
                            {
                                cmd2.Parameters.AddWithValue("@MaSP", maSP);
                                int soLuongTon = Convert.ToInt32(cmd2.ExecuteScalar());
                                if (sl >= soLuongTon)
                                {
                                    MessageBox.Show("⚠️ Sản phẩm đã đạt số lượng tối đa trong kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return;
                                }
                            }
                        }
                        sl++;
                        txtSL.Text = sl.ToString();
                        lblGia.Text = $"{donGia * sl:#,##0} đ";
                        UpdateTongTien();
                    };
                    pnl.Controls.Add(btnTang);

                    // Nút xóa
                    Button btnXoa = new Button { Text = "x", Size = new Size(30, 25), Location = new Point(460, 10), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat };
                    btnXoa.Click += (s, e) =>
                    {
                        flowLayoutPanel1.Controls.Remove(pnl);
                        UpdateTongTien();
                    };
                    pnl.Controls.Add(btnXoa);

                    flowLayoutPanel1.Controls.Add(pnl);
                }

                // --------------------- HÀM CẬP NHẬT TỔNG TIỀN ---------------------
                void UpdateTongTien()
                {
                    int total1 = 0;
                    foreach (Control ctrl in flowLayoutPanel1.Controls)
                    {
                        if (ctrl is Panel p && p.Controls.Count > 0)
                        {
                            Label l = p.Controls.OfType<Label>()
                                .FirstOrDefault(lb => lb.Text.Contains("đ") && lb != lblTong);
                            if (l != null)
                            {
                                string text = new string(l.Text.Where(c => char.IsDigit(c)).ToArray());
                                if (int.TryParse(text, out int value))
                                    total1 += value;
                            }
                        }
                    }
                    lblTong.Text = $"TỔNG GIÁ TRỊ: {total1:#,##0} đ";
                }

                UpdateTongTien();
            }
        }



        private void BtnXemGioHang_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn đang ở trang Giỏ hàng!", "Thông báo");
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chuyển sang bước thanh toán!", "Thanh toán");
        }
    }
}
