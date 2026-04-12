using QLKS1.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.DAO
{
    public class PhieuThueDAO
    {
        // Lấy danh sách phiếu thuê chưa thanh toán để đổ vào ComboBox ở Form Hóa đơn
        public static DataTable LayDanhSachPhieuChuaThanhToan()
        {
            string sTruyVan = "SELECT * FROM PhieuThue WHERE TrangThai = N'Chưa thanh toán'";
            return DataProvider.TruyVanLayDuLieu(sTruyVan);
        }

        // Cập nhật trạng thái phiếu sau khi đã lập hóa đơn thành công
        public static bool CapNhatTrangThaiDaThanhToan(int maPhieu)
        {
            string sTruyVan = string.Format("UPDATE PhieuThue SET TrangThai = N'Đã thanh toán' WHERE MaPhieu = {0}", maPhieu);
            return DataProvider.TruyVanKhongLayDuLieu(sTruyVan);
        }

        // Thêm phiếu thuê mới
        public static bool ThemPhieuThue(PhieuThueDTO pt)
        {
            string checkIn = pt.NgayCheckIn.ToString("yyyy-MM-dd HH:mm:ss");
            string checkOut = pt.NgayCheckOutDuKien.ToString("yyyy-MM-dd HH:mm:ss");

            string sTruyVan = string.Format(@"INSERT INTO PhieuThue (MaPhong, MaKH, NgayCheckIn, NgayCheckOutDuKien, TrangThai) 
                VALUES ({0}, {1}, '{2}', '{3}', N'{4}')",
                pt.MaPhong, pt.MaKH, checkIn, checkOut, pt.TrangThai);

            return DataProvider.TruyVanKhongLayDuLieu(sTruyVan);
        }
    }
}
