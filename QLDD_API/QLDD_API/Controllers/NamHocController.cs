
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
namespace QLDD_API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class NamHocController : ControllerBase
    {
        private readonly INamHocBusiness _business;

        public NamHocController(INamHocBusiness business)
        {
            _business = business;
        }

        [HttpGet]
        public IActionResult GetAll()
            => Ok(_business.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _business.GetById(id);

            if (result == null)
                return NotFound("Không tìm thấy năm học.");

            return Ok(result);
        }

        [HttpPost]
        public IActionResult Insert(NamHocModel namHoc)
        {
            int result = _business.Insert(namHoc);

            if (result == 1) return Ok("Thêm năm học thành công.");
            if (result == -1) return BadRequest("Thông tin năm học không hợp lệ.");
            if (result == -2) return BadRequest("Năm học đã tồn tại.");

            return BadRequest("Thêm năm học thất bại.");
        }

        [HttpPut]
        public IActionResult Update(NamHocModel namHoc)
        {
            int result = _business.Update(namHoc);

            if (result == 1) return Ok("Cập nhật năm học thành công.");
            if (result == -1) return BadRequest("Thông tin không hợp lệ hoặc không tìm thấy năm học.");
            if (result == -2) return BadRequest("Năm học đã tồn tại.");

            return BadRequest("Cập nhật thất bại.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int result = _business.Delete(id);

            if (result == 1) return Ok("Xóa năm học thành công.");
            if (result == -1) return NotFound("Không tìm thấy năm học.");
            if (result == -2) return BadRequest("Năm học đã có học kỳ, không thể xóa.");

            return BadRequest("Xóa thất bại.");
        }

        [HttpGet("search")]
        public IActionResult Search(string keyword)
            => Ok(_business.Search(keyword));
    }
}
