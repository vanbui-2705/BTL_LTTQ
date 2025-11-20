using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
//using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTLs
{
    public partial class Home : Form
    {
        private string tenDangNhap;

        public Home()
        {
            InitializeComponent();
        }

        public Home(string tenDN)
        {
            InitializeComponent();
            tenDangNhap = tenDN;
        }

        private void Home_Load(object sender, EventArgs e)
        {
            label_name.Text = tenDangNhap;
            LoadSanPham();
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Girl());
            label3.Text = btnGirl.Text;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new LienLac());
            label3.Text = btnLienLac.Text;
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
            panel_Body.Controls.Add(chilFrom);
            panel_Body.Tag = chilFrom;
            chilFrom.BringToFront();
            chilFrom.Show();
        }

        private void btn_Home_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            label3.Text = "Home";
        }

        private void btnMen_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Men());
            label3.Text = btnMen.Text;
        }

        private void btnKids_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Kids());
            label3.Text = btnKids.Text;
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            DangNhap dangNhap = new DangNhap();
            dangNhap.ShowDialog();
            this.Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GioHang());
            label3.Text = "Giỏ Hàng";
        }

        private void flowLayoutPanel_Body_Paint(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void panel4_Paint(object sender, PaintEventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void LoadSanPham()
        {
            ProcessDataBase db = new ProcessDataBase();
            DataTable dt = db.DocBang1("SELECT * FROM SanPham");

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

                // Tạo Label hiển thị giá sản phẩm
                Label lblGia = new Label();
                lblGia.Text = string.Format("{0:N0} VND", row["Gia"]); // format giá
                lblGia.ForeColor = Color.Black;                  // màu chữ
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
                

               

                // Click event
                btnMua.Click += (s, e) =>
                {
                    MessageBox.Show("Bạn đã chọn: " + row["TenSP"]);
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
        
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            LoadSanPhamTheoTen(tuKhoa);
        }
        private void LoadSanPhamTheoTen(string tenSP)
        {
            ProcessDataBase db = new ProcessDataBase();
            // Dùng LIKE để tìm các sản phẩm chứa từ khóa
            string query = "SELECT * FROM SanPham WHERE TenSP LIKE @ten";
            SqlParameter param = new SqlParameter("@ten", "%" + tenSP + "%");
            DataTable dt = db.DocBang(query, param); // Cần sửa hàm DocBang để nhận parameter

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
                    MessageBox.Show("Bạn đã chọn: " + row["TenSP"]);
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
        
    }
}
