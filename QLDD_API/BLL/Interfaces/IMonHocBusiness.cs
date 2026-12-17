using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace BLL.Interfaces
{
    public interface IMonHocBusiness
    {
        List<MonHocModel> GetAll();
        MonHocModel GetById(int maMonHoc);
        int Insert(MonHocModel monHoc);
        int Update(MonHocModel monHoc);
        int Delete(int maMonHoc);
        List<MonHocModel> Search(string keyword);
    }
}
