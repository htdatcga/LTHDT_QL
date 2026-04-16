using BaiTapQuanLyCV.moduls.Controllers;
using QuanLyCongViec.Moduls;
using System.Data;

namespace BaiTapQLCV.Controllers
{
    public class CChiTietCongViec
    {
        private string table = "ChiTietCongViec";
        private CDataAccess db = new CDataAccess();

        // 🔹 Lấy tất cả
        public List<MChiTietCV> GetList(string dieuKien)
        {
            string sql = "SELECT * FROM " + table;

            if (!string.IsNullOrEmpty(dieuKien))
            {
                sql += " WHERE " + dieuKien;
            }

            sql += " ORDER BY ID ASC";

            return ToList(db.Doc(sql));
        }

        public List<MChiTietCV> GetAll()
        {
            return GetList("");
        }

        // 🔹 Lấy theo ID
        public MChiTietCV GetByID(int id)
        {
            var list = GetList("ID=" + id);
            return list.Count > 0 ? list[0] : null;
        }

        // 🔹 Thêm
        public int Insert(MChiTietCV m)
        {
            string sql = $@"
                INSERT INTO {table}
                (Ten, NgayBatDau, NgayKetThuc, NguoiDungID, CongViecID)
                VALUES
                (N'{m.Ten}', '{m.NgayBatDau}', '{m.NgayKetThuc}', {m.NguoiDungID}, {m.CongViecID})
            ";

            return db.Ghi(sql);
        }

        // 🔹 Sửa
        public int Update(MChiTietCV m)
        {
            string sql = $@"
                UPDATE {table}
                SET Ten = N'{m.Ten}',
                    NgayBatDau = '{m.NgayBatDau}',
                    NgayKetThuc = '{m.NgayKetThuc}',
                    NguoiThucHienId = {m.NguoiThucHienId},
                    CongViecId = {m.CongViecId}
                WHERE ID = {m.Id}
            ";

            return db.Ghi(sql);
        }

        // 🔹 Xóa
        public int Delete(int id)
        {
            string sql = $"DELETE FROM {table} WHERE ID = {id}";
            return db.Ghi(sql);
        }

        // 🔥 Convert DataTable → List (gọn hơn bản thầy)
        private List<MChiTietCV> ToList(DataTable tb)
        {
            List<MChiTietCV> list = new List<MChiTietCV>();

            if (tb == null) return list;

            foreach (DataRow r in tb.Rows)
            {
                list.Add(new MChiTietCV
                {
                    ID = Convert.ToInt32(r["ID"]),
                    Ten = r["Ten"].ToString(),
                    NgayBatDau = Convert.ToDateTime(r["NgayBatDau"]),
                    NgayKetThuc = Convert.ToDateTime(r["NgayKetThuc"]),
                    NguoiThucHienId = Convert.ToInt32(r["NguoiDungID"]),
                    CongViecId = Convert.ToInt32(r["CongViecID"])
                });
            }

            return list;
        }
    }
}
