using System;
using System.Data;
using System.Data.SqlClient; // Thư viện này sẽ hết báo lỗi sau khi bạn làm Bước 1

namespace BaiTapQuanLyCV.moduls.Controllers
{
    public class CDataAccess
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=QuanLyCongViecDB;Trusted_Connection=True;TrustServerCertificate=True;";
        // HÀM ĐỌC: Dùng cho câu lệnh SELECT
        [Obsolete]
        public DataTable? Doc(string query)
        {
            DataTable tb = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            tb.Load(dr);
                        }
                    }
                    return tb;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi đọc dữ liệu: " + ex.Message);
                    return null;
                }
            }
        }

        // HÀM GHI: Dùng cho INSERT, UPDATE, DELETE
        [Obsolete]
        public int Ghi(string query)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // ExecuteNonQuery trả về số dòng thực hiện thành công
                        return cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi ghi dữ liệu: " + ex.Message);
                    return -2;
                }
            }
        }
    }
}
