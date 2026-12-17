using DAL.Helper;
using DAL.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace DAL
{
        public class KhoaHocRepository : IKhoaHocRepository
        {
            private readonly DatabaseHelper db;

            public KhoaHocRepository(DatabaseHelper databaseHelper)
            {
                db = databaseHelper;
            }

            public List<KhoaHocModel> GetAll()
            {
                string sql = "SELECT * FROM KhoaHoc";
                return db.Query<KhoaHocModel>(sql).ToList();
            }

            public KhoaHocModel GetById(int maKhoaHoc)
            {
                string sql = "SELECT * FROM KhoaHoc WHERE MaKhoaHoc = @MaKhoaHoc";
                return db.QueryFirstOrDefault<KhoaHocModel>(
                    sql, new { MaKhoaHoc = maKhoaHoc });
            }

            public bool Insert(KhoaHocModel khoaHoc)
            {
                string sql = @"
                INSERT INTO KhoaHoc (TenKhoaHoc, NamBatDau, NamKetThuc)
                VALUES (@TenKhoaHoc, @NamBatDau, @NamKetThuc)";

                return db.Execute(sql, khoaHoc) > 0;
            }

            public bool Update(KhoaHocModel khoaHoc)
            {
                string sql = @"
                UPDATE KhoaHoc
                SET TenKhoaHoc = @TenKhoaHoc,
                    NamBatDau = @NamBatDau,
                    NamKetThuc = @NamKetThuc
                WHERE MaKhoaHoc = @MaKhoaHoc";

                return db.Execute(sql, khoaHoc) > 0;
            }

            public bool Delete(int maKhoaHoc)
            {
                string sql = "DELETE FROM KhoaHoc WHERE MaKhoaHoc = @MaKhoaHoc";
                return db.Execute(sql, new { MaKhoaHoc = maKhoaHoc }) > 0;
            }

            public bool IsNameExists(string tenKhoaHoc, int? excludeId = null)
            {
                string sql = @"
                SELECT COUNT(1)
                FROM KhoaHoc
                WHERE TenKhoaHoc = @TenKhoaHoc
                AND (@ExcludeId IS NULL OR MaKhoaHoc <> @ExcludeId)";

                int count = db.ExecuteScalar<int>(sql, new
                {
                    TenKhoaHoc = tenKhoaHoc,
                    ExcludeId = excludeId
                });

                return count > 0;
            }

            public bool IsUsed(int maKhoaHoc)
            {
                string sql = @"
                SELECT COUNT(1)
                FROM Lop
                WHERE MaKhoaHoc = @MaKhoaHoc";

                int count = db.ExecuteScalar<int>(
                    sql, new { MaKhoaHoc = maKhoaHoc });

                return count > 0;
            }

            public List<KhoaHocModel> Search(string keyword)
            {
                string sql = @"
                SELECT *
                FROM KhoaHoc
                WHERE TenKhoaHoc LIKE @Keyword";

                return db.Query<KhoaHocModel>(sql,
                    new { Keyword = "%" + keyword.Trim() + "%" }).ToList();
            }
        }
}
