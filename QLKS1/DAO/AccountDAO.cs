using QLKS1.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.DAO
{
    public class AccountDAO
    {
        private static AccountDAO instance;
        public static AccountDAO Instance
        {
            get { if (instance == null) instance = new AccountDAO(); return instance; }
            private set { instance = value; }
        }

        private AccountDAO() { }

        /// <summary>
        /// Hàm đăng nhập: Kiểm tra tài khoản và trả về đối tượng AccountDTO
        /// </summary>
        public AccountDTO Login(string user, string pass)
        {
            // 1. Cập nhật câu truy vấn dùng đúng tên bảng TaiKhoan trong SQL mới
            string query = string.Format("SELECT * FROM TaiKhoan WHERE TenDangNhap = '{0}' AND MatKhau = '{1}' AND TrangThai = 1", user, pass);

            // 2. SỬA LỖI: Sử dụng phương thức tĩnh của DataProvider để đồng bộ dự án
            SqlConnection con = DataProvider.MoKetNoi();
            DataTable result = DataProvider.TruyVanLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);

            // 3. Kiểm tra kết quả
            if (result != null && result.Rows.Count > 0)
            {
                return new AccountDTO(result.Rows[0]);
            }
            return null;
        }
    }
}