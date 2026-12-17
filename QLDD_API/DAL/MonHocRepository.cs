using System;
using System.Collections.Generic;
using System.Text;
using Model;
using DAL.Helper;
using DAL.Interfaces;

namespace DAL
{
    public class MonHocRepository : IMonHocRepository
    {
        private readonly DatabaseHelper db;

        public MonHocRepository(DatabaseHelper databaseHelper)
        {
            db = databaseHelper;
        }

        public List<MonHocModel> GetAll()
        {
            string sql = "SELECT * FROM MonHoc";

            return db.Query<MonHocModel>(sql).ToList();
        }

        public MonHocModel GetById(int maMonHoc)
        {
            string sql = @"
        SELECT * FROM MonHoc
        WHERE MaMonHoc = @MaMonHoc";

            return db.QueryFirstOrDefault<MonHocModel>(
                sql,
                new { MaMonHoc = maMonHoc }
            );
        }

        public bool Insert(MonHocModel monHoc)
        {
            string sql = @"
        INSERT INTO MonHoc (MaMon, TenMon, SoTinChi)
        VALUES (@MaMon, @TenMon, @SoTinChi)";

            int result = db.Execute(sql, monHoc);

            return result > 0;
        }
        public bool Update(MonHocModel monHoc)
        {
            string sql = @"
        UPDATE MonHoc
        SET MaMon = @MaMon,
            TenMon = @TenMon,
            SoTinChi = @SoTinChi
        WHERE MaMonHoc = @MaMonHoc";

            int result = db.Execute(sql, monHoc);

            return result > 0;
        }

        public bool Delete(int maMonHoc)
        {
            string sql = @"
        DELETE FROM MonHoc
        WHERE MaMonHoc = @MaMonHoc";

            int result = db.Execute(
                sql,
                new { MaMonHoc = maMonHoc }
            );

            return result > 0;
        }
        public bool IsUsedInClassSection(int maMonHoc)
        {
            string sql = @"
        SELECT COUNT(*)
        FROM LopHocPhan
        WHERE MaMonHoc = @MaMonHoc";

            int count = db.ExecuteScalar<int>(
                sql,
                new { MaMonHoc = maMonHoc }
            );

            return count > 0;
        }
        public List<MonHocModel> Search(string keyword)
        {
            string sql = @"
        SELECT *
        FROM MonHoc
        WHERE MaMon LIKE @Keyword
           OR TenMon LIKE @Keyword";

            var parameters = new
            {
                Keyword = "%" + keyword.Trim() + "%"
            };

            return db.Query<MonHocModel>(sql, parameters).ToList();
        }
    }
}

