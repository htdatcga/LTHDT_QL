using BaiTapQuanLyCV.moduls.Controllers;
using QuanLyCongViec.Moduls;
using System;
using System.Collections.Generic;
using System.Data;

namespace BaiTapQuanLyCV.Controllers
{
    public class CPhanLoai
    {
        // Khởi tạo đối tượng kết nối dữ liệu
        CDataAccess Data = new();

        // 1. Hành vi: Lấy danh sách (Để hiển thị dữ liệu)
        public List<MPhanLoai> layDanhSach()
        {
            List<MPhanLoai> ds = new List<MPhanLoai>();
            string sql = "SELECT * FROM PhanLoai";
            DataTable dt = Data.Doc(sql);

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    MPhanLoai item = new MPhanLoai();
                    item.Id = row.Field<int?>("Id") ?? 0;
                    item.Ten = row.Field<string>("Ten") ?? string.Empty;    // Khớp với Tên trong MPhanLoai
                    ds.Add(item);
                }
            }
            return ds;
        }

        private void List<T>()
        {
            throw new NotImplementedException();
        }

        // 2. Hành vi: Thêm mới
        public int ThemMoi(MPhanLoai item)
        {
            // Sử dụng N' để lưu tiếng Việt có dấu
            string sql = $"INSERT INTO PhanLoai (ten) VALUES (N'{item.Ten}')";
            return Data.Ghi(sql);
        }

        // 3. Hành vi: Sửa đổi
        public int SuaDoi(MPhanLoai item)
        {
            string sql = $"UPDATE PhanLoai SET ten = N'{item.Ten}' WHERE id = {item.Id}";
            return Data.Ghi(sql);
        }

        // 4. Hành vi: Xóa (Dựa vào ID)
        public int XoaCV(int Id)
        {
            string sql = $"DELETE FROM PhanLoai WHERE id = {Id}";
            return Data.Ghi(sql);
        }
    }
}