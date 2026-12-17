using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace BLL.Interfaces
{
    public interface IHocKyBusiness
    {
        List<HocKyModel> GetAll();
        HocKyModel GetById(int maHocKy);
        int Insert(HocKyModel hocKy);
        int Update(HocKyModel hocKy);
        int Delete(int maHocKy);
        List<HocKyModel> Search(string keyword);
    }
}
