using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace BLL.Interfaces
{
    public interface IChangePasswordBusiness
    {
        int GetChangePassword(int maNguoiDung, string oldPassword, string newPassword,string confirmPassword);
    }
}
