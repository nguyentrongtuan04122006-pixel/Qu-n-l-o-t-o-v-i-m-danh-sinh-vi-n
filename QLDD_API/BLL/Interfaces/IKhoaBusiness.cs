using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace BLL.Interfaces
{
    public interface IKhoaBusiness
    {
        List<KhoaModel> GetAll();
        KhoaModel GetById(int maKhoa);
        int Insert(KhoaModel khoa);
        int Update(KhoaModel khoa);
        int Delete(int maKhoa);
        List<KhoaModel> Search(string keyword);
    }
}
