using DAL.Helper;
using DAL.Interfaces;
using Microsoft.Data.SqlClient;
using Model;
using System;
using System.Collections.Generic;
using System.Text;
namespace DAL
{
    public class KhoaRepository : IKhoaRepository
    {
        private readonly DatabaseHelper _db;
        public KhoaRepository(DatabaseHelper db)
        {
            _db = db;
        }
        public List<KhoaModel> GetAll()
        {
            string sql = "SELECT * FROM Khoa";

            return _db.Query<KhoaModel>(sql).ToList();
        }

        // Lấy khoa theo mã
        public KhoaModel GetById(int id)
        {
            string sql = "SELECT * FROM Khoa WHERE MaKhoa = @id";

            return _db.QueryFirstOrDefault<KhoaModel>(sql, new { id });
        }

        // Thêm khoa
        public bool Insert(KhoaModel khoa)
        {
            string sql = @"
                INSERT INTO Khoa (TenKhoa)
                VALUES (@TenKhoa)";

            return _db.Execute(sql, khoa) > 0;
        }

        // Cập nhật khoa
        public bool Update(KhoaModel khoa)
        {
            string sql = @"
                UPDATE Khoa
                SET TenKhoa = @TenKhoa
                WHERE MaKhoa = @MaKhoa";

            return _db.Execute(sql, khoa) > 0;
        }

        // Xóa khoa
        public bool Delete(int id)
        {
            string sql = "DELETE FROM Khoa WHERE MaKhoa = @id";

            return _db.Execute(sql, new { id }) > 0;
        }
        public bool IsNameExists(string tenKhoa, int? excludeId = null)
        {
            string sql = @"
        SELECT COUNT(1)
        FROM Khoa
        WHERE TenKhoa = @TenKhoa
        AND (@ExcludeId IS NULL OR MaKhoa <> @ExcludeId)";

            return _db.ExecuteScalar<int>(
                sql,
                new { TenKhoa = tenKhoa, ExcludeId = excludeId }
            ) > 0;
        }

        public bool IsUsed(int id)
        {
            string sql = @"
        SELECT CASE WHEN
            EXISTS (SELECT 1 FROM NguoiDung WHERE MaKhoa = @id)
            OR EXISTS (SELECT 1 FROM Lop WHERE MaKhoa = @id)
        THEN 1 ELSE 0 END";

            return _db.ExecuteScalar<int>(sql, new { id }) == 1;
        }
        public List<KhoaModel> Search(string keyword)
        {
            string sql = "SELECT * FROM Khoa WHERE TenKhoa LIKE @keyword";

            var parameters = new
            {
                keyword = "%" + keyword + "%"
            };

            return _db.Query<KhoaModel>(sql, parameters).ToList();
        }
    }
}
