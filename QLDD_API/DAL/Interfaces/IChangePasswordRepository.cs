using System;
using System.Collections.Generic;
using System.Text;
using Model;

namespace DAL.Interfaces
{
    public interface IChangePasswordRepository
    {
        int GetChangePassword(int maNguoiDung, string newPassword);
        string GetPasswordByUserId(int maNguoiDung);
    }
}
