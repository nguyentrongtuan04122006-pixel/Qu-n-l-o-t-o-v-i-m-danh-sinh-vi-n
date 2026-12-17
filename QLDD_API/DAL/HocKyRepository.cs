using System;
using System.Collections.Generic;
using System.Text;
using DAL.Helper;
using DAL.Interfaces;
using Model;
using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class HocKyRepository : IHocKyRepository
    {
        private readonly DatabaseHelper db;

        public HocKyRepository(DatabaseHelper databaseHelper)
        {
            db = databaseHelper;
        }

        public List<HocKyModel> GetAll()
        {
            string sql = "SELECT * FROM HocKy";
            return db.Query<HocKyModel>(sql).ToList();
        }

        public HocKyModel GetById(int maHocKy)
        {
            string sql = "SELECT * FROM HocKy WHERE MaHocKy = @MaHocKy";
            return db.QueryFirstOrDefault<HocKyModel>(
                sql, new { MaHocKy = maHocKy });
        }

        public bool Insert(HocKyModel hocKy)
        {
            string sql = @"
                INSERT INTO HocKy
                (MaNamHoc, TenHocKy, NgayBatDau, NgayKetThuc)
                VALUES
                (@MaNamHoc, @TenHocKy, @NgayBatDau, @NgayKetThuc)";

            return db.Execute(sql, hocKy) > 0;
        }

        public bool Update(HocKyModel hocKy)
        {
            string sql = @"
                UPDATE HocKy
                SET MaNamHoc = @MaNamHoc,
                    TenHocKy = @TenHocKy,
                    NgayBatDau = @NgayBatDau,
                    NgayKetThuc = @NgayKetThuc
                WHERE MaHocKy = @MaHocKy";

            return db.Execute(sql, hocKy) > 0;
        }

        public bool Delete(int maHocKy)
        {
            string sql = "DELETE FROM HocKy WHERE MaHocKy = @MaHocKy";
            return db.Execute(sql, new { MaHocKy = maHocKy }) > 0;
        }

        public bool IsNameExists(string tenHocKy, int maNamHoc, int? excludeId = null)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM HocKy
                WHERE TenHocKy = @TenHocKy
                  AND MaNamHoc = @MaNamHoc
                  AND (@ExcludeId IS NULL OR MaHocKy <> @ExcludeId)";

            return db.ExecuteScalar<int>(sql, new
            {
                TenHocKy = tenHocKy,
                MaNamHoc = maNamHoc,
                ExcludeId = excludeId
            }) > 0;
        }

        public bool IsUsed(int maHocKy)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM LopHocPhan
                WHERE MaHocKy = @MaHocKy";

            return db.ExecuteScalar<int>(sql,
                new { MaHocKy = maHocKy }) > 0;
        }

        public List<HocKyModel> Search(string keyword)
        {
            string sql = @"
                SELECT *
                FROM HocKy
                WHERE TenHocKy LIKE @Keyword";

            return db.Query<HocKyModel>(sql,
                new { Keyword = "%" + keyword.Trim() + "%" }).ToList();
        }
    }
}
