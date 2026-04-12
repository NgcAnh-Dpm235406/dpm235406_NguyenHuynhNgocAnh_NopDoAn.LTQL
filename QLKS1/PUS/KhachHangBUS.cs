using QLKS1.DAO;
using QLKS1.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.PUS
{
    internal class KhachHangBUS
    {
        public static DataTable LayDanhSachKhachHang()
        {
            return KhachHang_DAO.LayDanhSachKhachHang();
        }

        public static bool ThemKhachHang(KhachHangDTO kh)
        {
            return KhachHang_DAO.ThemKhachHang(kh);
        }

        public static bool SuaKhachHang(KhachHangDTO kh)
        {
            return KhachHang_DAO.SuaKhachHang(kh);
        }

        public static bool XoaKhachHang(int ma)
        {
            return KhachHang_DAO.XoaKhachHang(ma);
        }

        public static KhachHangDTO TimKhachHangTheoMa(int ma)
        {
            return KhachHang_DAO.TimKhachHangTheoMa(ma);
        }
    }
}
