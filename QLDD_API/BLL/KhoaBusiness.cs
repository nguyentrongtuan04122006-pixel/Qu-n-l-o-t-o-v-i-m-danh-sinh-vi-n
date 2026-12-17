using BLL.Interfaces;
using DAL;
using DAL.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Text;
using BLL.Interfaces;
using DAL;
namespace BLL
{
    public class KhoaBusiness : IKhoaBusiness
    {
        private readonly IKhoaRepository _khoaRepository;

        public KhoaBusiness(IKhoaRepository khoaRepository)
        {
            _khoaRepository = khoaRepository;
        }
        public List<KhoaModel> GetAll()
        {
            return _khoaRepository.GetAll();
        }

        public KhoaModel GetById(int id)
        {
            return _khoaRepository.GetById(id);
        }
        public int Insert(KhoaModel khoa)
        {
            if (khoa == null)
            {
                return -1;
            }

            if (string.IsNullOrWhiteSpace(khoa.TenKhoa))
            {
                return -1;
            }

            khoa.TenKhoa = khoa.TenKhoa.Trim();

            if (_khoaRepository.IsNameExists(khoa.TenKhoa))
            {
                return -2;
            }

            bool result = _khoaRepository.Insert(khoa);

            if (result)
            {
                return 1;
            }

            return 0;
        }
        public int Update(KhoaModel khoa)
        {
            if (khoa == null)
            {
                return -1;
            }

            if (khoa.MaKhoa <= 0 || string.IsNullOrWhiteSpace(khoa.TenKhoa))
            {
                return -1;
            }

            khoa.TenKhoa = khoa.TenKhoa.Trim();

            KhoaModel khoaCu = _khoaRepository.GetById(khoa.MaKhoa);

            if (khoaCu == null)
            {
                return -1;
            }

            if (_khoaRepository.IsNameExists(khoa.TenKhoa, khoa.MaKhoa))
            {
                return -2;
            }

            bool result = _khoaRepository.Update(khoa);

            if (result)
            {
                return 1;
            }

            return 0;
        }
        public int Delete(int id)
        {
            if (id <= 0)
            {
                return -1;
            }

            KhoaModel khoa = _khoaRepository.GetById(id);

            if (khoa == null)
            {
                return -1;
            }

            if (_khoaRepository.IsUsed(id))
            {
                return -2;
            }

            bool result = _khoaRepository.Delete(id);

            if (result)
            {
                return 1;
            }

            return 0;
        }
        public List<KhoaModel> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _khoaRepository.GetAll();
            }
            keyword = keyword.Trim();
            return _khoaRepository.Search(keyword);
        }
    }
}
