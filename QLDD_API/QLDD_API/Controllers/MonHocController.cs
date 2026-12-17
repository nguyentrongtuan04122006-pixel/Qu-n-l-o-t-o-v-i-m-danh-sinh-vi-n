using BLL;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
namespace QLDD_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class MonHocController : ControllerBase
    {
        private readonly IMonHocBusiness _business;

        public MonHocController(IMonHocBusiness business)
        {
            _business = business;
        }

        // GET: api/MonHoc
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _business.GetAll();
            return Ok(result);
        }

        // GET: api/MonHoc/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _business.GetById(id);

            if (result == null)
                return NotFound("Không tìm thấy môn học");

            return Ok(result);
        }

        // POST: api/MonHoc
        [HttpPost]
        public IActionResult Insert([FromBody] MonHocModel monHoc)
        {
            int result = _business.Insert(monHoc);

            if (result == -1)
                return BadRequest("Dữ liệu môn học không hợp lệ");

            if (result == -2)
                return BadRequest("Mã môn học đã tồn tại");

            if (result == 0)
                return BadRequest("Thêm môn học thất bại");

            return Ok("Thêm môn học thành công");
        }

        // PUT: api/MonHoc/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] MonHocModel monHoc)
        {
            monHoc.MaMonHoc = id;

            int result = _business.Update(monHoc);

            if (result == -1)
                return BadRequest("Dữ liệu không hợp lệ");

            if (result == -2)
                return BadRequest("Mã môn học đã tồn tại");

            if (result == 0)
                return BadRequest("Cập nhật thất bại");

            return Ok("Cập nhật môn học thành công");
        }

        // DELETE: api/MonHoc/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int result = _business.Delete(id);

            if (result == -1)
                return NotFound("Không tìm thấy môn học");

            if (result == -3)
                return BadRequest("Môn học đang được sử dụng trong lớp học phần");

            if (result == 0)
                return BadRequest("Xóa môn học thất bại");

            return Ok("Xóa môn học thành công");
        }
        [HttpGet("search")]
        public IActionResult Search(string keyword)
        {
            var result = _business.Search(keyword);
            return Ok(result);
        }

    }
}
