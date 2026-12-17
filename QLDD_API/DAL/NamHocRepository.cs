using DAL.Helper;
using DAL.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Text;
namespace DAL
{
    public class NamHocRepository : INamHocRepository
    {
        private readonly DatabaseHelper db;

        public NamHocRepository(DatabaseHelper databaseHelper)
        {
            db = databaseHelper;
        }

        public List<NamHocModel> GetAll()
        {
            string sql = "SELECT * FROM NamHoc";
            return db.Query<NamHocModel>(sql).ToList();
        }

        public NamHocModel GetById(int maNamHoc)
        {
            string sql = "SELECT * FROM NamHoc WHERE MaNamHoc = @MaNamHoc";
            return db.QueryFirstOrDefault<NamHocModel>(
                sql, new { MaNamHoc = maNamHoc });
        }

        public bool Insert(NamHocModel namHoc)
        {
            string sql = @"
                INSERT INTO NamHoc (TenNamHoc)
                VALUES (@TenNamHoc)";

            return db.Execute(sql, namHoc) > 0;
        }

        public bool Update(NamHocModel namHoc)
        {
            string sql = @"
                UPDATE NamHoc
                SET TenNamHoc = @TenNamHoc
                WHERE MaNamHoc = @MaNamHoc";

            return db.Execute(sql, namHoc) > 0;
        }

        public bool Delete(int maNamHoc)
        {
            string sql = "DELETE FROM NamHoc WHERE MaNamHoc = @MaNamHoc";
            return db.Execute(sql, new { MaNamHoc = maNamHoc }) > 0;
        }

        public bool IsNameExists(string tenNamHoc, int? excludeId = null)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM NamHoc
                WHERE TenNamHoc = @TenNamHoc
                AND (@ExcludeId IS NULL OR MaNamHoc <> @ExcludeId)";

            return db.ExecuteScalar<int>(sql,
                new { TenNamHoc = tenNamHoc, ExcludeId = excludeId }) > 0;
        }

        public bool IsUsed(int maNamHoc)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM HocKy
                WHERE MaNamHoc = @MaNamHoc";

            return db.ExecuteScalar<int>(sql,
                new { MaNamHoc = maNamHoc }) > 0;
        }

        public List<NamHocModel> Search(string keyword)
        {
            string sql = @"
                SELECT *
                FROM NamHoc
                WHERE TenNamHoc LIKE @Keyword";

            return db.Query<NamHocModel>(sql,
                new { Keyword = "%" + keyword.Trim() + "%" }).ToList();
        }
        public bool Exists(int maNamHoc)
        {
            string sql = @"
        SELECT COUNT(1)
        FROM NamHoc
        WHERE MaNamHoc = @MaNamHoc";

            int count = db.ExecuteScalar<int>(
                sql, new { MaNamHoc = maNamHoc });

            return count > 0;
        }
    }
}
