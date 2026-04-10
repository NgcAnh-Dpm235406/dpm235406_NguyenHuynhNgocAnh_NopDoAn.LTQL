using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.DTO
{
    internal class AccountDTO
    {
        public int MaTK { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string LoaiTaiKhoan { get; set; }

        public AccountDTO(DataRow row)
        {
            this.MaTK = (int)row["MaTK"];
            this.TenDangNhap = row["TenDangNhap"].ToString();
            this.MatKhau = row["MatKhau"].ToString();
            this.HoTen = row["HoTen"].ToString();
            this.LoaiTaiKhoan = row["LoaiTaiKhoan"].ToString();
        }
    }
}
