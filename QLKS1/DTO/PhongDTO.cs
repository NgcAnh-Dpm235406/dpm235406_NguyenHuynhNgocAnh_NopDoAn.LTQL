using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.DTO
{
    public class PhongDTO
    {
        // --- Thuộc tính gốc từ bảng Phong ---
        public int MaPhong { get; set; }
        public string TenPhong { get; set; }
        public int MaLoai { get; set; }
        public string TrangThai { get; set; }
        public decimal TongTien { get; set; } // Cột mới thêm để lưu tiền tạm tính

        // --- Thuộc tính bổ trợ lấy từ bảng LoaiPhong (Khi dùng JOIN) ---
        public string TenLoai { get; set; }
        public decimal GiaNgay { get; set; }
        public decimal GiaGio { get; set; }
        public int SoNgay { get; set; } // Định mức số ngày
        public int SoGio { get; set; }  // Định mức số giờ

        // 1. Hàm khởi tạo không tham số
        public PhongDTO() { }

        // 2. Hàm khởi tạo từ DataRow (Chuyển dữ liệu từ SQL sang C#)
        public PhongDTO(DataRow row)
        {
            // Lấy dữ liệu từ bảng Phong
            this.MaPhong = (int)row["MaPhong"];
            this.TenPhong = row["TenPhong"].ToString();
            this.MaLoai = (int)row["MaLoai"];
            this.TrangThai = row["TrangThai"].ToString();

            // Lấy Tổng tiền (Phòng ngừa lỗi nếu cột này null trong SQL)
            if (row.Table.Columns.Contains("TongTien") && row["TongTien"] != DBNull.Value)
                this.TongTien = (decimal)row["TongTien"];
            else
                this.TongTien = 0;

            // --- Kiểm tra và lấy dữ liệu JOIN từ bảng LoaiPhong ---

            if (row.Table.Columns.Contains("TenLoai"))
                this.TenLoai = row["TenLoai"].ToString();

            if (row.Table.Columns.Contains("GiaNgay"))
                this.GiaNgay = (decimal)row["GiaNgay"];

            if (row.Table.Columns.Contains("GiaGio"))
                this.GiaGio = (decimal)row["GiaGio"];

            if (row.Table.Columns.Contains("SoNgay"))
                this.SoNgay = (int)row["SoNgay"];

            if (row.Table.Columns.Contains("SoGio"))
                this.SoGio = (int)row["SoGio"];
        }
    }
}