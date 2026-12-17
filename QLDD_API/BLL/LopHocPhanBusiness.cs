using BLL.Interfaces;
using DAL;
using DAL.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Text;
namespace BLL
{
    public class LopHocPhanBusiness : ILopHocPhanBusiness
    {
        private readonly ILopHocPhanRepository _repository;

        public LopHocPhanBusiness(ILopHocPhanRepository repository)
        {
            _repository = repository;
        }

        public List<LopHocPhanModel> GetAll()
        {
            return _repository.GetAll();
        }

        public LopHocPhanModel GetById(int maLopHocPhan)
        {
            return _repository.GetById(maLopHocPhan);
        }

        public int Insert(LopHocPhanModel lopHocPhan)
        {
            if (lopHocPhan == null ||
                string.IsNullOrWhiteSpace(lopHocPhan.MaLop) ||
                lopHocPhan.MaMonHoc <= 0 ||
                lopHocPhan.MaHocKy <= 0 ||
                lopHocPhan.MaGiangVien <= 0 ||
                lopHocPhan.SiSoToiDa <= 0)
            {
                return -1;
            }

            bool isDuplicate = _repository.GetAll()
                .Any(x => x.MaLop.Equals(
                    lopHocPhan.MaLop.Trim(),
                    StringComparison.OrdinalIgnoreCase
                ));

            if (isDuplicate)
            {
                return -2;
            }

            return _repository.Insert(lopHocPhan) ? 1 : 0;
        }

        public int Update(LopHocPhanModel lopHocPhan)
        {
            if (lopHocPhan == null ||
                string.IsNullOrWhiteSpace(lopHocPhan.MaLop) ||
                lopHocPhan.MaMonHoc <= 0 ||
                lopHocPhan.MaHocKy <= 0 ||
                lopHocPhan.MaGiangVien <= 0 ||
                lopHocPhan.SiSoToiDa <= 0)
            {
                return -1;
            }

            if (_repository.GetById(lopHocPhan.MaLopHocPhan) == null)
            {
                return -3;
            }

            bool isDuplicate = _repository.GetAll()
                .Any(x => x.MaLop.Equals(
                    lopHocPhan.MaLop.Trim(),
                    StringComparison.OrdinalIgnoreCase
                ) && x.MaLopHocPhan != lopHocPhan.MaLopHocPhan);

            if (isDuplicate)
            {
                return -2;
            }

            return _repository.Update(lopHocPhan) ? 1 : 0;
        }

        public int Delete(int maLopHocPhan)
        {
            if (_repository.GetById(maLopHocPhan) == null)
            {
                return -3;
            }

            return _repository.Delete(maLopHocPhan) ? 1 : 0;
        }
        public List<LopHocPhanModel> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _repository.GetAll();
            }

            keyword = keyword.Trim();

            return _repository.Search(keyword);
        }
    }
}
