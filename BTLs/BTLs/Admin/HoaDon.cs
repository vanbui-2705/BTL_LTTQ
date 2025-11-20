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
    public partial class HoaDon : Form
    {
        ProcessDataBase pd = new ProcessDataBase();
        public HoaDon()
        {
            InitializeComponent();

            // Hiển thị ngày hiện tại mặc định
            dateTimePicker1.Value = DateTime.Now;

            // Load dữ liệu hóa đơn vào DataGridView
            HienThiSanPham();
        }
        // === Hiển thị danh sách sản phẩm ===
        private void HienThiSanPham()
        {
            string sql = "SELECT * FROM HoaDon";
            dgvHoaDon.DataSource = pd.DocBang(sql);

            // Ẩn cột ảnh trong DataGridView
            if (dgvHoaDon.Columns.Contains("Anh"))
                dgvHoaDon.Columns["Anh"].Visible = false;
        }

        private void panel_Body_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel_left_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {

        }

        private void txtMaHD_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtThanhTien_TextChanged(object sender, EventArgs e)
        {

        }
        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];

                txtMaHD.Text = row.Cells["MaHD"].Value.ToString();
                txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
                txtTongTien.Text = row.Cells["TongTien"].Value.ToString();

                // Nếu có NgayLap, hiển thị; nếu NULL thì hiển thị ngày hiện tại
                if (row.Cells["NgayLap"].Value != DBNull.Value)
                    dateTimePicker1.Value = Convert.ToDateTime(row.Cells["NgayLap"].Value);
                else
                    dateTimePicker1.Value = DateTime.Now;
            }
        }



        private void btnThem_Click(object sender, EventArgs e)
        {// Kiểm tra TextBox/ComboBox
            if (string.IsNullOrWhiteSpace(txtMaHD.Text) ||
                string.IsNullOrWhiteSpace(txtMaKH.Text) ||
                string.IsNullOrWhiteSpace(txtTongTien.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Dừng thao tác nếu còn trống
            }

            // Kiểm tra MaKH có tồn tại trong bảng TaiKhoan
            using (SqlConnection conn = new SqlConnection(pd.ConnectionString))
            {
                conn.Open();

                string checkMaKH = "SELECT COUNT(*) FROM TaiKhoan WHERE MaKH = @MaKH";
                using (SqlCommand cmdCheck = new SqlCommand(checkMaKH, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@MaKH", txtMaKH.Text);
                    int count = (int)cmdCheck.ExecuteScalar();
                    if (count == 0)
                    {
                        MessageBox.Show("Mã khách hàng không tồn tại trong hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Dừng thao tác thêm
                    }
                }

                // Thêm hóa đơn
                string sql = "INSERT INTO HoaDon (MaHD, MaKH, NgayLap, TongTien) " +
                             "VALUES (@MaHD, @MaKH, @NgayLap, @TongTien)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // Sinh MaHD duy nhất (ví dụ theo thời gian)
                    string maHD = "HD_" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    // Thêm tham số
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text);
                    cmd.Parameters.AddWithValue("@NgayLap", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@TongTien", int.Parse(txtTongTien.Text));

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Thêm hóa đơn thành công!");

            // Load lại DataGridView
            HienThiSanPham();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE HoaDon SET MaKH=@MaKH, NgayLap=@NgayLap, TongTien=@TongTien WHERE MaHD=@MaHD";

            using (SqlConnection conn = new SqlConnection(pd.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // Tham số
                    cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text); // khóa chính, xác định dòng cần sửa
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text);
                    cmd.Parameters.AddWithValue("@NgayLap", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@TongTien", int.Parse(txtTongTien.Text));

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Cập nhật hóa đơn thành công!");

            // Load lại dữ liệu DataGridView
            HienThiSanPham() ;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa Hoá Đơn này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE FROM HoaDon WHERE MaHD = N'" + txtMaHD.Text + "'";
                pd.CapNhatDuLieu(sql);
                MessageBox.Show("Xóa Hoá Đơn thành công!");
                HienThiSanPham();
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM HoaDon WHERE TenSP LIKE N'%" + txtMaHD.Text + "%'";
            dgvHoaDon.DataSource = pd.DocBang(sql);
        }

        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            string MaHD = txtMaHD.Text.Trim();

            ChiTietHoaDon chiTietHoaDon = new ChiTietHoaDon(MaHD);
            chiTietHoaDon.ShowDialog();
        }

        private void txtTongTien_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nếu không phải số và không phải phím Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ngăn ký tự không hợp lệ nhập vào
                MessageBox.Show("Chỉ được nhập số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void HoaDon_Load(object sender, EventArgs e)
        {

        }

        private void ExportExcel(string path)
        {
            ExcelPackage.License.SetNonCommercialPersonal("YourName"); // Thay "YourName" bằng tên bạn

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Sheet1");

                // Export header
                for (int i = 0; i < dgvHoaDon.Columns.Count; i++)
                {
                    ws.Cells[1, i + 1].Value = dgvHoaDon.Columns[i].HeaderText;
                    ws.Cells[1, i + 1].Style.Font.Bold = true; // <-- Tô đậm
                }

                // Export data
                for (int i = 0; i < dgvHoaDon.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvHoaDon.Columns.Count; j++)
                    {
                        ws.Cells[i + 2, j + 1].Value = dgvHoaDon.Rows[i].Cells[j].Value?.ToString();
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
