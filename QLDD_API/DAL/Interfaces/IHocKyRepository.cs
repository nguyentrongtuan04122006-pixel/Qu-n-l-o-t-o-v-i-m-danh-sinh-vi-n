using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace DAL.Interfaces
{
    public interface IHocKyRepository
    {
        List<HocKyModel> GetAll();
        HocKyModel GetById(int maHocKy);
        bool Insert(HocKyModel hocKy);
        bool Update(HocKyModel hocKy);
        bool Delete(int maHocKy);
        bool IsNameExists(string tenHocKy, int maNamHoc, int? excludeId = null);
        bool IsUsed(int maHocKy);
        List<HocKyModel> Search(string keyword);
    }
}
