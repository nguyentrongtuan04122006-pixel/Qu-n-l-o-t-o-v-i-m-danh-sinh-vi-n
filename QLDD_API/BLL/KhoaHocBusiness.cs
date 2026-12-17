using System;
using System.Collections.Generic;
using System.Text;
using BLL.Interfaces;
using DAL.Interfaces;
using Model;
namespace BLL
{
    public class KhoaHocBusiness : IKhoaHocBusiness
    {
        private readonly IKhoaHocRepository _repository;

        public KhoaHocBusiness(IKhoaHocRepository repository)
        {
            _repository = repository;
        }

        public List<KhoaHocModel> GetAll()
        {
            return _repository.GetAll();
        }

        public KhoaHocModel GetById(int maKhoaHoc)
        {
            return _repository.GetById(maKhoaHoc);
        }

        public int Insert(KhoaHocModel khoaHoc)
        {
            if (khoaHoc == null ||
                string.IsNullOrWhiteSpace(khoaHoc.TenKhoaHoc) ||
                khoaHoc.NamBatDau <= 0 ||
                khoaHoc.NamKetThuc <= khoaHoc.NamBatDau)
            {
                return -1;
            }

            khoaHoc.TenKhoaHoc = khoaHoc.TenKhoaHoc.Trim();

            if (_repository.IsNameExists(khoaHoc.TenKhoaHoc))
            {
                return -2;
            }

            bool result = _repository.Insert(khoaHoc);

            return result ? 1 : 0;
        }

        public int Update(KhoaHocModel khoaHoc)
        {
            if (khoaHoc == null ||
                khoaHoc.MaKhoaHoc <= 0 ||
                string.IsNullOrWhiteSpace(khoaHoc.TenKhoaHoc) ||
                khoaHoc.NamBatDau <= 0 ||
                khoaHoc.NamKetThuc <= khoaHoc.NamBatDau)
            {
                return -1;
            }

            if (_repository.GetById(khoaHoc.MaKhoaHoc) == null)
            {
                return -1;
            }

            khoaHoc.TenKhoaHoc = khoaHoc.TenKhoaHoc.Trim();

            if (_repository.IsNameExists(
                khoaHoc.TenKhoaHoc, khoaHoc.MaKhoaHoc))
            {
                return -2;
            }

            bool result = _repository.Update(khoaHoc);

            return result ? 1 : 0;
        }

        public int Delete(int maKhoaHoc)
        {
            if (maKhoaHoc <= 0 ||
                _repository.GetById(maKhoaHoc) == null)
            {
                return -1;
            }

            if (_repository.IsUsed(maKhoaHoc))
            {
                return -2;
            }

            bool result = _repository.Delete(maKhoaHoc);

            return result ? 1 : 0;
        }

        public List<KhoaHocModel> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _repository.GetAll();
            }

            return _repository.Search(keyword.Trim());
        }
    }
}
