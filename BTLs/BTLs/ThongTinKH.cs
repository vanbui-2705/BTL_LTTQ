using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BTLs
{
    public partial class ThongTinKH : Form
    {
        ProcessDataBase pd = new ProcessDataBase();

       
        string selectedImagePath = "";
        string selectedMaKH = "";

        // TenDangNhap khách hàng hiện đang đăng nhập
        private string tenDangNhap;
        private string maHoaDon;

        // Constructor: truyền TenDangNhap từ form đăng nhập
        public ThongTinKH(string tenDangNhap)
        {
            InitializeComponent();
            this.tenDangNhap = tenDangNhap;
        }

        private void ThongTinKH_Load(object sender, EventArgs e)
        {
            HienThiThongTinKhachHang();   // Hiển thị thông tin cá nhân
            HienThiHoaDon();               // Hiển thị danh sách hóa đơn
        }

        // 🟢 Hiển thị thông tin khách hàng
        private void HienThiThongTinKhachHang()
        {
            try
            {
                string sql = $"SELECT * FROM TaiKhoan WHERE TenDangNhap = N'{tenDangNhap}'";
                DataTable dt = pd.DocBang(sql);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtTenKH.Text = row["TenDangNhap"].ToString().Trim();
                    txtMatKhau.Text = row["MatKhau"].ToString().Trim();
                    txtEmail.Text = row["Email"].ToString().Trim();
                    comboBox_GioiTinh.Text = row["Giới Tính"].ToString().Trim();
                    txtDiaChi.Text = row["DiaChi"].ToString().Trim();
                    txtSDT.Text = row["SDT"].ToString().Trim();

                    // Hiển thị ảnh nếu có
                    if (row["Anh"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])row["Anh"];
                        using (MemoryStream ms = new MemoryStream(imgBytes))
                        {
                            pictureBox_Anh.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        pictureBox_Anh.Image = null;
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin khách hàng!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị thông tin KH: " + ex.Message);
            }
        }

        // 🟢 Hiển thị danh sách hóa đơn của khách hàng
        private void HienThiHoaDon()
        {
            try
            {
                string sql = $@"
                    SELECT hd.MaHD, hd.NgayLap, hd.TongTien
                    FROM HoaDon hd
                    JOIN TaiKhoan tk ON hd.MaKH = tk.MaKH
                    WHERE tk.TenDangNhap = N'{tenDangNhap}'";

                DataTable dtHD = pd.DocBang(sql);
                dgvThongTinKH.DataSource = dtHD;

                dgvThongTinKH.Columns["MaHD"].HeaderText = "Mã Hóa Đơn";
                dgvThongTinKH.Columns["NgayLap"].HeaderText = "Ngày Lập";
                dgvThongTinKH.Columns["TongTien"].HeaderText = "Tổng Tiền";

                dgvThongTinKH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị hóa đơn: " + ex.Message);
            }
        }

        private void dgvThongTinKH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
    {
                // Lấy mã hóa đơn ở dòng được click
                maHoaDon = dgvThongTinKH.Rows[e.RowIndex].Cells["MaHD"].Value.ToString();

                
            }
        }

        private void panelBody_Paint(object sender, PaintEventArgs e)
        {
            // Nếu muốn, custom giao diện panel
        }

        private void btnAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Title = "Chọn ảnh khách hàng";
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = open.FileName;
                pictureBox_Anh.Image = Image.FromFile(selectedImagePath);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] anh = null;

                // Nếu có chọn ảnh mới thì đọc file
                if (!string.IsNullOrEmpty(selectedImagePath))
                {
                    anh = File.ReadAllBytes(selectedImagePath);
                }
                else
                {
                    // Nếu KHÔNG chọn ảnh mới → lấy ảnh cũ trong DB để không bị mất
                    string sqlGetAnh = "SELECT Anh FROM TaiKhoan WHERE MaKH = @MaKH";
                    using (SqlConnection conn = new SqlConnection(pd.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmdGet = new SqlCommand(sqlGetAnh, conn))
                        {
                            cmdGet.Parameters.AddWithValue("@MaKH", selectedMaKH);
                            object result = cmdGet.ExecuteScalar();
                            if (result != DBNull.Value && result != null)
                                anh = (byte[])result;
                        }
                    }
                }

                // Lệnh UPDATE
                string sql = @"UPDATE TaiKhoan SET 
                        TenDangNhap = @TenDangNhap,
                        Email = @Email,
                        [Giới Tính] = @GioiTinh,
                        MatKhau = @MatKhau,
                        DiaChi = @DiaChi,
                        SDT = @SDT,
                        Anh = @Anh
                       WHERE TenDangNhap = @tenDangNhap";

                using (SqlConnection conn = new SqlConnection(pd.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", selectedMaKH);
                        cmd.Parameters.AddWithValue("@TenDangNhap", txtTenKH.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@GioiTinh", comboBox_GioiTinh.Text.Trim());
                        cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text.Trim());
                        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());

                        if (int.TryParse(txtSDT.Text.Trim(), out int sdt))
                            cmd.Parameters.AddWithValue("@SDT", sdt);
                        else
                            cmd.Parameters.AddWithValue("@SDT", DBNull.Value);

                        cmd.Parameters.Add("@Anh", SqlDbType.VarBinary).Value = (object)anh ?? DBNull.Value;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cập nhật thông tin khách hàng thành công!");
                HienThiThongTinKhachHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật thông tin: " + ex.Message);
            }
        }

        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dòng nào được chọn không
                if (dgvThongTinKH.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một hóa đơn để xem chi tiết!");
                    return;
                }

                // Lấy mã hóa đơn từ dòng được chọn
                string maHD = dgvThongTinKH.CurrentRow.Cells["MaHD"].Value.ToString().Trim();

                // Mở form chi tiết hóa đơn, truyền mã hóa đơn sang
                ChiTietHoaDon chiTietHoaDon = new ChiTietHoaDon(maHoaDon);
                chiTietHoaDon.ShowDialog(); // dùng ShowDialog để chặn form cha trong lúc xem chi tiết
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở chi tiết hóa đơn: " + ex.Message);
            }
        }
    }
}
