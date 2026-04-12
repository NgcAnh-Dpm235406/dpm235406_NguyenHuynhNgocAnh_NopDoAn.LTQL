using QLKS1.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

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
        /// Hàm đăng nhập: Kiểm tra tài khoản
        /// </summary>
        public AccountDTO Login(string user, string pass)
        {
            // 1. Câu truy vấn
            string query = string.Format("SELECT * FROM TaiKhoan WHERE TenDangNhap = N'{0}' AND MatKhau = N'{1}' AND TrangThai = 1", user, pass);

            // 2. SỬA LỖI: Chỉ truyền query, bỏ biến con và các dòng MoKetNoi/DongKetNoi
            DataTable result = DataProvider.TruyVanLayDuLieu(query);

            // 3. Kiểm tra kết quả
            if (result != null && result.Rows.Count > 0)
            {
                return new AccountDTO(result.Rows[0]);
            }
            return null;
        }
    }
}