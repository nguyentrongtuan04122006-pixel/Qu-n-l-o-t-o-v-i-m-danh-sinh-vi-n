
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace QLDD_API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class KhoaHocController : ControllerBase
    {
        private readonly IKhoaHocBusiness _business;

        public KhoaHocController(IKhoaHocBusiness business)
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
                return NotFound("Không tìm thấy khóa học.");

            return Ok(result);
        }

        [HttpPost]
        public IActionResult Insert(KhoaHocModel khoaHoc)
        {
            int result = _business.Insert(khoaHoc);

            if (result == 1) return Ok("Thêm khóa học thành công.");
            if (result == -1) return BadRequest("Thông tin khóa học không hợp lệ.");
            if (result == -2) return BadRequest("Tên khóa học đã tồn tại.");

            return BadRequest("Thêm khóa học thất bại.");
        }

        [HttpPut]
        public IActionResult Update(KhoaHocModel khoaHoc)
        {
            int result = _business.Update(khoaHoc);

            if (result == 1) return Ok("Cập nhật khóa học thành công.");
            if (result == -1) return BadRequest("Thông tin không hợp lệ hoặc không tìm thấy khóa học.");
            if (result == -2) return BadRequest("Tên khóa học đã tồn tại.");

            return BadRequest("Cập nhật khóa học thất bại.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int result = _business.Delete(id);

            if (result == 1) return Ok("Xóa khóa học thành công.");
            if (result == -1) return NotFound("Không tìm thấy khóa học.");
            if (result == -2) return BadRequest("Khóa học đang được sử dụng, không thể xóa.");

            return BadRequest("Xóa khóa học thất bại.");
        }

        [HttpGet("search")]
        public IActionResult Search(string keyword)
        {
            return Ok(_business.Search(keyword));
        }
    }
}
