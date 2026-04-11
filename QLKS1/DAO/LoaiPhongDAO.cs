using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLKS1.DAO
{
    public class LoaiPhongDAO
    {
        /// <summary>
        /// Lấy toàn bộ danh sách loại phòng để nạp vào ComboBox
        /// </summary>
        public static DataTable LayDanhSachLoaiPhong()
        {
            string query = "SELECT * FROM LoaiPhong";
            
            // SỬA LỖI: Chỉ truyền câu query
            return DataProvider.TruyVanLayDuLieu(query);
        }

        /// <summary>
        /// Thêm mới một loại phòng
        /// </summary>
        public static bool ThemLoaiPhong(string tenLoai, decimal giaNgay, decimal giaGio, int soNgay, int soGio)
        {
            string query = string.Format(
                "INSERT INTO LoaiPhong (TenLoai, GiaNgay, GiaGio, SoNgay, SoGio) VALUES (N'{0}', {1}, {2}, {3}, {4})",
                tenLoai, giaNgay, giaGio, soNgay, soGio);

            // SỬA LỖI: Bỏ truyền tham số 'con'
            return DataProvider.TruyVanKhongLayDuLieu(query);
        }

        /// <summary>
        /// Cập nhật thông tin loại phòng
        /// </summary>
        public static bool SuaLoaiPhong(int maLoai, string tenLoai, decimal giaNgay, decimal giaGio, int soNgay, int soGio)
        {
            string query = string.Format(
                "UPDATE LoaiPhong SET TenLoai = N'{0}', GiaNgay = {1}, GiaGio = {2}, SoNgay = {3}, SoGio = {4} WHERE MaLoai = {5}",
                tenLoai, giaNgay, giaGio, soNgay, soGio, maLoai);

            return DataProvider.TruyVanKhongLayDuLieu(query);
        }

        /// <summary>
        /// Xóa loại phòng
        /// </summary>
        public static bool XoaLoaiPhong(int maLoai)
        {
            string query = string.Format("DELETE FROM LoaiPhong WHERE MaLoai = {0}", maLoai);
            
            return DataProvider.TruyVanKhongLayDuLieu(query);
        }
    }
}