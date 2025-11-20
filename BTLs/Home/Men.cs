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
    public partial class Men : Form
    {
        public Men()
        {
            InitializeComponent();
        }

        private void Men_Load(object sender, EventArgs e)
        {
            LoadSanPham();
        }

        private void LoadSanPham()
        {
            ProcessDataBase db = new ProcessDataBase();

            // Lấy tất cả sản phẩm có kiểu 'Men'
            DataTable dt = db.DocBang("SELECT * FROM SanPham WHERE Kieu = 'Men'");

            flowLayoutPanel.Controls.Clear();
            flowLayoutPanel.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel.WrapContents = true;
            flowLayoutPanel.AutoScroll = true;
            flowLayoutPanel.Padding = new Padding(8);

            int margin = 10;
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
                pnl.Size = new Size(panelWidth, panelHeight);
                pnl.Margin = new Padding(margin);
                pnl.BackColor = SystemColors.ControlLightLight;


                // PictureBox hiển thị ảnh sản phẩm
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

                // Label tên sản phẩm
                Label lblTen = new Label();
                lblTen.Text = row["TenSP"].ToString();
                lblTen.AutoSize = false;
                lblTen.Size = new Size(panelWidth - 20, 25);
                lblTen.TextAlign = ContentAlignment.MiddleCenter;
                lblTen.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                lblTen.Location = new Point(10, 155);
                lblTen.ForeColor = Color.Black;

                // Label giá sản phẩm
                Label lblGia = new Label();
                lblGia.Text = string.Format("{0:N0} VND", row["Gia"]);
                lblGia.ForeColor = Color.Black;
                lblGia.AutoSize = false;
                lblGia.Size = new Size(panelWidth - 20, 25);
                lblGia.TextAlign = ContentAlignment.MiddleCenter;
                lblGia.Location = new Point(10, 185);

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

                // Thêm control vào panel
                pnl.Controls.Add(pic);
                pnl.Controls.Add(lblTen);
                pnl.Controls.Add(lblGia);
                pnl.Controls.Add(btnMua);

                // Thêm panel vào FlowLayoutPanel
                flowLayoutPanel.Controls.Add(pnl);
            }
        }


        private void LoadSanPhamTheoTen(string tenSP)
        {
            ProcessDataBase db = new ProcessDataBase();
            // Tìm các sản phẩm có Kiểu = 'Men' và Tên chứa từ khóa
            string query = "SELECT * FROM SanPham WHERE Kieu = 'Men' AND TenSP LIKE @ten";
            SqlParameter param = new SqlParameter("@ten", "%" + tenSP + "%");

            DataTable dt = db.DocBang1(query, param); // dùng hàm DocBang trong class ProcessDataBase

            flowLayoutPanel.Controls.Clear();
            flowLayoutPanel.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel.WrapContents = true;
            flowLayoutPanel.AutoScroll = true;
            flowLayoutPanel.Padding = new Padding(8);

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

                // Label tên sản phẩm
                Label lblTen = new Label();
                lblTen.Text = row["TenSP"].ToString();
                lblTen.AutoSize = false;
                lblTen.Size = new Size(panelWidth - 20, 25);
                lblTen.TextAlign = ContentAlignment.MiddleCenter;
                lblTen.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                lblTen.Location = new Point(10, 155);
                lblTen.ForeColor = Color.Black;

                // Label giá
                Label lblGia = new Label();
                lblGia.Text = string.Format("{0:N0} VND", row["Gia"]);
                lblGia.ForeColor = Color.Black;
                lblGia.AutoSize = false;
                lblGia.Size = new Size(panelWidth - 20, 25);
                lblGia.TextAlign = ContentAlignment.MiddleCenter;
                lblGia.Location = new Point(10, 185);

                // Nút thêm giỏ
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

                flowLayoutPanel.Controls.Add(pnl);
            }

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelBody_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click_2(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            LoadSanPhamTheoTen(tuKhoa);
        }

        private void panelBody_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
