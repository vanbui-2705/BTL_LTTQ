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

namespace BTLs
{
    public partial class ChiTietHoaDon : Form
    {
        ProcessDataBase pd = new ProcessDataBase();
        byte[] imageBytes = null; // Lưu ảnh tạm
       // private string MaHD;

        public ChiTietHoaDon(string MaHD)
        {
            InitializeComponent();

            HienThiSanPham(MaHD);
        }

        private void HienThiSanPham(string maHD)
        {
            string sql = @"
        SELECT CTHD.MaSP, SP.TenSP, SP.Kieu, CTHD.SoLuong, CTHD.DonGia, SP.Anh
        FROM ChiTietHoaDon CTHD
        JOIN SanPham SP ON CTHD.MaSP = SP.MaSP
        WHERE CTHD.MaHD = @MaHD
    ";

            DataTable dt = pd.DocBang2(sql, new SqlParameter[] { new SqlParameter("@MaHD", maHD) });
            dgvCHiTietHoaDon.DataSource = dt;

            // Ẩn cột ảnh nếu không muốn hiển thị trực tiếp
            if (dgvCHiTietHoaDon.Columns.Contains("Anh"))
                dgvCHiTietHoaDon.Columns["Anh"].Visible = false;
        }

        private void ChiTietHoaDon_Load(object sender, EventArgs e)
        {

        }

        private void panel_botton_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvCHiTietHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCHiTietHoaDon.Rows[e.RowIndex];

                txtMaSP.Text = row.Cells["MaSP"].Value.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
                comboBox_Kieu.Text = row.Cells["Kieu"].Value.ToString();

                // Lấy số lượng và giá từ ChiTietHoaDon
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
                txtGia.Text = row.Cells["DonGia"].Value.ToString();

                // Hiển thị ảnh
                if (row.Cells["Anh"].Value != DBNull.Value)
                {
                    byte[] imgData = (byte[])row.Cells["Anh"].Value;
                    using (MemoryStream ms = new MemoryStream(imgData))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                        imageBytes = imgData;
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                    imageBytes = null;
                }
            }
        }
    }
}
