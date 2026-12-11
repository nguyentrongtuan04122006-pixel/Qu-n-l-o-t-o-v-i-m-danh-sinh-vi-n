using System;
using System.Collections.Generic;
using System.Text;
using DAL.Helper;
using DAL.Interfaces;
using Model;
namespace DAL
{
    public class ChangePasswordRepository : IChangePasswordRepository
    {
        private readonly IDatabaseHelper _bd;
        public ChangePasswordRepository(IDatabaseHelper bd)
        {
            _bd = bd;
        }
        public int GetChangePassword(int maNguoiDung, string newPassword)
        {
            string commandText = @"UPDATE NguoiDung
                                   SET MatKhau = @NewPassword
                                   WHERE MaNguoiDung = @MaNguoiDung";
            var parameters = new
            {
                MaNguoiDung = maNguoiDung,
                NewPassword = newPassword
            };

            return _bd.Execute(commandText, parameters);
        }
        public string GetPasswordByUserId(int maNguoiDung)
        {
            string commandText = @"SELECT MatKhau FROM NguoiDung WHERE MaNguoiDung = @MaNguoiDung";
            var parameters = new { MaNguoiDung = maNguoiDung };
            return _bd.ExecuteScalar<string>(commandText, parameters);
        }

    }
}
