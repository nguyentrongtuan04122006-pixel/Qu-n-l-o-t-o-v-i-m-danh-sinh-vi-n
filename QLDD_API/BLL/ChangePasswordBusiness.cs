using BLL.Interfaces;
using DAL.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Model;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;
namespace BLL
{
    public partial class ChangePasswordBusiness : IChangePasswordBusiness
    {
        private IChangePasswordRepository _res;
        public ChangePasswordBusiness(IChangePasswordRepository res)
        {
            _res = res;
        }
        public int GetChangePassword(int maNguoiDung, string oldPassword, string newPassword, string confirmPassword)
        {
            var currentPassword = _res.GetPasswordByUserId(maNguoiDung);
            if( newPassword != confirmPassword)
            {
                return -1; 
            }
            if (string.IsNullOrEmpty(currentPassword) || !BCrypt.Net.BCrypt.Verify(oldPassword, currentPassword))
            {
                return -2;
            }

            // Mã hóa mật khẩu mới trước khi lưu
            string newPasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

            return _res.GetChangePassword(maNguoiDung, newPasswordHash);
        }
    }
}
