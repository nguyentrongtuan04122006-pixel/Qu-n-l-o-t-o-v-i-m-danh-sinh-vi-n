using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace BLL.Interfaces
{
    public interface INamHocBusiness
    {
        List<NamHocModel> GetAll();
        NamHocModel GetById(int maNamHoc);
        int Insert(NamHocModel namHoc);
        int Update(NamHocModel namHoc);
        int Delete(int maNamHoc);
        List<NamHocModel> Search(string keyword);
    }
}
