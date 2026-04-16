using Microsoft.AspNetCore.Mvc;
using BaiTapQuanLyCV.moduls.Controllers;

namespace QuanLyCongViec.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult TestDB()
        {
            CDataAccess db = new CDataAccess();
            var result = db.Doc("SELECT 1");

            if (result != null)
            {
                return Ok("Kết nối DB OK 😎");
            }
            else
            {
                return BadRequest("Kết nối DB lỗi 😢");
            }
        }
    }
}