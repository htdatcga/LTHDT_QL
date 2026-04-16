using Microsoft.AspNetCore.Mvc;
using BaiTapQuanLyCV.Controllers; // Nhớ đổi đúng namespace của lớp CPhanLoai
using QuanLyCongViec.Moduls;

namespace QuanLyCongViec.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhanLoaiController : ControllerBase
    {
        private CPhanLoai _phanLoai = new CPhanLoai();

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _phanLoai.layDanhSach();
            return Ok(data);
        }
    }
}
