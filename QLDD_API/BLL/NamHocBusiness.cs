using System;
using System.Collections.Generic;
using System.Text;
using Model;
using BLL.Interfaces;
using DAL.Interfaces;
namespace BLL
{
    public class NamHocBusiness :INamHocBusiness
    {
        private readonly INamHocRepository _repository;

        public NamHocBusiness(INamHocRepository repository)
        {
            _repository = repository;
        }

        public List<NamHocModel> GetAll()
            => _repository.GetAll();

        public NamHocModel GetById(int maNamHoc)
            => _repository.GetById(maNamHoc);

        public int Insert(NamHocModel namHoc)
        {
            if (namHoc == null ||
                string.IsNullOrWhiteSpace(namHoc.TenNamHoc))
                return -1;

            namHoc.TenNamHoc = namHoc.TenNamHoc.Trim();

            if (_repository.IsNameExists(namHoc.TenNamHoc))
                return -2;

            return _repository.Insert(namHoc) ? 1 : 0;
        }

        public int Update(NamHocModel namHoc)
        {
            if (namHoc == null || namHoc.MaNamHoc <= 0 ||
                string.IsNullOrWhiteSpace(namHoc.TenNamHoc))
                return -1;

            if (_repository.GetById(namHoc.MaNamHoc) == null)
                return -1;

            namHoc.TenNamHoc = namHoc.TenNamHoc.Trim();

            if (_repository.IsNameExists(namHoc.TenNamHoc, namHoc.MaNamHoc))
                return -2;

            return _repository.Update(namHoc) ? 1 : 0;
        }

        public int Delete(int maNamHoc)
        {
            if (maNamHoc <= 0 || _repository.GetById(maNamHoc) == null)
                return -1;

            if (_repository.IsUsed(maNamHoc))
                return -2;

            return _repository.Delete(maNamHoc) ? 1 : 0;
        }

        public List<NamHocModel> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAll();

            return _repository.Search(keyword.Trim());
        }
    }
}
