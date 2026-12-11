using Microsoft.Extensions.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Text;
namespace DAL.Helper
{
    public sealed class DatabaseHelper : IDatabaseHelper
    {
        //readonly: Chỉ được gán giá trị khi khai báo hoặc trong constructor.
        private readonly string _connectionString;
        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Chưa cấu hình chuỗi kết nối.");
        }
        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // Thực thi câu lệnh SQL hoặc Stored Procedure (INSERT, UPDATE, DELETE)
        // Trả về số dòng dữ liệu bị ảnh hưởng
        public int Execute(string commandText, object parameters = null, CommandType commandType = CommandType.Text)
        {
            using (var connection = CreateConnection())
            {
                return connection.Execute(commandText, parameters, commandType: commandType);
            }
        }
        // Thực thi câu lệnh SQL và trả về một giá trị duy nhất
        public T ExecuteScalar<T>(string commandText, object parameters = null, CommandType commandType = CommandType.Text)
        {
            using (var connection = CreateConnection())
            {
                return connection.ExecuteScalar<T>(commandText, parameters, commandType: commandType);
            }
        }
        // Thực thi câu lệnh SQL và trả về danh sách nhiều bản ghi
        public IEnumerable<T> Query<T>(string commandText, object parameters = null, CommandType commandType = CommandType.Text)
        {
            using (var connection = CreateConnection())
            {
                return connection.Query<T>(commandText, parameters, commandType: commandType);
            }
        }
        // Thực thi câu lệnh SQL và trả về một bản ghi đầu tiên
        // Nếu không tìm thấy dữ liệu thì trả về giá trị mặc định (thường là null)
        public T QueryFirstOrDefault<T>(string commandText, object parameters = null, CommandType commandType = CommandType.Text)
        {
            using (var connection = CreateConnection())
            {
                return connection.QueryFirstOrDefault<T>(commandText, parameters, commandType: commandType);
            }
        }
        
    }
}
