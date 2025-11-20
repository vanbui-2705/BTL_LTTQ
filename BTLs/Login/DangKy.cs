using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTLs
{
    public partial class DangKy : Form
    {
        public DangKy()
        {
            InitializeComponent();
        }

        public bool checkMatKhau(string mk)// check mk 
        {
            return Regex.IsMatch(mk, "^[a-z0-9]{6,24}$");
        }

        public bool checkEmail(string email)//check Email
        {
            return Regex.IsMatch(email, @"^[a-zA-Z0-9._]+@gmail\.com$");
        }
        private void DangKy_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
           
        }



        private void txtTenDN_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMk_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtXacNhanMk_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            this.Hide();

            DangNhap dangNhap = new DangNhap();
            dangNhap.ShowDialog();

            this.Close();
        }

        private void btnDangKy_Click_1(object sender, EventArgs e)
        {
            string tendn = txtTenDN.Text.Trim();
            string matkhau = txtMk.Text.Trim();
            string xacNhanMk = txtXacNhanMk.Text.Trim();
            string email = txtEmail.Text.Trim();


            if (string.IsNullOrEmpty(tendn) || string.IsNullOrEmpty(matkhau) ||
                string.IsNullOrEmpty(xacNhanMk) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!checkMatKhau(matkhau))
            {
                MessageBox.Show("Mật khẩu phải từ 6-24 ký tự, chỉ gồm chữ thường và số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matkhau != xacNhanMk)
            {
                MessageBox.Show("Xác nhận mật khẩu không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!checkEmail(email))
            {
                MessageBox.Show("Email không đúng định dạng gmail!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProcessDataBase db = new ProcessDataBase();

            // Kiểm tra tên đăng nhập đã tồn tại chưa
            DataTable dt1 = db.DocBang($"SELECT * FROM TaiKhoan WHERE TenDangNhap = N'{tendn}'");
            if (dt1.Rows.Count > 0)
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra email đã đăng ký chưa
            DataTable dt2 = db.DocBang($"SELECT * FROM TaiKhoan WHERE Email = N'{email}'");
            if (dt2.Rows.Count > 0)
            {
                MessageBox.Show("Email này đã đăng ký tài khoản khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🟢 TẠO MÃ KHÁCH HÀNG TỰ ĐỘNG (KH01, KH02, ...)
            DataTable dtMa = db.DocBang("SELECT TOP 1 MaKH FROM TaiKhoan ORDER BY MaKH DESC");
            string maKH = "KH01"; // mặc định nếu chưa có ai

            if (dtMa.Rows.Count > 0)
            {
                string maCu = dtMa.Rows[0]["MaKH"].ToString().Trim();
                int so = int.Parse(maCu.Substring(2)) + 1;
                maKH = "KH" + so.ToString("00");
            }

            // 🟢 Thêm vào CSDL
            db.CapNhatDuLieu($"INSERT INTO TaiKhoan (MaKH, TenDangNhap, MatKhau, Email) VALUES (N'{maKH}', N'{tendn}', N'{matkhau}', N'{email}')");

            MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtTenDN.Clear();
            txtMk.Clear();
            txtXacNhanMk.Clear();
            txtEmail.Clear();
        }

        private void btnDangNhap_Click_1(object sender, EventArgs e)
        {
            this.Hide();

            DangNhap dangNhap = new DangNhap();
            dangNhap.ShowDialog();

            this.Close();
        }

        private void txtEmail_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
