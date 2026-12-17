using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace DAL.Interfaces
{
    public interface ILopHocRepository
    {
        List<LopHocModel> GetAll();

        LopHocModel GetById(int maLop);

        bool Insert(LopHocModel lop);

        bool Update(LopHocModel lop);

        bool Delete(int maLop);

        bool IsNameExists(string tenLop, int? excludeId = null);

        bool IsUsed(int maLop);

        List<LopHocModel> Search(string keyword);
    }
}
