using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace DAL.Interfaces
{
    public interface IMonHocRepository
    {
        List<MonHocModel> GetAll();

        MonHocModel GetById(int maMonHoc);
        bool IsUsedInClassSection(int maMonHoc);

        bool Insert(MonHocModel monHoc);

        bool Update(MonHocModel monHoc);

        bool Delete(int maMonHoc);
        List<MonHocModel> Search(string keyword);
    }
}
