using BLL.Interfaces;
using DAL;
using DAL.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL
{
    public class MonHocBusiness : IMonHocBusiness
    {
        private readonly IMonHocRepository _res;
        public MonHocBusiness(IMonHocRepository res)
        {
            _res = res;
        }
        public List<MonHocModel> GetAll()
        {
            return _res.GetAll();
        }
        public MonHocModel GetById(int maMonHoc)
        {
            return _res.GetById(maMonHoc);
        }
        public int Insert(MonHocModel monHoc)
        {
            if (monHoc == null ||
                string.IsNullOrWhiteSpace(monHoc.MaMon) ||
                string.IsNullOrWhiteSpace(monHoc.TenMon) ||
                monHoc.SoTinChi <= 0)
            {
                return -1;
            }

            bool isDuplicate = _res.GetAll()
                .Any(x => x.MaMon.Equals(
                    monHoc.MaMon.Trim(),
                    StringComparison.OrdinalIgnoreCase
                ));

            if (isDuplicate)
            {
                return -2;
            }
            return _res.Insert(monHoc) ? 1 : 0;
        }
        public int Update(MonHocModel monHoc)
        {
            if (monHoc == null ||
                string.IsNullOrWhiteSpace(monHoc.MaMon) ||
                string.IsNullOrWhiteSpace(monHoc.TenMon) ||
                monHoc.SoTinChi <= 0)
            {
                return -1;
            }
            //StringComparison.OrdinalIgnoreCase so sánh ko phân biệt hoa thường
            bool isDuplicate = _res.GetAll()
                .Any(x => x.MaMon.Equals(
                    monHoc.MaMon.Trim(),
                    StringComparison.OrdinalIgnoreCase
                ) && x.MaMonHoc != monHoc.MaMonHoc);

            if (isDuplicate)
            {
                return -2;
            }

            return _res.Update(monHoc) ? 1 : 0;
        }
        public int Delete(int maMonHoc)
        {
            if (_res.GetById(maMonHoc) == null)
            {
                return -1;
            }
            if (_res.IsUsedInClassSection(maMonHoc))
            {
                return -3;
            }
            return _res.Delete(maMonHoc) ? 1 : 0;
        }
        public List<MonHocModel> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _res.GetAll();
            }

            keyword = keyword.Trim();

            return _res.Search(keyword);
        }
    }
}
