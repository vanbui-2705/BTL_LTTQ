using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using OfficeOpenXml;
using Excel = Microsoft.Office.Interop.Excel;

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

        private void panel_Body_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtTenSP_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox_Kieu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {

        }

        // ===== Thêm phần cần thêm =====

        private void pictureBox_Anh_Click(object sender, EventArgs e)
        {
            
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
           
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            
        }

        private void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }


        

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenKH.Text) || string.IsNullOrEmpty(txtMatKhau.Text) || string.IsNullOrEmpty(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!checkMatKhau(txtMatKhau.Text))
            {
                MessageBox.Show("Mật khẩu phải từ 6-24 ký tự, chỉ gồm chữ thường và số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (!checkEmail(txtEmail.Text))
            {
                MessageBox.Show("Email không đúng định dạng gmail!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Sinh mã khách hàng tự động
                string maKH = GenerateMaKH();

                // Ảnh (nếu có)
                byte[] anh = null;
                if (!string.IsNullOrEmpty(selectedImagePath))
                    anh = File.ReadAllBytes(selectedImagePath);

                // SQL với tham số cho ảnh
                string sql = "INSERT INTO TaiKhoan(MaKH, TenDangNhap, MatKhau, Email, [Giới Tính], DiaChi, SDT, Anh) " +
                             "VALUES(@MaKH, @TenDangNhap, @MatKhau, @Email, @GioiTinh, @DiaChi, @SDT, @Anh)";

                using (SqlConnection conn = new SqlConnection(db.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", maKH);
                        cmd.Parameters.AddWithValue("@TenDangNhap", txtTenKH.Text);
                        cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text);
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@GioiTinh", comboBox_GioiTinh.Text);
                        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);

                        // SDT có thể để NULL nếu không nhập
                        if (int.TryParse(txtSDT.Text, out int sdt))
                            cmd.Parameters.AddWithValue("@SDT", sdt);
                        else
                            cmd.Parameters.AddWithValue("@SDT", DBNull.Value);

                        // Ảnh
                        cmd.Parameters.Add("@Anh", SqlDbType.VarBinary).Value = (object)anh ?? DBNull.Value;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm tài khoản thành công!");
                LoadData();      // nạp lại dữ liệu vào DataGridView
                ClearInputs();   // xóa dữ liệu nhập
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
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

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedMaKH))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng để sửa!");
                    return;
                }

                // Ảnh mới (nếu có)
                byte[] anh = null;
                if (!string.IsNullOrEmpty(selectedImagePath))
                    anh = File.ReadAllBytes(selectedImagePath);

                string sql = "UPDATE TaiKhoan SET " +
                             "TenDangNhap=@TenDangNhap, " +
                             "Email=@Email, " +
                             "[Giới Tính]=@GioiTinh, " +
                             "MatKhau=@MatKhau, " +
                             "DiaChi=@DiaChi, " +
                             "SDT=@SDT, " +
                             "Anh=@Anh " +
                             "WHERE MaKH=@MaKH";

                using (SqlConnection conn = new SqlConnection(db.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", selectedMaKH);
                        cmd.Parameters.AddWithValue("@TenDangNhap", txtTenKH.Text);
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@GioiTinh", comboBox_GioiTinh.Text);
                        cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text);
                        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);

                        if (int.TryParse(txtSDT.Text, out int sdt))
                            cmd.Parameters.AddWithValue("@SDT", sdt);
                        else
                            cmd.Parameters.AddWithValue("@SDT", DBNull.Value);

                        cmd.Parameters.Add("@Anh", SqlDbType.VarBinary).Value = (object)anh ?? DBNull.Value;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sửa thông tin khách hàng thành công!");
                LoadData();     // Nạp lại dữ liệu DataGridView
                ClearInputs();  // Xóa dữ liệu nhập
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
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

        private void btnTim_Click_1(object sender, EventArgs e)
        {
            string keyword = txtTenKH.Text.Trim();
            // 🟩 THAY ĐỔI: hiển thị thêm DiaChi, SDT
            string sql = "SELECT MaKH, TenDangNhap, MatKhau, Email, [Giới Tính], DiaChi, SDT FROM TaiKhoan " +
                         "WHERE TenDangNhap LIKE N'%" + keyword + "%'";
            DataTable dt = db.DocBang(sql);
            dgvKhachHang.DataSource = dt;
            ShowAllColumns();
        }

        private void dgvKhachHang_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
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

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void KhachHang_Load(object sender, EventArgs e)
        {

        }

        public bool checkMatKhau(string mk)// check mk 
        {
            return Regex.IsMatch(mk, "^[a-z0-9]{6,24}$");
        }

        public bool checkEmail(string email)//check Email
        {
            return Regex.IsMatch(email, @"^[a-zA-Z0-9._]+@gmail\.com$");
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nếu không phải số và không phải phím Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ngăn ký tự không hợp lệ nhập vào
                MessageBox.Show("Chỉ được nhập số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }




        private void ExportExcel(string path)
        {
            ExcelPackage.License.SetNonCommercialPersonal("YourName"); // Thay "YourName" bằng tên bạn

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Sheet1");

                // Export header
                for (int i = 0; i < dgvKhachHang.Columns.Count; i++)
                {
                    ws.Cells[1, i + 1].Value = dgvKhachHang.Columns[i].HeaderText;
                    ws.Cells[1, i + 1].Style.Font.Bold = true; // <-- Tô đậm
                }

                // Export data
                for (int i = 0; i < dgvKhachHang.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvKhachHang.Columns.Count; j++)
                    {
                        ws.Cells[i + 2, j + 1].Value = dgvKhachHang.Rows[i].Cells[j].Value?.ToString();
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

        /*private void ImportExcel(string path)
        {
            // EPPlus 8+ yêu cầu dùng thuộc tính tĩnh ExcelPackage.License
            ExcelPackage.License = LicenseContext.NonCommercial;

            FileInfo fileInfo = new FileInfo(path);
            if (!fileInfo.Exists)
            {
                MessageBox.Show("File không tồn tại!");
                return;
            }

            using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets[0];
                DataTable dataTable = new DataTable();

                for (int i = excelWorksheet.Dimension.Start.Column; i <= excelWorksheet.Dimension.End.Column; i++)
                {
                    object columnName = excelWorksheet.Cells[1, i].Value;
                    dataTable.Columns.Add(columnName != null ? columnName.ToString() : "Column" + i);
                }

                for (int i = excelWorksheet.Dimension.Start.Row + 1; i <= excelWorksheet.Dimension.End.Row; i++)
                {
                    DataRow dataRow = dataTable.NewRow();
                    for (int j = excelWorksheet.Dimension.Start.Column; j <= excelWorksheet.Dimension.End.Column; j++)
                    {
                        object cellValue = excelWorksheet.Cells[i, j].Value;
                        dataRow[j - 1] = cellValue != null ? cellValue.ToString() : "";
                    }
                    dataTable.Rows.Add(dataRow);
                }

                dgvKhachHang.DataSource = dataTable;
            }
        }
        
        */

    }
}
