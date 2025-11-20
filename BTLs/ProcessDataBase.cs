using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTLs
{
    internal class ProcessDataBase
    {
        SqlConnection sqlConnect = null;
        string strConnect = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Admin\Downloads\BTLs\BTLs\BTLs\DuLieu.mdf;Integrated Security=True";

        // Hàm mở kết nối CSDL
        private void KetNoiCSDL()
        {
            sqlConnect = new SqlConnection(strConnect);
            if (sqlConnect.State != ConnectionState.Open)
                sqlConnect.Open();
        }

        // Hàm đóng kết nối CSDL
        private void DongKetNoiCSDL()
        {
            if (sqlConnect.State != ConnectionState.Closed)
                sqlConnect.Close();
            sqlConnect.Dispose();
        }

        // Hàm thực thi câu lệnh dạng Select trả về một DataTable
        public DataTable DocBang(string sql)
        {
            DataTable dtBang = new DataTable();
            KetNoiCSDL();
            SqlDataAdapter sqldataAdapte = new SqlDataAdapter(sql, sqlConnect);
            sqldataAdapte.Fill(dtBang);
            DongKetNoiCSDL();
            return dtBang;
        }

        // Hàm thực thi câu lệnh dạng Select trả về một DataTable (có tham số)
        public DataTable DocBang1(string query, SqlParameter param)
        {
            using (SqlConnection conn = new SqlConnection(strConnect)) // sửa từ chuoiKetNoi → strConnect
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.Add(param);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Hỗ trợ truyền nhiều tham số SqlParameter
        public DataTable DocBang2(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters); // thêm tất cả tham số
                }

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }


        // Hàm thực thi lệnh Insert hoặc Update hoặc Delete
        public void CapNhatDuLieu(string sql)
        {
            KetNoiCSDL();
            SqlCommand sqlcommand = new SqlCommand();
            sqlcommand.Connection = sqlConnect;
            sqlcommand.CommandText = sql;
            sqlcommand.ExecuteNonQuery();
            DongKetNoiCSDL();
        }

        public string ConnectionString
        {
            get { return strConnect; }
        }

        // Hàm thực thi Insert/Update có tham số ảnh VARBINARY
        public void CapNhatDuLieuWithImage(string sql, byte[] anh)
        {
            KetNoiCSDL();
            using (SqlCommand cmd = new SqlCommand(sql, sqlConnect))
            {
                cmd.Parameters.Add("@Anh", System.Data.SqlDbType.VarBinary).Value = anh;
                cmd.ExecuteNonQuery();
            }
            DongKetNoiCSDL();
        }

        // ------------------------- INSERT/UPDATE/DELETE có tham số -------------------------
        public void CapNhat(string query, SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    cmd.ExecuteNonQuery();
                }
            }
        }



    }
}
