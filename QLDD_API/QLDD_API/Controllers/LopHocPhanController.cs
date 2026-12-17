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
        public class LopHocPhanController : ControllerBase
        {
            private readonly ILopHocPhanBusiness _business;

            public LopHocPhanController(ILopHocPhanBusiness business)
            {
                _business = business;
            }

            // GET: api/LopHocPhan
            [HttpGet]
            public IActionResult GetAll()
            {
                var result = _business.GetAll();
                return Ok(result);
            }

            // GET: api/LopHocPhan/1
            [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                var result = _business.GetById(id);

                if (result == null)
                    return NotFound("Không tìm thấy lớp học phần");

                return Ok(result);
            }

            // POST: api/LopHocPhan
            [HttpPost]
            public IActionResult Insert([FromBody] LopHocPhanModel lopHocPhan)
            {
                int result = _business.Insert(lopHocPhan);

                if (result == -1)
                    return BadRequest("Dữ liệu lớp học phần không hợp lệ");

                if (result == -2)
                    return BadRequest("Mã lớp học phần đã tồn tại");

                if (result == 0)
                    return BadRequest("Thêm lớp học phần thất bại");

                return Ok("Thêm lớp học phần thành công");
            }

            // PUT: api/LopHocPhan/1
            [HttpPut("{id}")]
            public IActionResult Update(int id, [FromBody] LopHocPhanModel lopHocPhan)
            {
                lopHocPhan.MaLopHocPhan = id;

                int result = _business.Update(lopHocPhan);

                if (result == -1)
                    return BadRequest("Dữ liệu không hợp lệ");

                if (result == -2)
                    return BadRequest("Mã lớp học phần đã tồn tại");

                if (result == -3)
                    return NotFound("Không tìm thấy lớp học phần");

                if (result == 0)
                    return BadRequest("Cập nhật thất bại");

                return Ok("Cập nhật lớp học phần thành công");
            }

            // DELETE: api/LopHocPhan/1
            [HttpDelete("{id}")]
            public IActionResult Delete(int id)
            {
                int result = _business.Delete(id);

                if (result == -3)
                    return NotFound("Không tìm thấy lớp học phần");

                if (result == 0)
                    return BadRequest("Xóa lớp học phần thất bại");

                return Ok("Xóa lớp học phần thành công");
            }
        [HttpGet("search")]
        public IActionResult Search(string keyword)
        {
            var result = _business.Search(keyword);
            return Ok(result);
        }
    }
}
