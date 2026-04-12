using QLKS1.DAO;
using QLKS1.DTO;
using QLKS1.PUS;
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
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }

       
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadDanhSachKhachHang();
        }

        void LàmMớiForm()
        {
            // Xóa trắng các TextBox
            txtMaKH.Text = ""; // Hoặc để chữ "Tự động"
            txtHoTen.Clear();
            txtCCCD.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();

            // Đưa ComboBox về lựa chọn đầu tiên (thường là Việt Nam)
            if (cboQuocTich.Items.Count > 0)
            {
                cboQuocTich.SelectedIndex = 0;
            }

            // Đặt con trỏ chuột vào ô Họ Tên để người dùng nhập tiếp luôn
            txtHoTen.Focus();
        }
        void LoadDanhSachKhachHang()
        {
            // Gọi BUS để lấy dữ liệu từ SQL
            DataTable dt = KhachHangBUS.LayDanhSachKhachHang();

            // Đổ dữ liệu vào bảng
            dgvKhachHang.DataSource = dt;

            // (Tùy chọn) Chỉnh tiêu đề cột cho đẹp giống thiết kế của bạn
            if (dgvKhachHang.Columns.Count > 0)
            {
                dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
                dgvKhachHang.Columns["HoTen"].HeaderText = "Tên khách hàng";
                dgvKhachHang.Columns["CCCD"].HeaderText = "CCCD";
                dgvKhachHang.Columns["SDT"].HeaderText = "SĐT";
                dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";
                dgvKhachHang.Columns["QuocTich"].HeaderText = "Quốc tịch";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra nhập liệu cơ bản
            if (string.IsNullOrEmpty(txtHoTen.Text) || string.IsNullOrEmpty(txtCCCD.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên và CCCD!");
                return;
            }

            
            // 2. Tạo đối tượng DTO
            KhachHangDTO kh = new KhachHangDTO();
            kh.HoTen = txtHoTen.Text.Trim();
            kh.CCCD = txtCCCD.Text.Trim();
            kh.SDT = txtSDT.Text.Trim();
            kh.DiaChi = txtDiaChi.Text.Trim();
            kh.QuocTich = cboQuocTich.Text;

            // 3. Gọi DAO để lưu
            if (KhachHang_DAO.ThemKhachHang(kh))
            {
                MessageBox.Show("Thêm khách hàng thành công!");
                LoadDanhSachKhachHang(); // Cập nhật lại bảng
                LàmMớiForm();
            }
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu nhấn vào dòng hợp lệ (không phải tiêu đề)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];

                // Dùng hàm gán an toàn để tránh lỗi NullReferenceException
                txtMaKH.Text = row.Cells["MaKH"].Value?.ToString() ?? "";
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                txtCCCD.Text = row.Cells["CCCD"].Value?.ToString() ?? "";
                txtSDT.Text = row.Cells["SDT"].Value?.ToString() ?? "";
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
                string quocGia = row.Cells["QuocTich"].Value?.ToString().Trim() ?? "";

                // Kiểm tra xem trong ComboBox có chứa quốc gia này không rồi mới gán
                if (cboQuocTich.Items.Contains(quocGia))
                {
                    cboQuocTich.Text = quocGia;
                }
                else
                {
                    // Nếu không khớp, bạn có thể gán giá trị mặc định hoặc để trắng
                    cboQuocTich.SelectedIndex = -1;
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa từ danh sách!");
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                int ma = int.Parse(txtMaKH.Text);
                if (KhachHangBUS.XoaKhachHang(ma))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadDanhSachKhachHang(); // Cập nhật lại GridView
                    LàmMớiForm(); // Xóa trắng các ô nhập liệu
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }

            // Khởi tạo DTO và gán dữ liệu mới
            KhachHangDTO kh = new KhachHangDTO();
            kh.MaKH = int.Parse(txtMaKH.Text);
            kh.HoTen = txtHoTen.Text.Trim();
            kh.CCCD = txtCCCD.Text.Trim();
            kh.SDT = txtSDT.Text.Trim();
            kh.DiaChi = txtDiaChi.Text.Trim();
            kh.QuocTich = cboQuocTich.Text;

            if (KhachHangBUS.SuaKhachHang(kh))
            {
                MessageBox.Show("Cập nhật thông tin khách hàng thành công!");
                LoadDanhSachKhachHang();
                LàmMớiForm();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu đầu vào cơ bản
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(txtCCCD.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên và CCCD!");
                return;
            }

            KhachHangDTO kh = new KhachHangDTO();
            kh.HoTen = txtHoTen.Text.Trim();
            kh.CCCD = txtCCCD.Text.Trim();
            kh.SDT = txtSDT.Text.Trim();
            kh.DiaChi = txtDiaChi.Text.Trim();
            kh.QuocTich = cboQuocTich.Text;

            if (KhachHangBUS.ThemKhachHang(kh))
            {
                MessageBox.Show("Lưu thông tin khách hàng mới thành công!");
                LoadDanhSachKhachHang();
                LàmMớiForm();
            }
            else
            {
                MessageBox.Show("Lưu thất bại! Có thể do trùng CCCD hoặc lỗi kết nối.");
            }
        }
    }
}
