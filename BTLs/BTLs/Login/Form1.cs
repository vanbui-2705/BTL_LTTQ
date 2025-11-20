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
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void linkLabel_QuênMk_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            QuenMatKhau quenMatKhau = new QuenMatKhau();
            quenMatKhau.ShowDialog();
        }

        private void linkLabel_DangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tendn = txtTenDN.Text.Trim();
            string matkhau = txtMk.Text.Trim();

            // 1. Kiểm tra rỗng
            if (string.IsNullOrEmpty(tendn) || string.IsNullOrEmpty(matkhau))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra mật khẩu hợp lệ
            if (!Regex.IsMatch(matkhau, "^[a-z0-9]{6,24}$"))
            {
                MessageBox.Show("Mật khẩu phải gồm 6–24 ký tự, chỉ gồm chữ thường và số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProcessDataBase db = new ProcessDataBase();

            // 3. Truy vấn database
            // Sử dụng N'...' để hỗ trợ Unicode trong SQL Server
            string sql = $"SELECT * FROM TaiKhoan WHERE TenDangNhap = N'{tendn}' AND MatKhau = N'{matkhau}'";
            DataTable dt = db.DocBang(sql);

            if (dt.Rows.Count > 0)
            {
                 DataRow row = dt.Rows[0];
                string tenDangNhapTuDB = row["TenDangNhap"].ToString();

                // 3. Phân quyền Admin/User (ĐÚNG THEO YÊU CẦU CỦA BẠN)
                bool isAdmin = false;
                if (row["is_admin"] != DBNull.Value)
                {
                    isAdmin = Convert.ToBoolean(row["is_admin"]);
                }

                this.Hide();

                if (isAdmin) // Nếu is_admin = 1 (hoặc true)
                {
                    // Mở form Admin
                    Admin adminForm = new Admin();
                    adminForm.ShowDialog();
                }
                else
                {
                    // Mở form User
                    Home1 home = new Home1(tenDangNhapTuDB); // Gửi tên đăng nhập sang form Home
                    home.ShowDialog();
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu sai!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void txtTenDN_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMk_TextChanged(object sender, EventArgs e)
        {

        }

        private void DangNhap_Load(object sender, EventArgs e)
        {

        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            this.Hide();

            DangKy dangky = new DangKy();
            dangky.ShowDialog();

            this.Close();
        }
    }
}
