
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace QLDD_API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class HocKyController : ControllerBase
    {
        private readonly IHocKyBusiness _business;

        public HocKyController(IHocKyBusiness business)
        {
            _business = business;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_business.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _business.GetById(id);

            if (result == null)
            {
                return NotFound("Không tìm thấy học kỳ.");
            }

            return Ok(result);
        }

        [HttpPost]
        public IActionResult Insert(HocKyModel hocKy)
        {
            int result = _business.Insert(hocKy);

            if (result == 1) return Ok("Thêm học kỳ thành công.");
            if (result == -1) return BadRequest("Thông tin học kỳ không hợp lệ.");
            if (result == -2) return BadRequest("Học kỳ đã tồn tại.");

            return BadRequest("Thêm học kỳ thất bại.");
        }

        [HttpPut]
        public IActionResult Update(HocKyModel hocKy)
        {
            int result = _business.Update(hocKy);

            if (result == 1) return Ok("Cập nhật học kỳ thành công.");
            if (result == -1) return BadRequest("Thông tin không hợp lệ hoặc không tìm thấy học kỳ.");
            if (result == -2) return BadRequest("Học kỳ đã tồn tại.");

            return BadRequest("Cập nhật thất bại.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int result = _business.Delete(id);

            if (result == 1) return Ok("Xóa học kỳ thành công.");
            if (result == -1) return NotFound("Không tìm thấy học kỳ.");
            if (result == -2) return BadRequest("Học kỳ đã có lớp học phần, không thể xóa.");

            return BadRequest("Xóa học kỳ thất bại.");
        }

        [HttpGet("search")]
        public IActionResult Search(string keyword)
        {
            return Ok(_business.Search(keyword));
        }
    }
}
