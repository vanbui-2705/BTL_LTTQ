using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BTLs
{
    public partial class Admin : Form
    {
        ProcessDataBase pd = new ProcessDataBase(); // Kết nối CSDL
        byte[] imageBytes = null; // Lưu ảnh tạm

        public Admin()
        {
            InitializeComponent();
        }

 
      

        // === Hiển thị danh sách sản phẩm ===
        private void HienThiSanPham()
        {
            string sql = "SELECT * FROM SanPham";
            dgvKhachHang.DataSource = pd.DocBang(sql);

            // Ẩn cột ảnh trong DataGridView
            if (dgvKhachHang.Columns.Contains("Anh"))
                dgvKhachHang.Columns["Anh"].Visible = false;
        }

       


        // Giữ nguyên các hàm gốc trống
        private void txtTenSP_TextChanged(object sender, EventArgs e) { }
        private void comboBox_Kieu_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtSoLuong_TextChanged(object sender, EventArgs e) { }
        private void txtGia_TextChanged(object sender, EventArgs e) { }
        private void pictureBox_Anh_Click(object sender, EventArgs e) { }
        private void panel_Body_Paint(object sender, PaintEventArgs e) { }
        private void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        // Các phần menu điều hướng gốc
        private void btn_SanPham_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            label.Text = "Sản Phẩm";
        }

        private Form currentFormChild;
        private void OpenChildForm(Form chilFrom)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = chilFrom;
            chilFrom.TopLevel = false;
            chilFrom.FormBorderStyle = FormBorderStyle.None;
            chilFrom.Dock = DockStyle.Fill;
            panel_Body.Controls.Add(chilFrom);
            panel_Body.Tag = chilFrom;
            chilFrom.BringToFront();
            chilFrom.Show();
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new KhachHang());
            label.Text = btnKhachHang.Text;
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HoaDon());
            label.Text = btnHoaDon.Text;
        }

        private void btnLienLac_Click(object sender, EventArgs e)
        {
            OpenChildForm(new LienLac());
            label.Text = btnLienLac.Text;
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            DangNhap dangNhap = new DangNhap();
            dangNhap.ShowDialog();
            this.Close();
        }

        // === Nút Thêm sản phẩm ===
        private void btnThem_Click_1(object sender, EventArgs e)
        {
            string sql = "INSERT INTO SanPham (MaSP, TenSP, Kieu, SoLuong, Gia, Anh) VALUES (@MaSP, @TenSP, @Kieu, @SoLuong, @Gia, @Anh)";

            using (SqlConnection conn = new SqlConnection(pd.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text);
                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text);
                    cmd.Parameters.AddWithValue("@Kieu", comboBox_Kieu.Text);
                    cmd.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text);
                    cmd.Parameters.AddWithValue("@Gia", txtGia.Text);
                    cmd.Parameters.Add("@Anh", SqlDbType.VarBinary).Value = (object)imageBytes ?? DBNull.Value;
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Thêm sản phẩm thành công!");
            HienThiSanPham();
        }

        // === Nút Sửa sản phẩm ===
        private void btnSua_Click_1(object sender, EventArgs e)
        {
            string sql = "UPDATE SanPham SET TenSP=@TenSP, Kieu=@Kieu, SoLuong=@SoLuong, Gia=@Gia, Anh=@Anh WHERE MaSP=@MaSP";

            using (SqlConnection conn = new SqlConnection(pd.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text);
                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text);
                    cmd.Parameters.AddWithValue("@Kieu", comboBox_Kieu.Text);
                    cmd.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text);
                    cmd.Parameters.AddWithValue("@Gia", txtGia.Text);
                    cmd.Parameters.Add("@Anh", SqlDbType.VarBinary).Value = (object)imageBytes ?? DBNull.Value;
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Sửa sản phẩm thành công!");
            HienThiSanPham();
        }

        // === Nút Xóa sản phẩm ===
        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE FROM SanPham WHERE MaSP = N'" + txtMaSP.Text + "'";
                pd.CapNhatDuLieu(sql);
                MessageBox.Show("Xóa sản phẩm thành công!");
                HienThiSanPham();
            }
        }

        // === Nút Tìm kiếm theo tên sản phẩm ===
        private void btnTim_Click_1(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM SanPham WHERE TenSP LIKE N'%" + txtTenSP.Text + "%'";
            dgvKhachHang.DataSource = pd.DocBang(sql);
        }

        private void Admin_Load_1(object sender, EventArgs e)
        {
            HienThiSanPham();
        }

        // === Khi click vào dòng trong DataGridView, hiển thị dữ liệu lên TextBox ===

        private void dgvKhachHang_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // === Khi click vào dòng trong DataGridView, hiển thị dữ liệu lên TextBox ===
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                txtMaSP.Text = row.Cells["MaSP"].Value.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
                comboBox_Kieu.Text = row.Cells["Kieu"].Value.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
                txtGia.Text = row.Cells["Gia"].Value.ToString();

                // Hiển thị ảnh nếu có
                if (row.Cells["Anh"].Value != DBNull.Value)
                {
                    byte[] imgData = (byte[])row.Cells["Anh"].Value;
                    using (MemoryStream ms = new MemoryStream(imgData))
                    {
                        pictureBox_Anh.Image = Image.FromStream(ms);
                        imageBytes = imgData;
                    }
                }
                else
                {
                    pictureBox_Anh.Image = null;
                    imageBytes = null;
                }
            }
        }

        // === Chọn ảnh sản phẩm ===
        private void btnAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn ảnh sản phẩm";
            ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox_Anh.Image = Image.FromFile(ofd.FileName);
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBox_Anh.Image.Save(ms, pictureBox_Anh.Image.RawFormat);
                    imageBytes = ms.ToArray();
                }
            }
        }

        private void label_Click(object sender, EventArgs e)
        {

        }
    }
}
