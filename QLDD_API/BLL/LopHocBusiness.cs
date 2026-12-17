using System;
using System.Collections.Generic;
using System.Text;
using Model;
using BLL.Interfaces;
using DAL.Interfaces;
namespace BLL
{
    public class LopHocBusiness : ILopHocBusiness
    {
        private readonly ILopHocRepository _lopRepository;

        public LopHocBusiness(ILopHocRepository lopRepository)
        {
            _lopRepository = lopRepository;
        }

        // Lấy danh sách lớp
        public List<LopHocModel> GetAll()
        {
            return _lopRepository.GetAll();
        }

        // Lấy lớp theo mã
        public LopHocModel GetById(int maLop)
        {
            return _lopRepository.GetById(maLop);
        }

        // Thêm lớp
        public int Insert(LopHocModel lop)
        {
            if (lop == null ||
                string.IsNullOrWhiteSpace(lop.TenLop) ||
                lop.MaKhoaHoc <= 0)
                return -1;

            lop.TenLop = lop.TenLop.Trim();

            if (_lopRepository.IsNameExists(lop.TenLop))
                return -2;

            bool result = _lopRepository.Insert(lop);

            return result ? 1 : 0;
        }

        // Cập nhật lớp
        public int Update(LopHocModel lop)
        {
            if (lop == null ||
                lop.MaLop <= 0 ||
                string.IsNullOrWhiteSpace(lop.TenLop) ||
                lop.MaKhoaHoc <= 0)
                return -1;

            lop.TenLop = lop.TenLop.Trim();

            if (_lopRepository.GetById(lop.MaLop) == null)
                return -1;

            if (_lopRepository.IsNameExists(lop.TenLop, lop.MaLop))
                return -2;

            bool result = _lopRepository.Update(lop);

            return result ? 1 : 0;
        }

        // Xóa lớp
        public int Delete(int maLop)
        {
            if (maLop <= 0)
                return -1;

            if (_lopRepository.GetById(maLop) == null)
                return -1;

            if (_lopRepository.IsUsed(maLop))
                return -2;

            bool result = _lopRepository.Delete(maLop);

            return result ? 1 : 0;
        }

        // Tìm kiếm lớp
        public List<LopHocModel> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return _lopRepository.GetAll();

            return _lopRepository.Search(keyword.Trim());
        }
    }
}
