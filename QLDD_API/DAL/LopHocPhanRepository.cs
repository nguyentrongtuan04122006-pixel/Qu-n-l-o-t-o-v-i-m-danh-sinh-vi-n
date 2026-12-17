using DAL.Helper;
using DAL.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
    public class LopHocPhanRepository : ILopHocPhanRepository
    {
        private readonly DatabaseHelper db;

        public LopHocPhanRepository(DatabaseHelper databaseHelper)
        {
            db = databaseHelper;
        }

        public List<LopHocPhanModel> GetAll()
        {
            string sql = "SELECT * FROM LopHocPhan";

            return db.Query<LopHocPhanModel>(sql).ToList();
        }

        public LopHocPhanModel GetById(int maLopHocPhan)
        {
            string sql = @"
                SELECT * FROM LopHocPhan
                WHERE MaLopHocPhan = @MaLopHocPhan";

            return db.QueryFirstOrDefault<LopHocPhanModel>(
                sql,
                new { MaLopHocPhan = maLopHocPhan }
            );
        }

        public bool Insert(LopHocPhanModel lopHocPhan)
        {
            string sql = @"
                INSERT INTO LopHocPhan
                (
                    MaLop,
                    MaMonHoc,
                    MaHocKy,
                    MaGiangVien,
                    MaKhoaHoc,
                    SiSoToiDa,
                    TrangThai
                )
                VALUES
                (
                    @MaLop,
                    @MaMonHoc,
                    @MaHocKy,
                    @MaGiangVien,
                    @MaKhoaHoc,
                    @SiSoToiDa,
                    @TrangThai
                )";

            int result = db.Execute(sql, lopHocPhan);

            return result > 0;
        }

        public bool Update(LopHocPhanModel lopHocPhan)
        {
            string sql = @"
                UPDATE LopHocPhan
                SET MaLop = @MaLop,
                    MaMonHoc = @MaMonHoc,
                    MaHocKy = @MaHocKy,
                    MaGiangVien = @MaGiangVien,
                    MaKhoaHoc = @MaKhoaHoc,
                    SiSoToiDa = @SiSoToiDa,
                    TrangThai = @TrangThai
                WHERE MaLopHocPhan = @MaLopHocPhan";

            int result = db.Execute(sql, lopHocPhan);

            return result > 0;
        }

        public bool Delete(int maLopHocPhan)
        {
            string sql = @"
                DELETE FROM LopHocPhan
                WHERE MaLopHocPhan = @MaLopHocPhan";

            int result = db.Execute(
                sql,
                new { MaLopHocPhan = maLopHocPhan }
            );

            return result > 0;
        }
        public List<LopHocPhanModel> Search(string keyword)
        {
            string sql = @"
        SELECT *
        FROM LopHocPhan
        WHERE CAST(MaLopHocPhan AS NVARCHAR(20)) LIKE @Keyword";

            var parameters = new
            {
                Keyword = "%" + keyword.Trim() + "%"
            };

            return db.Query<LopHocPhanModel>(sql, parameters).ToList();
        }
    }
}
