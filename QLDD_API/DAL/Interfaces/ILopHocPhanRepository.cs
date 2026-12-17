using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace DAL.Interfaces
{
    public interface ILopHocPhanRepository
    {
        List<LopHocPhanModel> GetAll();

        LopHocPhanModel GetById(int maLopHocPhan);

        bool Insert(LopHocPhanModel lopHocPhan);

        bool Update(LopHocPhanModel lopHocPhan);

        bool Delete(int maLopHocPhan);
        List<LopHocPhanModel> Search(string keyword);

    }
}
