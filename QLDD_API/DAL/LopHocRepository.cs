using System;
using System.Collections.Generic;
using System.Text;
using DAL.Helper;
using DAL.Interfaces;
using Model;
namespace DAL
{
    public class LopHocRepository: ILopHocRepository
    {
        private readonly DatabaseHelper db;

        public LopHocRepository(DatabaseHelper databaseHelper)
        {
            db = databaseHelper;
        }

        // Lấy tất cả lớp
        public List<LopHocModel> GetAll()
        {
            string sql = "SELECT * FROM Lop";

            return db.Query<LopHocModel>(sql).ToList();
        }

        // Lấy lớp theo mã
        public LopHocModel GetById(int maLop)
        {
            string sql = @"
                SELECT *
                FROM Lop
                WHERE MaLop = @MaLop";

            return db.QueryFirstOrDefault<LopHocModel>(
                sql,
                new { MaLop = maLop }
            );
        }

        // Thêm lớp
        public bool Insert(LopHocModel lop)
        {
            string sql = @"
                INSERT INTO Lop (TenLop, MaKhoaHoc, MaKhoa)
                VALUES (@TenLop, @MaKhoaHoc, @MaKhoa)";

            int result = db.Execute(sql, lop);

            return result > 0;
        }

        // Cập nhật lớp
        public bool Update(LopHocModel lop)
        {
            string sql = @"
                UPDATE Lop
                SET TenLop = @TenLop,
                    MaKhoaHoc = @MaKhoaHoc,
                    MaKhoa = @MaKhoa
                WHERE MaLop = @MaLop";

            int result = db.Execute(sql, lop);

            return result > 0;
        }

        // Xóa lớp
        public bool Delete(int maLop)
        {
            string sql = @"
                DELETE FROM Lop
                WHERE MaLop = @MaLop";

            int result = db.Execute(
                sql,
                new { MaLop = maLop }
            );

            return result > 0;
        }

        // Kiểm tra tên lớp đã tồn tại
        public bool IsNameExists(string tenLop, int? excludeId = null)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM Lop
                WHERE TenLop = @TenLop
                AND (@ExcludeId IS NULL OR MaLop <> @ExcludeId)";

            int count = db.ExecuteScalar<int>(
                sql,
                new { TenLop = tenLop, ExcludeId = excludeId }
            );

            return count > 0;
        }

        // Kiểm tra lớp có sinh viên đang sử dụng
        public bool IsUsed(int maLop)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM NguoiDung
                WHERE MaLop = @MaLop";

            int count = db.ExecuteScalar<int>(
                sql,
                new { MaLop = maLop }
            );

            return count > 0;
        }

        // Tìm kiếm lớp theo tên
        public List<LopHocModel> Search(string keyword)
        {
            string sql = @"
                SELECT *
                FROM Lop
                WHERE TenLop LIKE @Keyword";

            return db.Query<LopHocModel>(
                sql,
                new { Keyword = "%" + keyword.Trim() + "%" }
            ).ToList();
        }
    }
}
