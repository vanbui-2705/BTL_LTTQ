using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml;
using Excel = Microsoft.Office.Interop.Excel;

namespace BTLs
{
    public partial class Admin : Form
    {
        ProcessDataBase pd = new ProcessDataBase();
        byte[] imageBytes = null; // Lưu ảnh tạm
        private string selectedImagePath = string.Empty;

        public Admin()
        {
            InitializeComponent();

        }

        // === Hiển thị danh sách sản phẩm ===
        private void HienThiSanPham()
        {
            string sql = "SELECT * FROM SanPham";
            dgvSangPham.DataSource = pd.DocBang(sql);

            // Ẩn cột ảnh trong DataGridView
            if (dgvSangPham.Columns.Contains("Anh"))
                dgvSangPham.Columns["Anh"].Visible = false;
        }
        // Khi click vào 1 hàng trong DataGridView
        private void dgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtTenSP_TextChanged(object sender, EventArgs e) { }
        private void txtSoLuong_TextChanged(object sender, EventArgs e) { }
        private void comboBox_Kieu_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtGia_TextChanged(object sender, EventArgs e) { }
        private void pictureBox_Anh_Click(object sender, EventArgs e) { }

        // ===== Thêm dữ liệu =====
        private void btnThem_Click(object sender, EventArgs e)
        {

        }

        // ===== Sửa dữ liệu =====
        private void btnSua_Click(object sender, EventArgs e)
        {

        }

        // ===== Xóa dữ liệu =====
        private void btnXoa_Click(object sender, EventArgs e)
        {

        }

        // ===== Tìm kiếm =====
        private void btnTim_Click(object sender, EventArgs e)
        {

        }


        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HoaDon());
            label.Text = btnHoaDon.Text;
        }

        private void panel_left_Paint(object sender, PaintEventArgs e) { }
        private void panel_top_Paint(object sender, PaintEventArgs e) { }
        private void label_name_Click(object sender, EventArgs e) { }
        private void btnLienLac_Click(object sender, EventArgs e)
        {
            OpenChildForm(new LienLac());
            label.Text = btnLienLac.Text;
        }
        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            this.Hide();
            DangNhap dangNhap = new DangNhap();
            dangNhap.ShowDialog();
            this.Close();
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new KhachHang());
            label.Text = btnKhachHang.Text;
        }

        private void btn_SanPham_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            label.Text = "Sản Phẩm";
        }

        private void label3_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void label_Click(object sender, EventArgs e) { }
        private void Admin_Load(object sender, EventArgs e)
        {
            HienThiSanPham();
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
            panelBody.Controls.Add(chilFrom);
            panelBody.Tag = chilFrom;
            chilFrom.BringToFront();
            chilFrom.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel_Body_Paint(object sender, PaintEventArgs e) { }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void btnAnh_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox_Anh_Click_1(object sender, EventArgs e)
        {

        }

        private void txtSoLuong_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {

        }

        private void txtTenSP_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {

        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox_Kieu_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void dgvSanPham_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void btnTim_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void txtGia_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void panel_Body_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void btnThem_Click_2(object sender, EventArgs e)

        {
            // Kiểm tra TextBox/ComboBox trước khi thêm
            if (string.IsNullOrWhiteSpace(txtMaSP.Text) ||
                string.IsNullOrWhiteSpace(txtTenSP.Text) ||
                string.IsNullOrWhiteSpace(comboBox_Kieu.Text) ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
                string.IsNullOrWhiteSpace(txtGia.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin trước khi thêm sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Dừng việc thêm nếu còn ô trống
            }

            // Kiểm tra xem đã chọn ảnh chưa
            if (string.IsNullOrEmpty(selectedImagePath))
            {
                MessageBox.Show("Vui lòng chọn ảnh cho sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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

        private void btnSua_Click_2(object sender, EventArgs e)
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

        private void btnXoa_Click_2(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE FROM SanPham WHERE MaSP = N'" + txtMaSP.Text + "'";
                pd.CapNhatDuLieu(sql);
                MessageBox.Show("Xóa sản phẩm thành công!");
                HienThiSanPham();
            }
        }

        private void btnTim_Click_2(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM SanPham WHERE TenSP LIKE N'%" + txtTenSP.Text + "%'";
            dgvSangPham.DataSource = pd.DocBang(sql);
        }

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

        private void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // === Khi click vào dòng trong DataGridView, hiển thị dữ liệu lên TextBox ===
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSangPham.Rows[e.RowIndex];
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

        private void txtMaSP_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nếu không phải số và không phải phím Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ngăn ký tự không hợp lệ nhập vào
                MessageBox.Show("Chỉ được nhập số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nếu không phải số và không phải phím Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ngăn ký tự không hợp lệ nhập vào
                MessageBox.Show("Chỉ được nhập số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nếu không phải số và không phải phím Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ngăn ký tự không hợp lệ nhập vào
                MessageBox.Show("Chỉ được nhập số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExportExcel(string path)
        {
            ExcelPackage.License.SetNonCommercialPersonal("YourName"); // Thay "YourName" bằng tên bạn

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Sheet1");

                // Export header
                for (int i = 0; i < dgvSangPham.Columns.Count; i++)
                {
                    ws.Cells[1, i + 1].Value = dgvSangPham.Columns[i].HeaderText;
                    ws.Cells[1, i + 1].Style.Font.Bold = true; // <-- Tô đậm
                }

                // Export data
                for (int i = 0; i < dgvSangPham.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvSangPham.Columns.Count; j++)
                    {
                        ws.Cells[i + 2, j + 1].Value = dgvSangPham.Rows[i].Cells[j].Value?.ToString();
                    }
                }

                // AutoFit columns
                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                // Save to file
                FileInfo fi = new FileInfo(path);
                package.SaveAs(fi);
            }

        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Export Excel";
            saveFileDialog.Filter = "Excel (*.xlsx)|*.xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportExcel(saveFileDialog.FileName);
                    MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Xuất file không thành công!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
