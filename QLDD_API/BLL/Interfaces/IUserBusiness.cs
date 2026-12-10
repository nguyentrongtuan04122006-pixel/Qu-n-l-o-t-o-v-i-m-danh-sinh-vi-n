using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Interfaces
{
    public interface IUserBusiness
    {
        //kiểu dữ liệu trả về là userModel hoặc null , phương thức Authenticate nhận vào 2 tham số là username và password
        UserModel? Authenticate(string username, string password);
    }
}
