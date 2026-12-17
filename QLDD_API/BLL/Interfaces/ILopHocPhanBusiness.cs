using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace BLL.Interfaces
{
    public interface ILopHocPhanBusiness
    {
        List<LopHocPhanModel> GetAll();

        LopHocPhanModel GetById(int maLopHocPhan);

        int Insert(LopHocPhanModel lopHocPhan);

        int Update(LopHocPhanModel lopHocPhan);

        int Delete(int maLopHocPhan);
        List<LopHocPhanModel> Search(string keyword);
    }
}
