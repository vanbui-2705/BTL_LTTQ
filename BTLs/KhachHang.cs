using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BTLs
{
    public partial class KhachHang : Form
    {
        ProcessDataBase db = new ProcessDataBase();
        string selectedImagePath = "";
        string selectedMaKH = "";

        public KhachHang()
        {
            InitializeComponent();
            LoadData();
            GenerateMaKH(); // Tạo MaKH khi mở form
        }

        private void panel_Body_Paint(object sender, PaintEventArgs e) { }

        private void txtTenSP_TextChanged(object sender, EventArgs e) { }

        private void comboBox_Kieu_SelectedIndexChanged(object sender, EventArgs e) { }

        private void txtSoLuong_TextChanged(object sender, EventArgs e) { }

        private void pictureBox_Anh_Click(object sender, EventArgs e) { }

        // ===== Chọn ảnh =====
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

        // ===== Thêm khách hàng =====
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maKH = GenerateMaKH();
                byte[] anh = null;
                if (!string.IsNullOrEmpty(selectedImagePath))
                    anh = File.ReadAllBytes(selectedImagePath);

                // 🟩 THAY ĐỔI: thêm DiaChi, SDT
                string sql = "INSERT INTO TaiKhoan(MaKH, TenDangNhap, MatKhau, Email, [Giới Tính], DiaChi, SDT, Anh) " +
                             "VALUES(N'" + maKH + "', N'" + txtTenKH.Text + "', N'" + txtMatKhau +"', N'" + txtEmail.Text + "', N'" + comboBox_GioiTinh.Text +
                             "', N'" + txtDiaChi.Text + "', " + txtSDT.Text + ", @Anh)";
                db.CapNhatDuLieuWithImage(sql, anh);
                MessageBox.Show("Thêm thành công!");
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== Sửa khách hàng =====
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedMaKH))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng để sửa!");
                    return;
                }

                byte[] anh = null;
                if (!string.IsNullOrEmpty(selectedImagePath))
                    anh = File.ReadAllBytes(selectedImagePath);

                // 🟩 THAY ĐỔI: thêm DiaChi, SDT
                string sql = "UPDATE TaiKhoan SET TenDangNhap=N'" + txtTenKH.Text +
                             "', Email=N'" + txtEmail.Text +
                             "', [Giới Tính]=N'" + comboBox_GioiTinh.Text +
                             "', [MatKhau]=N'" + txtMatKhau +
                             "', DiaChi=N'" + txtDiaChi.Text +
                             "', SDT=" + txtSDT.Text +
                             ", Anh=@Anh WHERE MaKH=N'" + selectedMaKH + "'";
                db.CapNhatDuLieuWithImage(sql, anh);
                MessageBox.Show("Sửa thành công!");
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== Xóa khách hàng =====
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedMaKH))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng để xóa!");
                    return;
                }

                string sql = "DELETE FROM TaiKhoan WHERE MaKH=N'" + selectedMaKH + "'";
                db.CapNhatDuLieu(sql);
                MessageBox.Show("Xóa thành công!");
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== Tìm kiếm khách hàng =====
        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTenKH.Text.Trim();
            // 🟩 THAY ĐỔI: hiển thị thêm DiaChi, SDT
            string sql = "SELECT MaKH, TenDangNhap, MatKhau, Email, [Giới Tính], DiaChi, SDT FROM TaiKhoan " +
                         "WHERE TenDangNhap LIKE N'%" + keyword + "%'";
            DataTable dt = db.DocBang(sql);
            dgvKhachHang.DataSource = dt;
            ShowAllColumns();
        }

        // ===== Khi click vào dòng DataGridView =====
        private void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                selectedMaKH = row.Cells["MaKH"].Value.ToString();
                txtTenKH.Text = row.Cells["TenDangNhap"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                comboBox_GioiTinh.Text = row.Cells["Giới Tính"].Value.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();


                // 🟩 THÊM: hiển thị DiaChi, SDT
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtSDT.Text = row.Cells["SDT"].Value.ToString();

                string sql = "SELECT Anh FROM TaiKhoan WHERE MaKH=N'" + selectedMaKH + "'";
                DataTable dt = db.DocBang(sql);
                if (dt.Rows.Count > 0 && dt.Rows[0]["Anh"] != DBNull.Value)
                {
                    byte[] imgBytes = (byte[])dt.Rows[0]["Anh"];
                    using (MemoryStream ms = new MemoryStream(imgBytes))
                    {
                        pictureBox_Anh.Image = Image.FromStream(ms);
                    }
                    selectedImagePath = "";
                }
                else
                {
                    pictureBox_Anh.Image = null;
                    selectedImagePath = "";
                }
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e) { }

        private void LoadData()
        {
            // 🟩 THAY ĐỔI: thêm DiaChi, SDT
            string sql = "SELECT MaKH, TenDangNhap, MatKhau, Email, [Giới Tính], DiaChi, SDT FROM TaiKhoan";
            DataTable dt = db.DocBang(sql);
            dgvKhachHang.DataSource = dt;
            ShowAllColumns();
            dgvKhachHang.ClearSelection();
        }

        private void ShowAllColumns()
        {
            if (dgvKhachHang.Columns.Contains("MaKH"))
                dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
            if (dgvKhachHang.Columns.Contains("TenDangNhap"))
                dgvKhachHang.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            if (dgvKhachHang.Columns.Contains("MatKhau"))
                dgvKhachHang.Columns["MatKhau"].HeaderText = "Mật khẩu";
            if (dgvKhachHang.Columns.Contains("Email"))
                dgvKhachHang.Columns["Email"].HeaderText = "Email";
            if (dgvKhachHang.Columns.Contains("Giới Tính"))
                dgvKhachHang.Columns["Giới Tính"].HeaderText = "Giới tính";
            if (dgvKhachHang.Columns.Contains("DiaChi"))
                dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";
            if (dgvKhachHang.Columns.Contains("SDT"))
                dgvKhachHang.Columns["SDT"].HeaderText = "Số điện thoại";
        }

        private void ClearInputs()
        {
            txtTenKH.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();
            comboBox_GioiTinh.SelectedIndex = -1;
            pictureBox_Anh.Image = null;
            selectedImagePath = "";
            selectedMaKH = "";
            GenerateMaKH();
        }

        private string GenerateMaKH()
        {
            string sql = "SELECT MaKH FROM TaiKhoan ORDER BY MaKH DESC";
            DataTable dt = db.DocBang(sql);
            string newMaKH = "KH01";
            if (dt.Rows.Count > 0)
            {
                string lastMaKH = dt.Rows[0]["MaKH"].ToString();
                int number = int.Parse(lastMaKH.Substring(2)) + 1;
                newMaKH = "KH" + number.ToString("00");
            }
            return newMaKH;
        }

        private void panel_Body_Paint_1(object sender, PaintEventArgs e) { }
        private void txtDiaChi_TextChanged(object sender, EventArgs e) { }
        private void txtSDT_TextChanged(object sender, EventArgs e) { }
    }
}
