using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Interfaces
{
    public interface INamHocRepository
    {

        List<NamHocModel> GetAll();

        NamHocModel GetById(int maNamHoc);

        bool Insert(NamHocModel namHoc);

        bool Update(NamHocModel namHoc);

        bool Delete(int maNamHoc);

        bool IsNameExists(string tenNamHoc, int? excludeId = null);

        bool IsUsed(int maNamHoc);

        List<NamHocModel> Search(string keyword);
        bool Exists(int maNamHoc);
    }
}
