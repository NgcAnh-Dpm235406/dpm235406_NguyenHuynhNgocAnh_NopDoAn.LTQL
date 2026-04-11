using QLKS1.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLKS1.DAO
{
    public class PhongDAO
    {
        private static PhongDAO instance;
        public static PhongDAO Instance
        {
            get { if (instance == null) instance = new PhongDAO(); return instance; }
            private set { instance = value; }
        }

        private PhongDAO() { }

        // 1. Lấy danh sách phòng
        public static List<PhongDTO> LayDanhSachPhong()
        {
            List<PhongDTO> danhSach = new List<PhongDTO>();

            // Sửa lại chuỗi query trong hàm LayDanhSachPhong()
            string query = @"SELECT p.MaPhong, p.TenPhong, p.MaLoai, p.TrangThai, p.TongTien, 
                        lp.TenLoai, lp.GiaNgay, lp.GiaGio, lp.SoNgay, lp.SoGio 
                 FROM Phong p 
                 INNER JOIN LoaiPhong lp ON p.MaLoai = lp.MaLoai";

            // SỬA LỖI: Chỉ truyền câu query, DataProvider sẽ tự lo phần kết nối
            DataTable data = DataProvider.TruyVanLayDuLieu(query);

            if (data != null)
            {
                foreach (DataRow item in data.Rows)
                {
                    danhSach.Add(new PhongDTO(item));
                }
            }
            return danhSach;
        }

        // 2. Thêm phòng
        public static bool ThemPhong(PhongDTO phong)
        {
            string query = string.Format(@"INSERT INTO Phong (TenPhong, MaLoai, TrangThai, TongTien) 
                                           VALUES (N'{0}', {1}, N'{2}', {3})",
                                           phong.TenPhong, phong.MaLoai, phong.TrangThai, phong.TongTien);

            // SỬA LỖI: Không truyền biến 'con' vào đây nữa
            return DataProvider.TruyVanKhongLayDuLieu(query);
        }

        // 3. Sửa phòng
        public static bool SuaPhong(PhongDTO phong)
        {
            string query = string.Format(@"UPDATE Phong 
                                           SET TenPhong = N'{0}', MaLoai = {1}, TrangThai = N'{2}', TongTien = {3} 
                                           WHERE MaPhong = {4}",
                                           phong.TenPhong, phong.MaLoai, phong.TrangThai, phong.TongTien, phong.MaPhong);

            return DataProvider.TruyVanKhongLayDuLieu(query);
        }

        // 4. Xóa phòng
        public static bool XoaPhong(int maPhong)
        {
            string query = string.Format(@"DELETE FROM Phong WHERE MaPhong = {0}", maPhong);
            return DataProvider.TruyVanKhongLayDuLieu(query);
        }

        // 5. Kiểm tra trùng tên
        public static bool KiemTraTrungTenPhong(string tenPhong)
        {
            string query = string.Format("SELECT COUNT(*) FROM Phong WHERE TenPhong = N'{0}'", tenPhong);
            DataTable result = DataProvider.TruyVanLayDuLieu(query);

            if (result != null && result.Rows.Count > 0)
            {
                int count = int.Parse(result.Rows[0][0].ToString());
                return count > 0;
            }
            return false;
        }

        // Hàm xử lý thanh toán: Đưa trạng thái về 'Trống' và tiền về 0
        public static bool ThanhToanPhong(int maPhong)
        {
            // Câu lệnh SQL cập nhật đồng thời trạng thái và tổng tiền
            string query = string.Format("UPDATE Phong SET TrangThai = N'Trống', TongTien = 0 WHERE MaPhong = {0}", maPhong);

            return DataProvider.TruyVanKhongLayDuLieu(query);
        }
    }
}