using QLKS1.DAO;
using QLKS1.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLKS1.GUI
{
    public partial class frmQuanLyPhong : Form
    {
        int maPhongChon = -1;

        public frmQuanLyPhong()
        {
            InitializeComponent();
        }

        private void frmQuanLyPhong_Load(object sender, EventArgs e)
        {
            LoadLoaiPhong();
            // --- SỬA LỖI: Thêm danh sách vào cboTrangThai ---
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Trống");
            cboTrangThai.Items.Add("Có khách");
            cboTrangThai.Items.Add("Sửa chữa");

            VeSoDoPhong();
        }

        void LoadLoaiPhong()
        {
            DataTable dt = LoaiPhongDAO.LayDanhSachLoaiPhong();
            cboLoaiPhong.DataSource = dt;
            cboLoaiPhong.DisplayMember = "TenLoai";
            cboLoaiPhong.ValueMember = "MaLoai";
        }

        void VeSoDoPhong()
        {
            flpDanhSachPhong.Controls.Clear();
            List<PhongDTO> danhSachPhong = PhongDAO.LayDanhSachPhong();

            foreach (PhongDTO item in danhSachPhong)
            {
                Guna.UI2.WinForms.Guna2TileButton btn = new Guna.UI2.WinForms.Guna2TileButton();
                btn.Width = 110; btn.Height = 110; btn.BorderRadius = 8;
                btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btn.Text = item.TenPhong + Environment.NewLine + item.TrangThai;

                if (item.TrangThai == "Trống")
                    btn.FillColor = Color.FromArgb(46, 204, 113);
                else if (item.TrangThai == "Có khách")
                    btn.FillColor = Color.FromArgb(231, 76, 60);
                else
                    btn.FillColor = Color.FromArgb(149, 165, 166);

                btn.Click += (s, e) => {
                    maPhongChon = item.MaPhong;
                    txtTenPhong.Text = item.TenPhong;
                    cboLoaiPhong.Text = item.TenLoai;

                    // --- SỬA LỖI: Mở khóa tất cả các ô trước khi đổ dữ liệu mới ---
                    MoKhoaTatCaO();

                    txtGiaNgay.Text = item.GiaNgay.ToString("N0");
                    txtGiaGio.Text = item.GiaGio.ToString("N0");
                    txtNgay.Text = item.SoNgay.ToString();
                    txtGio.Text = item.SoGio.ToString();
                    cboTrangThai.SelectedItem = item.TrangThai; // Dùng SelectedItem thay vì Text
                    txtTienTT.Text = item.TongTien.ToString("N0") + " VNĐ";
                };
                flpDanhSachPhong.Controls.Add(btn);
            }
        }

        // Hàm hỗ trợ mở khóa để tránh bị kẹt trạng thái mờ
        void MoKhoaTatCaO()
        {
            txtGiaNgay.Enabled = true; txtNgay.Enabled = true;
            txtGiaGio.Enabled = true; txtGio.Enabled = true;
            txtGiaNgay.FillColor = Color.White; txtNgay.FillColor = Color.White;
            txtGiaGio.FillColor = Color.White; txtGio.FillColor = Color.White;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenPhong = txtTenPhong.Text.Trim();
            if (string.IsNullOrEmpty(tenPhong)) { MessageBox.Show("Nhập tên phòng!"); return; }

            if (PhongDAO.KiemTraTrungTenPhong(tenPhong))
            {
                MessageBox.Show("Tên phòng đã tồn tại!");
                return;
            }

            PhongDTO phong = new PhongDTO();
            phong.TenPhong = tenPhong;
            phong.MaLoai = (int)cboLoaiPhong.SelectedValue;
            phong.TrangThai = cboTrangThai.Text;
            phong.TongTien = 0;
            phong.TongTien = 0;

            if (PhongDAO.ThemPhong(phong))
            {
                MessageBox.Show("Thêm thành công!");
                VeSoDoPhong();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maPhongChon == -1) { MessageBox.Show("Hãy chọn phòng trên sơ đồ!"); return; }

            try
            {
                PhongDTO phong = new PhongDTO();
                phong.MaPhong = maPhongChon;
                phong.TenPhong = txtTenPhong.Text;
                phong.MaLoai = (int)cboLoaiPhong.SelectedValue;
                phong.TrangThai = cboTrangThai.Text;

                // XỬ LÝ CHUỖI TIỀN AN TOÀN:
                string cleanMoney = txtTienTT.Text.Replace(" VNĐ", "").Replace(",", "").Trim();
                if (decimal.TryParse(cleanMoney, out decimal money))
                    phong.TongTien = money;
                else
                    phong.TongTien = 0;

                if (PhongDAO.SuaPhong(phong))
                {
                    MessageBox.Show("Cập nhật thành công!");
                    VeSoDoPhong();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã chọn phòng nào chưa
            if (maPhongChon == -1)
            {
                MessageBox.Show("Vui lòng chọn phòng cần lưu thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra dữ liệu đầu vào (Validation)
            if (string.IsNullOrEmpty(txtTenPhong.Text.Trim()))
            {
                MessageBox.Show("Tên phòng không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenPhong.Focus();
                return;
            }

            try
            {
                // 3. Khởi tạo đối tượng DTO và gán giá trị từ giao diện
                PhongDTO phong = new PhongDTO();
                phong.MaPhong = maPhongChon;
                phong.TenPhong = txtTenPhong.Text.Trim();
                phong.MaLoai = (int)cboLoaiPhong.SelectedValue;

                // Lấy trạng thái từ ComboBox
                phong.TrangThai = cboTrangThai.Text;

                // Xử lý chuỗi tiền tệ (Bỏ "VNĐ" và dấu phẩy để tránh lỗi ép kiểu)
                string cleanMoney = txtTienTT.Text.Replace(" VNĐ", "").Replace(",", "").Trim();
                if (decimal.TryParse(cleanMoney, out decimal money))
                {
                    phong.TongTien = money;
                }
                else
                {
                    phong.TongTien = 0;
                }

                // 4. Gọi DAO để thực hiện cập nhật vào CSDL
                if (PhongDAO.SuaPhong(phong))
                {
                    MessageBox.Show($"Đã lưu thay đổi cho phòng {phong.TenPhong} thành công!", "Thông báo");

                    // Cập nhật lại sơ đồ phòng để hiển thị màu sắc mới
                    VeSoDoPhong();

                    // Sau khi lưu xong nên mở khóa lại các ô để tránh bị mờ
                    MoKhoaTatCaO();
                }
                else
                {
                    MessageBox.Show("Lưu thất bại! Vui lòng kiểm tra lại kết nối cơ sở dữ liệu.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi hệ thống");
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra mã phòng đã được chọn chưa
            if (maPhongChon == -1)
            {
                MessageBox.Show("Vui lòng chọn một phòng cụ thể trên sơ đồ trước khi xóa!", "Thông báo");
                return;
            }

            // 2. Chặn xóa phòng đang có khách (Tránh lỗi khóa ngoại với bảng PhieuThue)
            if (cboTrangThai.Text == "Có khách")
            {
                MessageBox.Show("Phòng đang có khách ở, không thể xóa dữ liệu này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // 3. Xác nhận xóa
            DialogResult dr = MessageBox.Show($"Bạn có thực sự muốn xóa phòng [{txtTenPhong.Text}] khỏi hệ thống?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                if (PhongDAO.XoaPhong(maPhongChon))
                {
                    MessageBox.Show("Đã xóa phòng thành công!");

                    // --- QUAN TRỌNG: Làm sạch giao diện sau khi xóa ---
                    ResetForm();

                    // Vẽ lại sơ đồ phòng để cập nhật thay đổi
                    VeSoDoPhong();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Nguyên nhân: Phòng này đang có lịch sử thuê phòng hoặc hóa đơn liên quan.");
                }
            }
        }

        // Hàm bổ trợ để xóa sạch các ô nhập liệu sau khi Xóa hoặc Thêm thành công
        void ResetForm()
        {
            maPhongChon = -1;
            txtTenPhong.Clear();
            txtGiaNgay.Clear();
            txtGiaGio.Clear();
            txtNgay.Clear();
            txtGio.Clear();
            txtTienTT.Text = "0 VNĐ";
            cboTrangThai.SelectedIndex = 0; // Đưa về mặc định "Trống"
            MoKhoaTatCaO(); // Mở khóa các ô bị mờ để sẵn sàng nhập phòng mới
        }

        private void txtGiaGio_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGiaGio.Text) && txtGiaGio.Text != "0")
            {
                txtGiaNgay.Enabled = false; txtNgay.Enabled = false;
                txtGiaNgay.FillColor = Color.LightGray; txtNgay.FillColor = Color.LightGray;
            }
            else { MoKhoaTatCaO(); }
        }

        private void txtGiaNgay_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGiaNgay.Text) && txtGiaNgay.Text != "0")
            {
                txtGiaGio.Enabled = false; txtGio.Enabled = false;
                txtGiaGio.FillColor = Color.LightGray; txtGio.FillColor = Color.LightGray;
            }
            else { MoKhoaTatCaO(); }
        }

        
    }
}