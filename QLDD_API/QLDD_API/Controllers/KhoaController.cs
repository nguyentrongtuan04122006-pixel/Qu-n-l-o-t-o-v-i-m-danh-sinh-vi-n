
using BLL;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
namespace QLDD_API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class KhoaController : ControllerBase
    {
        private readonly IKhoaBusiness _khoaBusiness;

        public KhoaController(IKhoaBusiness khoaBusiness)
        {
            _khoaBusiness = khoaBusiness;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _khoaBusiness.GetAll();

            return Ok(result);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _khoaBusiness.GetById(id);

            if (result == null)
            {
                return NotFound("Không tìm thấy khoa.");
            }

            return Ok(result);
        }
        [HttpPost]
        public IActionResult Insert([FromBody] KhoaModel khoa)
        {
            int result = _khoaBusiness.Insert(khoa);

            if (result == 1)
            {
                return Ok("Thêm khoa thành công.");
            }

            if (result == -1)
            {
                return BadRequest("Thông tin khoa không hợp lệ.");
            }

            if (result == -2)
            {
                return BadRequest("Tên khoa đã tồn tại.");
            }

            return BadRequest("Thêm khoa thất bại.");
        }
        [HttpPut]
        public IActionResult Update([FromBody] KhoaModel khoa)
        {
            int result = _khoaBusiness.Update(khoa);

            if (result == 1)
            {
                return Ok("Cập nhật khoa thành công.");
            }

            if (result == -1)
            {
                return BadRequest("Thông tin khoa không hợp lệ hoặc không tìm thấy khoa.");
            }

            if (result == -2)
            {
                return BadRequest("Tên khoa đã tồn tại.");
            }

            return BadRequest("Cập nhật khoa thất bại.");
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int result = _khoaBusiness.Delete(id);

            if (result == 1)
            {
                return Ok("Xóa khoa thành công.");
            }

            if (result == -1)
            {
                return NotFound("Không tìm thấy khoa.");
            }

            if (result == -2)
            {
                return BadRequest("Khoa đang được sử dụng, không thể xóa.");
            }

            return BadRequest("Xóa khoa thất bại.");
        }
        [HttpGet("search")]
        public IActionResult Search(string keyword)
        {
            var result = _khoaBusiness.Search(keyword);

            return Ok(result);
        }
    }
}
