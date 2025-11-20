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

            if (string.IsNullOrEmpty(tendn) || string.IsNullOrEmpty(matkhau))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(matkhau, "^[a-z0-9]{6,24}$"))
            {
                MessageBox.Show("Mật khẩu phải gồm 6–24 ký tự, chỉ gồm chữ thường và số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProcessDataBase db = new ProcessDataBase();
            DataTable dt = db.DocBang($"SELECT * FROM TaiKhoan WHERE TenDangNhap = N'{tendn}' AND MatKhau = N'{matkhau}'");

            if (dt.Rows.Count > 0)
            {
                this.Hide();

                // Nếu tên đăng nhập là "Admin" (không phân biệt chữ hoa/chữ thường)
                if (tendn.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    // Admin adminForm = new Admin();
                    //adminForm.ShowDialog();

                    Admin adminFrom = new Admin();
                    adminFrom.ShowDialog();
                }
                else
                {
                    Home home = new Home(tendn);
                    home.ShowDialog();
                    //Home home = new Home();
                    //home.ShowDialog();
                    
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
