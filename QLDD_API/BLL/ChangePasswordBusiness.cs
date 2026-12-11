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
            // Kiểm tra mật khẩu cũ có khớp với mật khẩu hiện tại không
            if (currentPassword != oldPassword)
            {
                return -2;
            }

            return _res.GetChangePassword(maNguoiDung, newPassword);
        }
    }
}
