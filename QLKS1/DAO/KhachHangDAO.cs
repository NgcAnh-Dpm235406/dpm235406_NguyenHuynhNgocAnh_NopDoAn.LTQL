using QLKS1.DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace QLKS1.DAO
{
    public class KhachHang_DAO
    {
        // 1. Lấy danh sách khách hàng
        public static DataTable LayDanhSachKhachHang()
        {
            string sTruyVan = "select * from KhachHang";
            return DataProvider.TruyVanLayDuLieu(sTruyVan);
        }

        // 2. Thêm khách hàng (MaKH tự tăng nên không chèn vào)
        public static bool ThemKhachHang(KhachHangDTO kh)
        {
            string sTruyVan = string.Format(@"insert into KhachHang values(N'{0}', '{1}', '{2}', N'{3}', N'{4}')",
                kh.HoTen, kh.CCCD, kh.SDT, kh.DiaChi, kh.QuocTich);

            return DataProvider.TruyVanKhongLayDuLieu(sTruyVan);
        }

        // 3. Sửa khách hàng
        public static bool SuaKhachHang(KhachHangDTO kh)
        {
            string sTruyVan = string.Format(@"update KhachHang set HoTen=N'{0}', CCCD='{1}', SDT='{2}', DiaChi=N'{3}', QuocTich=N'{4}' where MaKH={5}",
                kh.HoTen, kh.CCCD, kh.SDT, kh.DiaChi, kh.QuocTich, kh.MaKH);

            return DataProvider.TruyVanKhongLayDuLieu(sTruyVan);
        }

        // 4. Xóa khách hàng
        public static bool XoaKhachHang(int ma)
        {
            string sTruyVan = string.Format(@"delete from KhachHang where MaKH={0}", ma);
            return DataProvider.TruyVanKhongLayDuLieu(sTruyVan);
        }

        // 5. Tìm khách hàng theo mã (Trả về DTO)
        public static KhachHangDTO TimKhachHangTheoMa(int ma)
        {
            string sTruyVan = string.Format(@"select * from KhachHang where MaKH={0}", ma);

            // SỬA LỖI TẠI ĐÂY: Phải dùng TruyVanLayDuLieu để lấy DataTable
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan);

            if (dt != null && dt.Rows.Count > 0)
            {
                KhachHangDTO kh = new KhachHangDTO();
                kh.MaKH = int.Parse(dt.Rows[0]["MaKH"].ToString());
                kh.HoTen = dt.Rows[0]["HoTen"].ToString();
                kh.CCCD = dt.Rows[0]["CCCD"].ToString();
                kh.SDT = dt.Rows[0]["SDT"].ToString();
                kh.DiaChi = dt.Rows[0]["DiaChi"].ToString();
                kh.QuocTich = dt.Rows[0]["QuocTich"].ToString();
                return kh;
            }
            return null;
        }

        // 6. TÌM KIẾM THEO TÊN HOẶC CCCD
        public static DataTable TimKiemKhachHang(string chuoiTimKiem)
        {
            string sTruyVan = string.Format(@"select * from KhachHang where HoTen like N'%{0}%' or CCCD like '%{0}%'", chuoiTimKiem);

            // SỬA LỖI TẠI ĐÂY: Bỏ MoKetNoi/DongKetNoi vì DataProvider đã tự làm rồi
            return DataProvider.TruyVanLayDuLieu(sTruyVan);
        }
    }
}