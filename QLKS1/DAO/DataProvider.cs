using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.DAO
{
    internal class DataProvider
    {
        public static object Instance { get; internal set; }

        // Hàm mở kết nối - Sửa chuỗi kết nối khớp với Database QLKS2 của bạn
        public static SqlConnection MoKetNoi()
        {
            string s = @"Server=LAPTOP-EBQCS1LL;Database=QLKS2;Integrated Security=True;";
            SqlConnection KetNoi = new SqlConnection(s);
            KetNoi.Open();
            return KetNoi;
        }

        // Hàm đóng kết nối
        public static void DongKetNoi(SqlConnection KetNoi)
        {
            if (KetNoi != null && KetNoi.State == ConnectionState.Open)
            {
                KetNoi.Close();
            }
        }

        // Thực hiện truy vấn trả về bảng dữ liệu (Thay thế cho ExecuteQuery)
        public static DataTable TruyVanLayDuLieu(string sTruyVan, SqlConnection KetNoi)
        {
            SqlDataAdapter da = new SqlDataAdapter(sTruyVan, KetNoi);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // Thực hiện truy vấn không trả về dữ liệu (Thay thế cho ExecuteNonQuery)
        public static bool TruyVanKhongLayDuLieu(string sTruyVan, SqlConnection KetNoi)
        {
            try
            {
                SqlCommand cm = new SqlCommand(sTruyVan, KetNoi);
                int kq = cm.ExecuteNonQuery();
                return kq > 0; // Trả về true nếu có ít nhất 1 dòng bị ảnh hưởng
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi SQL: " + ex.Message);
                return false;
            }
        }
    }
}