using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
//using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTLs
{
    public partial class Home1 : Form
    {
        ProcessDataBase db = new ProcessDataBase();

        private string tenDangNhap;

        private string maHoaDonTam = "HD_TAM";
        public Home1(string tenDN)
        {
            InitializeComponent();
            tenDangNhap = tenDN;

            //  OpenChildForm(new TrangChu());
            //  label1.Text = "Home";

            OpenChildForm(new TrangChu());

            label1.Text = "Home";
        }

        private void Home_Load(object sender, EventArgs e)
        {
            label_name.Text = tenDangNhap;
          //  LoadSanPham();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Girl());
            label1.Text = btnGirl.Text;

           
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            DangNhap dangNhap = new DangNhap();
            dangNhap.ShowDialog();
            this.Close();
        }

       /* private void LoadSanPham()
        {
            
            DataTable dt = db.DocBang("SELECT * FROM SanPham");

            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Padding = new Padding(8);

            int margin = 10;
            int numPerRow = 5;
            int panelHeight = 240;
            int panelWidth = 160;

            foreach (DataRow row in dt.Rows)
            {
                // Kiểm tra số lượng
                int soLuong = 0;
                if (row["SoLuong"] != DBNull.Value)
                    soLuong = Convert.ToInt32(row["SoLuong"]);

                if (soLuong <= 0)
                    continue; // bỏ qua sản phẩm có số lượng <= 0

                // Tạo panel chứa thông tin sản phẩm
                Panel pnl = new Panel();
                pnl.Size = new Size(panelWidth, panelHeight); // thiết lập kích thước panel
                pnl.Margin = new Padding(margin);             // khoảng cách giữa các panel
                pnl.BackColor = SystemColors.ControlLightLight; // màu nền của panel

                // Tạo PictureBox để hiển thị ảnh sản phẩm
                PictureBox pic = new PictureBox();
                pic.Size = new Size(panelWidth - 20, 140);   // chiều rộng ảnh nhỏ hơn panel để có padding
                pic.Location = new Point(10, 10);           // vị trí ảnh bên trong panel
                pic.SizeMode = PictureBoxSizeMode.StretchImage; // ảnh co giãn vừa panel



                // Nếu có ảnh trong database, chuyển byte[] sang Image
                if (row["Anh"] != DBNull.Value)
                {
                    try
                    {
                        byte[] bytes = (byte[])row["Anh"];
                        using (MemoryStream ms = new MemoryStream(bytes))
                        {
                            pic.Image = Image.FromStream(ms);  // gán ảnh cho PictureBox
                        }
                    }
                    catch
                    {
                        // Nếu ảnh lỗi, hiển thị nền màu xám
                        pic.BackColor = Color.LightGray;
                    }
                }
                else
                {
                    // Nếu không có ảnh, hiển thị nền màu xám
                    pic.BackColor = Color.LightGray;
                }

                // Tạo Label hiển thị tên sản phẩm
                Label lblTen = new Label();
                lblTen.Text = row["TenSP"].ToString();            // lấy tên sản phẩm từ DataRow
                lblTen.AutoSize = false;                          // tắt AutoSize để chỉnh kích thước
                lblTen.Size = new Size(panelWidth - 20, 25);      // chiều rộng bằng panel trừ padding
                lblTen.TextAlign = ContentAlignment.MiddleCenter; // canh giữa text
                lblTen.Font = new Font("Century Gothic", 12, FontStyle.Bold); // font chữ
                lblTen.Location = new Point(10, 155);             // vị trí bên trong panel
                lblTen.ForeColor = Color.Black;

                // Tạo Label hiển thị giá sản phẩm
                Label lblGia = new Label();
                lblGia.Text = string.Format("{0:N0} VND", row["Gia"]); // format giá
                lblGia.ForeColor = Color.Red;                  // màu chữ
                lblGia.AutoSize = false;
                lblGia.Size = new Size(panelWidth - 20, 25);
                lblGia.TextAlign = ContentAlignment.MiddleCenter;
                lblGia.Location = new Point(10, 185);

                // Tạo nút Mua sản phẩm
                // Nút thêm vào giỏ
                Button btnMua = new Button();
                btnMua.Text = "Thêm Vào Giỏ";
                btnMua.Size = new Size(100, 50);
                btnMua.Location = new Point((panelWidth - btnMua.Width) / 2, panelHeight - 40);
                btnMua.BackColor = ColorTranslator.FromHtml("#413E3E");
                btnMua.FlatStyle = FlatStyle.Flat;
                btnMua.FlatAppearance.BorderSize = 0;
                btnMua.ForeColor = Color.White;
                btnMua.Font = new Font("Segoe UI", 9, FontStyle.Bold);



                btnMua.Click += (s, e) =>
                {
                    try
                    {
                        ProcessDataBase db = new ProcessDataBase();

                        // 1. Kiểm tra hóa đơn tạm
                        string checkHoaDon = "SELECT COUNT(*) FROM HoaDon WHERE MaHD = @MaHD";
                        SqlParameter[] checkParams = { new SqlParameter("@MaHD", maHoaDonTam) };
                        DataTable dtCheck = db.DocBang2(checkHoaDon, checkParams);

                        if (Convert.ToInt32(dtCheck.Rows[0][0]) == 0)
                        {
                            // Tạo hóa đơn tạm
                            string insertHoaDon = "INSERT INTO HoaDon (MaHD, NgayLap, MaKH) VALUES (@MaHD, GETDATE(), NULL)";
                            SqlParameter[] insertParams = { new SqlParameter("@MaHD", maHoaDonTam) };
                            db.CapNhat(insertHoaDon, insertParams);
                        }

                        // 2. Lấy thông tin sản phẩm
                        string maSP = row["MaSP"].ToString().Trim();
                        string tenSP = row["TenSP"].ToString().Trim();
                        int donGia = Convert.ToInt32(row["Gia"]);

                        // 3. Kiểm tra sản phẩm trong hóa đơn tạm
                        string checkSP = "SELECT * FROM ChiTietHoaDon WHERE MaHD=@MaHD AND MaSP=@MaSP";
                        SqlParameter[] paramSP = 
                        {
                            new SqlParameter("@MaHD", maHoaDonTam),new SqlParameter("@MaSP", maSP) 
                        };

                        DataTable dtSP = db.DocBang2(checkSP, paramSP);

                        if (dtSP.Rows.Count > 0)
                        {
                            // đã có -> tăng số lượng
                            string updateQuery = "UPDATE ChiTietHoaDon SET SoLuong = SoLuong + 1 WHERE MaHD=@MaHD AND MaSP=@MaSP";
                            SqlParameter[] updateParams = 
                            {
                                new SqlParameter("@MaHD", maHoaDonTam),new SqlParameter("@MaSP", maSP)
                             };
                            db.CapNhat(updateQuery, updateParams);
                        }
                        else
                        {
                            // chưa có -> insert mới
                            string insertQuery = "INSERT INTO ChiTietHoaDon (MaHD, MaSP, TenSP, SoLuong, DonGia) " +
                                                 "VALUES (@MaHD, @MaSP, @TenSP, 1, @DonGia)";
                            SqlParameter[] insertChiTietParams = 
                            {
                                new SqlParameter("@MaHD", maHoaDonTam),
                                new SqlParameter("@MaSP", maSP),new SqlParameter("@TenSP", tenSP), new SqlParameter("@DonGia", donGia)
                            };
                            db.CapNhat(insertQuery, insertChiTietParams);
                        }

                        MessageBox.Show("✅ Đã thêm vào giỏ: " + tenSP, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi thêm vào giỏ: " + ex.Message);
                    }
                };






                // Hiệu ứng hover
                btnMua.MouseEnter += (s, e) =>
                {
                    btnMua.BackColor = Color.White;
                    btnMua.ForeColor = Color.Black;
                };

                btnMua.MouseLeave += (s, e) =>
                {
                    btnMua.BackColor = ColorTranslator.FromHtml("#413E3E");
                    btnMua.ForeColor = Color.White;
                };



                // Thêm các control vào panel
                pnl.Controls.Add(pic);
                pnl.Controls.Add(lblTen);
                pnl.Controls.Add(lblGia);
                pnl.Controls.Add(btnMua);

                // Thêm panel vào FlowLayoutPanel
                flowLayoutPanel1.Controls.Add(pnl);
            }
        }
        */
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
          // string tuKhoa = txtTimKiem.Text.Trim();
          // LoadSanPhamTheoTen(tuKhoa);
        }


      /*  private void LoadSanPhamTheoTen(string tenSP)
        {
            ProcessDataBase db = new ProcessDataBase();
            // Dùng LIKE để tìm các sản phẩm chứa từ khóa
            string query = "SELECT * FROM SanPham WHERE TenSP LIKE @ten";
            SqlParameter param = new SqlParameter("@ten", "%" + tenSP + "%");
            DataTable dt = db.DocBang1(query, param); // Cần sửa hàm DocBang để nhận parameter

            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Padding = new Padding(8);

            int margin = 10;
            int panelHeight = 240;
            int panelWidth = 160;

            foreach (DataRow row in dt.Rows)
            {
                int soLuong = 0;
                if (row["SoLuong"] != DBNull.Value)
                    soLuong = Convert.ToInt32(row["SoLuong"]);
                if (soLuong <= 0) continue;

                Panel pnl = new Panel();
                pnl.Size = new Size(panelWidth, panelHeight);
                pnl.Margin = new Padding(margin);
                pnl.BackColor = SystemColors.ControlLightLight;

                PictureBox pic = new PictureBox();
                pic.Size = new Size(panelWidth - 20, 140);
                pic.Location = new Point(10, 10);
                pic.SizeMode = PictureBoxSizeMode.StretchImage;

                if (row["Anh"] != DBNull.Value)
                {
                    try
                    {
                        byte[] bytes = (byte[])row["Anh"];
                        using (MemoryStream ms = new MemoryStream(bytes))
                        {
                            pic.Image = Image.FromStream(ms);
                        }
                    }
                    catch
                    {
                        pic.BackColor = Color.LightGray;
                    }
                }
                else
                {
                    pic.BackColor = Color.LightGray;
                }

                Label lblTen = new Label();
                lblTen.Text = row["TenSP"].ToString();
                lblTen.AutoSize = false;
                lblTen.Size = new Size(panelWidth - 20, 25);
                lblTen.TextAlign = ContentAlignment.MiddleCenter;
                lblTen.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                lblTen.Location = new Point(10, 155);
                lblTen.ForeColor = Color.Black;

                Label lblGia = new Label();
                lblGia.Text = string.Format("{0:N0} VND", row["Gia"]);
                lblGia.ForeColor = Color.Black;
                lblGia.AutoSize = false;
                lblGia.Size = new Size(panelWidth - 20, 25);
                lblGia.TextAlign = ContentAlignment.MiddleCenter;
                lblGia.Location = new Point(10, 185);

                Button btnMua = new Button();
                btnMua.Text = "Thêm Vào Giỏ";
                btnMua.Size = new Size(100, 50);
                btnMua.Location = new Point((panelWidth - btnMua.Width) / 2, panelHeight - 40);
                btnMua.BackColor = ColorTranslator.FromHtml("#413E3E");
                btnMua.FlatStyle = FlatStyle.Flat;
                btnMua.FlatAppearance.BorderSize = 0;
                btnMua.ForeColor = Color.White;
                btnMua.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                btnMua.Click += (s, e) =>
                {
                    try
                    {
                       

                        // 1. Kiểm tra hóa đơn tạm
                        string checkHoaDon = "SELECT COUNT(*) FROM HoaDon WHERE MaHD = @MaHD";
                        SqlParameter[] checkParams = { new SqlParameter("@MaHD", maHoaDonTam) };
                        DataTable dtCheck = db.DocBang2(checkHoaDon, checkParams);

                        if (Convert.ToInt32(dtCheck.Rows[0][0]) == 0)
                        {
                            // Tạo hóa đơn tạm
                            string insertHoaDon = "INSERT INTO HoaDon (MaHD, NgayLap, MaKH) VALUES (@MaHD, GETDATE(), NULL)";
                            SqlParameter[] insertParams = { new SqlParameter("@MaHD", maHoaDonTam) };
                            db.CapNhat(insertHoaDon, insertParams);
                        }

                        // 2. Lấy thông tin sản phẩm
                        string maSP = row["MaSP"].ToString().Trim();
                               tenSP = row["TenSP"].ToString().Trim();
                        int donGia = Convert.ToInt32(row["Gia"]);

                        // 3. Kiểm tra sản phẩm trong hóa đơn tạm
                        string checkSP = "SELECT * FROM ChiTietHoaDon WHERE MaHD=@MaHD AND MaSP=@MaSP";
                        SqlParameter[] paramSP =
                        {
                            new SqlParameter("@MaHD", maHoaDonTam),new SqlParameter("@MaSP", maSP)
                        };

                        DataTable dtSP = db.DocBang2(checkSP, paramSP);

                        if (dtSP.Rows.Count > 0)
                        {
                            // đã có -> tăng số lượng
                            string updateQuery = "UPDATE ChiTietHoaDon SET SoLuong = SoLuong + 1 WHERE MaHD=@MaHD AND MaSP=@MaSP";
                            SqlParameter[] updateParams =
                            {
                                new SqlParameter("@MaHD", maHoaDonTam),new SqlParameter("@MaSP", maSP)
                             };
                            db.CapNhat(updateQuery, updateParams);
                        }
                        else
                        {
                            // chưa có -> insert mới
                            string insertQuery = "INSERT INTO ChiTietHoaDon (MaHD, MaSP, TenSP, SoLuong, DonGia) " +
                                                 "VALUES (@MaHD, @MaSP, @TenSP, 1, @DonGia)";
                            SqlParameter[] insertChiTietParams =
                            {
                                new SqlParameter("@MaHD", maHoaDonTam),
                                new SqlParameter("@MaSP", maSP),new SqlParameter("@TenSP", tenSP), new SqlParameter("@DonGia", donGia)
                            };
                            db.CapNhat(insertQuery, insertChiTietParams);
                        }

                        MessageBox.Show("✅ Đã thêm vào giỏ: " + tenSP, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi thêm vào giỏ: " + ex.Message);
                    }
                };

                btnMua.MouseEnter += (s, e) =>
                {
                    btnMua.BackColor = Color.White;
                    btnMua.ForeColor = Color.Black;
                };
                btnMua.MouseLeave += (s, e) =>
                {
                    btnMua.BackColor = ColorTranslator.FromHtml("#413E3E");
                    btnMua.ForeColor = Color.White;
                };

                pnl.Controls.Add(pic);
                pnl.Controls.Add(lblTen);
                pnl.Controls.Add(lblGia);
                pnl.Controls.Add(btnMua);

                flowLayoutPanel1.Controls.Add(pnl);
            }
        }
        */
        /////////////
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

        private void btn_Home_Click(object sender, EventArgs e)
        {
            OpenChildForm(new TrangChu());

            label1.Text = "Home";
        }

        private void btnMen_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Men());
            label1.Text = btnMen.Text;
        }

        private void btnKids_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Kids());
            label1.Text = btnKids.Text;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelBody_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLieLac_Click(object sender, EventArgs e)
        {
            OpenChildForm(new LienLacHome());
            label1.Text = btnLieLac.Text;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GioHang(tenDangNhap));
            label1.Text = "Giỏ Hàng";
        }

        private void Home_Activated(object sender, EventArgs e)
        {
            //LoadSanPham();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ThongTinKH thongTinKH = new ThongTinKH(tenDangNhap);
            thongTinKH.ShowDialog();
        }
    }
}
