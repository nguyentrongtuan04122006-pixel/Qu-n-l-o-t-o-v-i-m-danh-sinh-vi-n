using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace DAL.Interfaces
{
    public interface IKhoaHocRepository
    {
        List<KhoaHocModel> GetAll();
        KhoaHocModel GetById(int maKhoaHoc);
        bool Insert(KhoaHocModel khoaHoc);
        bool Update(KhoaHocModel khoaHoc);
        bool Delete(int maKhoaHoc);
        bool IsNameExists(string tenKhoaHoc, int? excludeId = null);
        bool IsUsed(int maKhoaHoc);
        List<KhoaHocModel> Search(string keyword);
    }
}
