using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            SqlConnection con = DataProvider.MoKetNoi();
            DataTable data = DataProvider.TruyVanLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return data;
        }

        /// <summary>
        /// Thêm mới một loại phòng (bao gồm định mức ngày/giờ)
        /// </summary>
        public static bool ThemLoaiPhong(string tenLoai, decimal giaNgay, decimal giaGio, int soNgay, int soGio)
        {
            string query = string.Format(
                "INSERT INTO LoaiPhong (TenLoai, GiaNgay, GiaGio, SoNgay, SoGio) VALUES (N'{0}', {1}, {2}, {3}, {4})",
                tenLoai, giaNgay, giaGio, soNgay, soGio);

            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        /// <summary>
        /// Cập nhật thông tin loại phòng
        /// </summary>
        public static bool SuaLoaiPhong(int maLoai, string tenLoai, decimal giaNgay, decimal giaGio, int soNgay, int soGio)
        {
            string query = string.Format(
                "UPDATE LoaiPhong SET TenLoai = N'{0}', GiaNgay = {1}, GiaGio = {2}, SoNgay = {3}, SoGio = {4} WHERE MaLoai = {5}",
                tenLoai, giaNgay, giaGio, soNgay, soGio, maLoai);

            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        /// <summary>
        /// Xóa loại phòng (Lưu ý: Chỉ xóa được khi không có phòng nào thuộc loại này)
        /// </summary>
        public static bool XoaLoaiPhong(int maLoai)
        {
            string query = string.Format("DELETE FROM LoaiPhong WHERE MaLoai = {0}", maLoai);
            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
    }
}
