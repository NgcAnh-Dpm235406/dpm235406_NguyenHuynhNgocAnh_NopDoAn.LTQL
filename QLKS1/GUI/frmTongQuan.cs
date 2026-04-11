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
                // 1. Cập nhật các con số thống kê nhanh
                lblPhongTrong.Text = TongQuanDAO.LaySoLuongTheoTrangThai("Trống").ToString();
                lblPhongCoKhach.Text = TongQuanDAO.LaySoLuongTheoTrangThai("Có khách").ToString();
                lblPhongDaDat.Text = TongQuanDAO.LaySoLuongTheoTrangThai("Đã đặt").ToString();

                // 2. Cập nhật doanh thu (định dạng số có dấu phẩy)
                double doanhThu = TongQuanDAO.LayDoanhThuNgay();
                lblDoanhThu.Text = doanhThu.ToString("N0") + " VNĐ";

                // 3. Đổ dữ liệu vào bảng DataGridView (dgvPhong)
                DataTable dt = TongQuanDAO.LayDanhSachPhongTongQuan();

                dgvPhong.AutoGenerateColumns = false; // Không cho tự tạo cột mới
                dgvPhong.DataSource = dt;

                // Gán lại DataPropertyName cho đúng với câu SQL ở trên
                if (dgvPhong.Columns["MaPhong"] != null) dgvPhong.Columns["MaPhong"].DataPropertyName = "MaPhong";
                if (dgvPhong.Columns["TenPhong"] != null) dgvPhong.Columns["TenPhong"].DataPropertyName = "TenPhong";
                if (dgvPhong.Columns["TenLoai"] != null) dgvPhong.Columns["TenLoai"].DataPropertyName = "TenLoai";
                if (dgvPhong.Columns["HoTen"] != null) dgvPhong.Columns["HoTen"].DataPropertyName = "HoTen";
                if (dgvPhong.Columns["NgayCheckOutDuKien"] != null) dgvPhong.Columns["NgayCheckOutDuKien"].DataPropertyName = "NgayCheckOutDuKien";
                if (dgvPhong.Columns["TrangThai"] != null) dgvPhong.Columns["TrangThai"].DataPropertyName = "TrangThai";

                // Tự động giãn các cột cho vừa khung hình
                dgvPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Định dạng ngày tháng
                if (dgvPhong.Columns["NgayCheckOutDuKien"] != null)
                {
                    dgvPhong.Columns["NgayCheckOutDuKien"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
            catch (Exception ex)
            {
                // Thông báo nếu có lỗi kết nối CSDL
                MessageBox.Show("Lỗi hiển thị dữ liệu: " + ex.Message, "Thông báo");
            }
        }
    }
}
