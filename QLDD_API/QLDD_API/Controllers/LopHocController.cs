using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
namespace QLDD_API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class LopController : ControllerBase
    {
        private readonly ILopHocBusiness _lopBusiness;

        public LopController(ILopHocBusiness lopBusiness)
        {
            _lopBusiness = lopBusiness;
        }

        // Lấy danh sách lớp
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_lopBusiness.GetAll());
        }

        // Lấy lớp theo mã
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _lopBusiness.GetById(id);

            if (result == null)
                return NotFound("Không tìm thấy lớp.");

            return Ok(result);
        }

        // Thêm lớp
        [HttpPost]
        public IActionResult Insert([FromBody] LopHocModel lop)
        {
            int result = _lopBusiness.Insert(lop);

            if (result == 1)
                return Ok("Thêm lớp thành công.");

            if (result == -1)
                return BadRequest("Thông tin lớp không hợp lệ.");

            if (result == -2)
                return BadRequest("Tên lớp đã tồn tại.");

            return BadRequest("Thêm lớp thất bại.");
        }

        // Cập nhật lớp
        [HttpPut]
        public IActionResult Update([FromBody] LopHocModel lop)
        {
            int result = _lopBusiness.Update(lop);

            if (result == 1)
                return Ok("Cập nhật lớp thành công.");

            if (result == -1)
                return BadRequest("Thông tin lớp không hợp lệ hoặc không tìm thấy lớp.");

            if (result == -2)
                return BadRequest("Tên lớp đã tồn tại.");

            return BadRequest("Cập nhật lớp thất bại.");
        }

        // Xóa lớp
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int result = _lopBusiness.Delete(id);

            if (result == 1)
                return Ok("Xóa lớp thành công.");

            if (result == -1)
                return NotFound("Không tìm thấy lớp.");

            if (result == -2)
                return BadRequest("Lớp đang có sinh viên, không thể xóa.");

            return BadRequest("Xóa lớp thất bại.");
        }

        // Tìm kiếm lớp
        [HttpGet("search")]
        public IActionResult Search(string keyword)
        {
            return Ok(_lopBusiness.Search(keyword));
        }
    }
}
