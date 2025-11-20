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
    public partial class QuenMatKhau : Form
    {
        public QuenMatKhau()
        {
            InitializeComponent();
        }

        private void txtEmailDK_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMk_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLayLaiMk_Click(object sender, EventArgs e)
        {
            string email = txtEmailDK.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập email!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._]+@gmail\.com$"))
            {
                MessageBox.Show("Email không đúng định dạng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProcessDataBase db = new ProcessDataBase();
            DataTable dt = db.DocBang($"SELECT * FROM TaiKhoan WHERE Email = N'{email}'");

            if (dt.Rows.Count > 0)
            {
                string mk = dt.Rows[0]["MatKhau"].ToString().Trim();

                //  Gán trực tiếp mật khẩu vào ô txtMk
                txtMk.Text = mk;
            }
            else
            {
                MessageBox.Show("Email không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMk.Clear(); // Xóa ô mật khẩu nếu email sai
            }
        }

        private void QuenMatKhau_Load(object sender, EventArgs e)
        {

        }
    }
}
