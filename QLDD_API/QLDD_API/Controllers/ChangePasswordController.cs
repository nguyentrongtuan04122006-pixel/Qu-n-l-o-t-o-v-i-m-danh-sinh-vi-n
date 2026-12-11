using DAL;
using DAL.Interfaces;
using BLL;
using BLL.Interfaces;
using Model;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
namespace QLDD_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //yc xác thực
    [Authorize]
    public class ChangePasswordController : ControllerBase
    {
        private readonly IChangePasswordBusiness _changePasswordBusiness;
        public ChangePasswordController(IChangePasswordBusiness changePasswordBusiness)
        {
            _changePasswordBusiness = changePasswordBusiness;
        }
        [HttpPost("change-password")]
        public IActionResult ChangePassword([FromBody] ChangePasswordModel mode)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            string userId = userIdClaim.Value;
            int maNguoiDung = int.Parse(userId);
            int result = _changePasswordBusiness.GetChangePassword(maNguoiDung, mode.OldPassword, mode.NewPassword, mode.ConfirmPassword);
            if (result == -1)
            {
                //400
                return BadRequest(new { message = "Mật khẩu mới và xác nhận mật khẩu không khớp." });
            }
            else if (result == -2)
            {
                return BadRequest(new { message = "Mật khẩu cũ không đúng." });
            }
            else if (result > 0)
            {
                return Ok(new { message = "Đổi mật khẩu thành công." });
            }
            else
            {
                return BadRequest(new { message = "Đổi mật khẩu thất bại." });
            }
        }
    }
}
