using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms; // Thêm để dùng MessageBox

namespace QLKS1.DAO
{
    // Đổi 'internal' thành 'public' để các class ở GUI hoặc Bus có thể sử dụng
    public class DataProvider
    {
        // Chuỗi kết nối nên để làm biến dùng chung để dễ sửa
        private static string connectionString = @"Server=LAPTOP-EBQCS1LL;Database=QLKS2;Integrated Security=True;";

        // Hàm mở kết nối
        public static SqlConnection MoKetNoi()
        {
            try
            {
                SqlConnection KetNoi = new SqlConnection(connectionString);
                if (KetNoi.State == ConnectionState.Closed)
                {
                    KetNoi.Open();
                }
                return KetNoi;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối CSDL: " + ex.Message);
                return null;
            }
        }

        // Hàm đóng kết nối
        public static void DongKetNoi(SqlConnection KetNoi)
        {
            if (KetNoi != null && KetNoi.State == ConnectionState.Open)
            {
                KetNoi.Close();
                KetNoi.Dispose(); // Giải phóng bộ nhớ
            }
        }

        // Thực hiện truy vấn SELECT (Trả về DataTable)
        public static DataTable TruyVanLayDuLieu(string sTruyVan)
        {
            DataTable dt = new DataTable();
            SqlConnection con = MoKetNoi();
            if (con == null) return null;

            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sTruyVan, con);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy dữ liệu: " + ex.Message);
            }
            finally
            {
                DongKetNoi(con);
            }
            return dt;
        }

        // Thực hiện truy vấn INSERT, UPDATE, DELETE (Trả về bool)
        public static bool TruyVanKhongLayDuLieu(string sTruyVan)
        {
            SqlConnection con = MoKetNoi();
            if (con == null) return false;

            try
            {
                SqlCommand cm = new SqlCommand(sTruyVan, con);
                int kq = cm.ExecuteNonQuery();
                return kq > 0;
            }
            catch (SqlException ex)
            {
                // Bắt lỗi cụ thể từ SQL (như lỗi CHECK constraint bạn gặp)
                MessageBox.Show("Lỗi SQL: " + ex.Message);
                return false;
            }
            finally
            {
                DongKetNoi(con);
            }
        }
    }
}