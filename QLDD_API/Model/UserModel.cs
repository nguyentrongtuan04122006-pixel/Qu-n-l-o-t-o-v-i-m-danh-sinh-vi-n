using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class UserModel
    {
        public int MaNguoiDung { get; set; }
        public int MaVaiTro { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string TenVaiTro { get; set; } = string.Empty;
        public string? Token { get; set; }
    }
}
