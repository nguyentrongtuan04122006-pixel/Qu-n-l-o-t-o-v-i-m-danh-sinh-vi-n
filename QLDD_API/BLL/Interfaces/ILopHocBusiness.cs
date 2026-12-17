using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace BLL.Interfaces
{
    public interface ILopHocBusiness
    {
        List<LopHocModel> GetAll();

        LopHocModel GetById(int maLop); 

        int Insert(LopHocModel lop);

        int Update(LopHocModel lop);

        int Delete(int maLop);

        List<LopHocModel> Search(string keyword);
    }
}
