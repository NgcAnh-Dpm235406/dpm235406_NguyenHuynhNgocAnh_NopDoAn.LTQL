using QLKS1.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLKS1.DAO
{
    public class PhongDAO
    {
        // Singleton Instance (Giữ lại để bạn có thể gọi theo cách cũ nếu muốn)
        private static PhongDAO instance;
        public static PhongDAO Instance
        {
            get { if (instance == null) instance = new PhongDAO(); return instance; }
            private set { instance = value; }
        }

        private PhongDAO() { }

        // 1. Hàm lấy danh sách phòng (Có JOIN để lấy đầy đủ thông tin loại phòng)
        public static List<PhongDTO> LayDanhSachPhong()
        {
            List<PhongDTO> danhSach = new List<PhongDTO>();

            // Cập nhật câu truy vấn lấy thêm SoNgay, SoGio và TongTien
            string query = @"SELECT p.*, lp.TenLoai, lp.GiaNgay, lp.GiaGio, lp.SoNgay, lp.SoGio 
                             FROM Phong p 
                             INNER JOIN LoaiPhong lp ON p.MaLoai = lp.MaLoai";

            SqlConnection con = DataProvider.MoKetNoi();
            DataTable data = DataProvider.TruyVanLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);

            foreach (DataRow item in data.Rows)
            {
                danhSach.Add(new PhongDTO(item));
            }
            return danhSach;
        }

        // 2. Hàm Thêm phòng
        public static bool ThemPhong(PhongDTO phong)
        {
            // Bổ sung thêm TongTien mặc định khi thêm phòng mới
            string query = string.Format(@"INSERT INTO Phong (TenPhong, MaLoai, TrangThai, TongTien) 
                                           VALUES (N'{0}', {1}, N'{2}', {3})",
                                           phong.TenPhong, phong.MaLoai, phong.TrangThai, phong.TongTien);

            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // 3. Hàm Sửa phòng
        public static bool SuaPhong(PhongDTO phong)
        {
            // Câu lệnh SQL phải khớp với các cột trong Database QLKS2 mà bạn đã sửa
            string query = string.Format(@"UPDATE Phong 
                                   SET TenPhong = N'{0}', MaLoai = {1}, TrangThai = N'{2}', TongTien = {3} 
                                   WHERE MaPhong = {4}",
                                           phong.TenPhong, phong.MaLoai, phong.TrangThai, phong.TongTien, phong.MaPhong);

            SqlConnection con = DataProvider.MoKetNoi();
            bool result = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return result;
        }

        // 4. Hàm Xóa phòng
        public static bool XoaPhong(int maPhong)
        {
            string query = string.Format(@"DELETE FROM Phong WHERE MaPhong = {0}", maPhong);

            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // 5. Hàm cập nhật riêng Tổng tiền (Dùng khi khách dùng thêm dịch vụ hoặc tính tiền)
        public static bool CapNhatTongTien(int maPhong, decimal tongTienMoi)
        {
            string query = string.Format("UPDATE Phong SET TongTien = {0} WHERE MaPhong = {1}", tongTienMoi, maPhong);

            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool KiemTraTrungTenPhong(string tenPhong)
        {
            // Truy vấn đếm số lượng phòng có tên giống với tên nhập vào
            string query = string.Format("SELECT COUNT(*) FROM Phong WHERE TenPhong = N'{0}'", tenPhong);

            SqlConnection con = DataProvider.MoKetNoi();
            DataTable result = DataProvider.TruyVanLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);

            // Nếu kết quả trả về > 0 nghĩa là đã bị trùng
            int count = int.Parse(result.Rows[0][0].ToString());
            return count > 0;
        }
    }
}