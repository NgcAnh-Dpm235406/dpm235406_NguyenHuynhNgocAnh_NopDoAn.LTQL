using QLKS1.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKS1.GUI
{
    public partial class frmTongQuan : Form
    {
        public frmTongQuan()
        {
            InitializeComponent();
        }

        private void frmTongQuan_Load(object sender, EventArgs e)
        {
            HienThiThongKe();
        }

        void HienThiThongKe()
        {
            try
            {
                // 1. Thống kê số lượng (Các ô màu)
                lblPhongTrong.Text = TongQuanDAO.LaySoLuongTheoTrangThai("Trống").ToString();
                lblPhongCoKhach.Text = TongQuanDAO.LaySoLuongTheoTrangThai("Có khách").ToString();
                lblPhongDaDat.Text = TongQuanDAO.LaySoLuongTheoTrangThai("Đã đặt").ToString();

                // 2. Thống kê doanh thu
                double doanhThu = TongQuanDAO.LayDoanhThuNgay();
                lblDoanhThu.Text = doanhThu.ToString("N0") + " VNĐ";

                // 3. Xử lý DataGridView dgvPhong
                DataTable dt = TongQuanDAO.LayDanhSachPhongTongQuan();

                // Vô hiệu hóa tự tạo cột để tránh bảng bị rối
                dgvPhong.AutoGenerateColumns = false;

                // KHỚP NỐI DỮ LIỆU (Dựa trên file Designer của Ngọc Anh)
                // Lưu ý: Nếu trong Designer bạn đặt tên khác, hãy đổi chữ trong ngoặc ["..."]
                if (dgvPhong.Columns["MaPhong"] != null) dgvPhong.Columns["MaPhong"].DataPropertyName = "MaPhong";
                if (dgvPhong.Columns["TenPhong"] != null) dgvPhong.Columns["TenPhong"].DataPropertyName = "TenPhong";
                if (dgvPhong.Columns["TenLoai"] != null) dgvPhong.Columns["TenLoai"].DataPropertyName = "TenLoai";
                if (dgvPhong.Columns["HoTen"] != null) dgvPhong.Columns["HoTen"].DataPropertyName = "HoTen";
                if (dgvPhong.Columns["NgayCheckOutDuKien"] != null) dgvPhong.Columns["NgayCheckOutDuKien"].DataPropertyName = "NgayCheckOutDuKien";
                if (dgvPhong.Columns["TrangThai"] != null) dgvPhong.Columns["TrangThai"].DataPropertyName = "TrangThai";

                dgvPhong.DataSource = dt;

                // Định dạng hiển thị ngày cho đẹp
                if (dgvPhong.Columns["NgayCheckOutDuKien"] != null)
                {
                    dgvPhong.Columns["NgayCheckOutDuKien"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void dgvPhong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Giả sử cột trạng thái là cột cuối cùng (index 5)
            if (dgvPhong.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
            {
                string tt = e.Value.ToString();
                if (tt == "Trống") e.CellStyle.ForeColor = System.Drawing.Color.Green;
                else if (tt == "Có khách") e.CellStyle.ForeColor = System.Drawing.Color.Red;
                else if (tt == "Đã đặt") e.CellStyle.ForeColor = System.Drawing.Color.Orange;
            }
        }

        private void dgvPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
