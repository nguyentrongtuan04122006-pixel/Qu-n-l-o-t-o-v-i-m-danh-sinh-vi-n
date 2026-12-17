using System;
using System.Collections.Generic;
using System.Text;
using Model;
namespace DAL.Interfaces
{
    public interface IKhoaRepository
    {
        List<KhoaModel> GetAll();
        KhoaModel GetById(int maKhoa);
        bool Insert(KhoaModel khoa);
        bool Update(KhoaModel khoa);
        bool Delete(int maKhoa);
        bool IsNameExists(string tenKhoa, int? excludeId = null);
        bool IsUsed(int id);
        List<KhoaModel> Search(string keyword);
    }
}
