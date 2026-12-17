using System;
using System.Collections.Generic;
using System.Text;
using Model;
using DAL.Interfaces;
using BLL.Interfaces;
namespace BLL
{
    public class HocKyBusiness : IHocKyBusiness
    {
        private readonly IHocKyRepository _repository;
        private readonly INamHocRepository _namHocRepository;
        public HocKyBusiness(IHocKyRepository repository,INamHocRepository namHocRepository)
        {
            _repository = repository;
            _namHocRepository = namHocRepository;
        }

        public List<HocKyModel> GetAll()
        {
            return _repository.GetAll();
        }

        public HocKyModel GetById(int maHocKy)
        {
            return _repository.GetById(maHocKy);
        }

        public int Insert(HocKyModel hocKy)
        {
            if (!_namHocRepository.Exists(hocKy.MaNamHoc))
            {
                return -3;
            }
            if (hocKy == null ||
                hocKy.MaNamHoc <= 0 ||
                string.IsNullOrWhiteSpace(hocKy.TenHocKy) ||
                hocKy.NgayBatDau >= hocKy.NgayKetThuc)
            {
                return -1;
            }

            hocKy.TenHocKy = hocKy.TenHocKy.Trim();

            if (_repository.IsNameExists(hocKy.TenHocKy, hocKy.MaNamHoc))
            {
                return -2;
            }

            bool result = _repository.Insert(hocKy);

            return result ? 1 : 0;
        }

        public int Update(HocKyModel hocKy)
        {
            if (!_namHocRepository.Exists(hocKy.MaNamHoc))
            {
                return -3;
            }
            if (hocKy == null ||
                hocKy.MaHocKy <= 0 ||
                hocKy.MaNamHoc <= 0 ||
                string.IsNullOrWhiteSpace(hocKy.TenHocKy) ||
                hocKy.NgayBatDau >= hocKy.NgayKetThuc)
            {
                return -1;
            }

            if (_repository.GetById(hocKy.MaHocKy) == null)
            {
                return -1;
            }

            hocKy.TenHocKy = hocKy.TenHocKy.Trim();

            if (_repository.IsNameExists(
                hocKy.TenHocKy, hocKy.MaNamHoc, hocKy.MaHocKy))
            {
                return -2;
            }

            bool result = _repository.Update(hocKy);

            return result ? 1 : 0;
        }

        public int Delete(int maHocKy)
        {
            if (maHocKy <= 0)
            {
                return -1;
            }

            if (_repository.GetById(maHocKy) == null)
            {
                return -1;
            }

            if (_repository.IsUsed(maHocKy))
            {
                return -2;
            }

            bool result = _repository.Delete(maHocKy);

            return result ? 1 : 0;
        }

        public List<HocKyModel> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _repository.GetAll();
            }

            return _repository.Search(keyword.Trim());
        }
    }
}
