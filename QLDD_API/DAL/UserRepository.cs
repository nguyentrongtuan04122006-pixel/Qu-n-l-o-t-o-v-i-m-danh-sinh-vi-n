using System;
using System.Collections.Generic;
using System.Text;
using DAL.Helper;
using DAL.Interfaces;
using Model;
namespace DAL
{
    public class UserRepository : IUserRepository
    {
        private readonly IDatabaseHelper _bd;
        public UserRepository(IDatabaseHelper bd)
        {
            _bd = bd;
        }
        public UserModel GetUserByEmail(string email)
        {
            string commandText = @"SELECT 
                    nd.MaNguoiDung,
                    nd.MaVaiTro,
                    nd.HoTen,
                    nd.Email,
                    nd.MatKhau,
                    nd.SoDienThoai,
                    nd.TrangThai,
                    vt.TenVaiTro
                FROM NguoiDung nd
                INNER JOIN VaiTro vt
                    ON nd.MaVaiTro = vt.MaVaiTro
                WHERE nd.Email = @Email";
            var parameters = new { Email = email };
            return _bd.QueryFirstOrDefault<UserModel>(commandText, parameters);
        }
    }
}
