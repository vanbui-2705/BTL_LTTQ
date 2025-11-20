using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BTLs
{
    public partial class LienLac : Form
    {
        ProcessDataBase db = new ProcessDataBase();

        public LienLac()
        {
            InitializeComponent();
        }

      

        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void pictureBox11_Click(object sender, EventArgs e) { }

        private void label_DiaChi_Click(object sender, EventArgs e) { }

        private void label_SDT_Click(object sender, EventArgs e) { }

        private void LienLac_Load_1(object sender, EventArgs e)
        {
            try
            {
                // Lấy dữ liệu của tài khoản Admin
                string sql = "SELECT DiaChi, SDT, Anh FROM TaiKhoan WHERE TenDangNhap = N'Admin'";
                DataTable dt = db.DocBang(sql);

                if (dt.Rows.Count > 0)
                {
                    // Gán địa chỉ
                    if (dt.Rows[0]["DiaChi"] != DBNull.Value)
                        label_DiaChi.Text = "Địa chỉ: " + dt.Rows[0]["DiaChi"].ToString();

                    // Gán số điện thoại
                    if (dt.Rows[0]["SDT"] != DBNull.Value)
                        label_SDT.Text = "Số điện thoại: " + dt.Rows[0]["SDT"].ToString();

                    // Gán ảnh
                    if (dt.Rows[0]["Anh"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])dt.Rows[0]["Anh"];
                        using (MemoryStream ms = new MemoryStream(imgBytes))
                        {
                            pictureBox11.Image = Image.FromStream(ms);
                        }
                        pictureBox11.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
                else
                {
                    label_DiaChi.Text = "Không tìm thấy tài khoản Admin!";
                    label_SDT.Text = "";
                    pictureBox11.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin Admin: " + ex.Message);
            }
        }
    }
}
