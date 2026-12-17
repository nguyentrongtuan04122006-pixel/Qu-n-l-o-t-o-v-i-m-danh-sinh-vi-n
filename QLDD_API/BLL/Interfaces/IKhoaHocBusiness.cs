using System;
using System.Collections.Generic;
using System.Text;
using Model;
using DAL.Interfaces; 
namespace BLL.Interfaces
{
    public interface IKhoaHocBusiness
    {
        List<KhoaHocModel> GetAll();
        KhoaHocModel GetById(int maKhoaHoc);
        int Insert(KhoaHocModel khoaHoc);
        int Update(KhoaHocModel khoaHoc);
        int Delete(int maKhoaHoc);
        List<KhoaHocModel> Search(string keyword);
    }
}
