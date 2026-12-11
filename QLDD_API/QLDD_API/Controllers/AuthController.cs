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
namespace QLDD_API.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
        public class AuthController : ControllerBase
        {
            private readonly IUserBusiness _userBusiness;

            // Constructor
            public AuthController(IUserBusiness userBusiness)
            {
                _userBusiness = userBusiness;
            }

            // API đăng nhập
            [HttpPost("login")]
            public IActionResult Login([FromBody] AuthenticateModel model)
            {
                var user = _userBusiness.Authenticate(
                    model.Username,
                    model.Password
                );

                if (user == null)
                {
                //401 chưa xác thực, trả về thông báo lỗi
                return Unauthorized(new
                    {
                        message = "Tài khoản hoặc mật khẩu không đúng!"
                    });
                }

                return Ok(new
                {
                    maNguoiDung = user.MaNguoiDung,
                    hoTen = user.HoTen,
                    email = user.Email,
                    vaiTro = user.TenVaiTro,
                    token = user.Token
                });
            }
        }
    } 


