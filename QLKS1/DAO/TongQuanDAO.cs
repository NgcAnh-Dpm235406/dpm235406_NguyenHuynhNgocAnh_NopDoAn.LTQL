using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.DAO
{
    public class TongQuanDAO
    {
        // Lấy số lượng phòng theo trạng thái
        // 1. Hàm đếm số lượng phòng theo trạng thái (Dùng cho 3 ô màu đầu tiên)
        public static int LaySoLuongTheoTrangThai(string trangThai)
        {
            // Thêm N trước chuỗi để hỗ trợ tiếng Việt có dấu trong SQL
            string query = string.Format("SELECT COUNT(*) FROM Phong WHERE TrangThai = N'{0}'", trangThai);
            DataTable data = DataProvider.TruyVanLayDuLieu(query);
            return data.Rows.Count > 0 ? Convert.ToInt32(data.Rows[0][0]) : 0;
        }

        // 2. Hàm tính doanh thu trong ngày (Dùng cho ô màu xanh dương)
        public static double LayDoanhThuNgay()
        {
            // Truy vấn tổng tiền từ bảng HoaDon với ngày thanh toán là hôm nay
            string query = "SELECT SUM(TongTien) FROM HoaDon WHERE CAST(NgayThanhToan AS DATE) = CAST(GETDATE() AS DATE)";
            DataTable data = DataProvider.TruyVanLayDuLieu(query);
            if (data.Rows.Count > 0 && data.Rows[0][0] != DBNull.Value)
                return Convert.ToDouble(data.Rows[0][0]);
            return 0;
        }

        // 3. Hàm lấy danh sách phòng để hiển thị lên DataGridView
       
        public static DataTable LayDanhSachPhongTongQuan()
        {
            // Alias TenKhachHang AS HoTen để khớp với DataPropertyName trong grid
            string query = @"SELECT P.MaPhong, P.TenPhong, L.TenLoai, 
                            KH.TenKhachHang AS HoTen, PT.NgayCheckOutDuKien, P.TrangThai
                     FROM Phong P
                     INNER JOIN LoaiPhong L ON P.MaLoai = L.MaLoai
                     LEFT JOIN PhieuThue PT ON P.MaPhong = PT.MaPhong AND PT.TrangThai = N'Chưa thanh toán'
                     LEFT JOIN KhachHang KH ON PT.MaKhachHang = KH.MaKhachHang";

            // Use DataProvider's existing method that manages connection internally
            DataTable dt = DataProvider.TruyVanLayDuLieu(query);
            return dt;
        }
    }
}
