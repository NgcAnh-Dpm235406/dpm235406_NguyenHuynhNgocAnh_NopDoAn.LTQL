using QLKS1.DAO;
using QLKS1.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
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
            cboTrangThai.Items.Add("Đã đặt");

            // Đảm bảo các ô nhập liệu được mở khóa khi form load
            MoKhoaTatCaO();

            // Đặt lại form về trạng thái mặc định
            ResetForm();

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

            foreach (PhongDTO phongHienTai in danhSachPhong) // Dùng tên biến rõ ràng
            {
                // Tạo biến tạm để lưu thông tin phòng này, tránh lỗi lambda
                PhongDTO item = phongHienTai;

                Guna.UI2.WinForms.Guna2TileButton btn = new Guna.UI2.WinForms.Guna2TileButton();
                btn.Width =80; btn.Height =80; btn.BorderRadius =8;
                btn.Font = new Font("Segoe UI",9, FontStyle.Bold);
                btn.Text = item.TenPhong + Environment.NewLine + item.TrangThai;

                // Đổ màu dựa theo trạng thái
                if (item.TrangThai == "Trống") btn.FillColor = Color.FromArgb(46,204,113);
                else if (item.TrangThai == "Có khách") btn.FillColor = Color.FromArgb(231,76,60);
                else if (item.TrangThai == "Đã đặt") btn.FillColor = Color.FromArgb(241,196,15);
                else btn.FillColor = Color.FromArgb(149,165,166);

                btn.Click += (s, e) => {
                    maPhongChon = item.MaPhong;
                    txtTenPhong.Text = item.TenPhong;
                    cboLoaiPhong.Text = item.TenLoai;

                    // Mở khóa trước khi đổ dữ liệu để tránh TextChanged khóa ngược lại
                    MoKhoaTatCaO();

                    txtGiaNgay.Text = item.GiaNgay.ToString("N0");
                    txtGiaGio.Text = item.GiaGio.ToString("N0");
                    txtNgay.Text = item.SoNgay.ToString();
                    txtGio.Text = item.SoGio.ToString();
                    cboTrangThai.SelectedItem = item.TrangThai;
                    // Compute temporary total from fields
                    TinhTienTamTinh();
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

            // Đảm bảo các textbox cơ bản cũng được bật
            txtTenPhong.Enabled = true;
            cboLoaiPhong.Enabled = true;
            cboTrangThai.Enabled = true;
            txtTienTT.Enabled = true;
        }

        // Tính tổng tiền tạm tính: giaNgay * soNgay + giaGio * soGio
        void TinhTienTamTinh()
        {
            decimal giaNgay =0m, giaGio =0m;
            decimal soNgay =0m, soGio =0m;
            var nfi = CultureInfo.CurrentCulture.NumberFormat;

            // Parse prices which may contain thousand separators
            string sGiaNgay = (txtGiaNgay.Text ?? "").Replace(" VNĐ", "").Trim();
            string sGiaGio = (txtGiaGio.Text ?? "").Replace(" VNĐ", "").Trim();
            decimal.TryParse(sGiaNgay, NumberStyles.Number, CultureInfo.CurrentCulture, out giaNgay);
            decimal.TryParse(sGiaGio, NumberStyles.Number, CultureInfo.CurrentCulture, out giaGio);

            // Parse days/hours
            decimal.TryParse((txtNgay.Text ?? "").Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out soNgay);
            decimal.TryParse((txtGio.Text ?? "").Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out soGio);

            decimal tong = giaNgay * soNgay + giaGio * soGio;
            txtTienTT.Text = tong.ToString("N0", CultureInfo.CurrentCulture) + " VNĐ";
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
                phong.TenPhong = txtTenPhong.Text.Trim();
                phong.MaLoai = cboLoaiPhong.SelectedValue != null ? Convert.ToInt32(cboLoaiPhong.SelectedValue) : 0;
                phong.TrangThai = cboTrangThai.Text;

                string cleanMoney = (txtTienTT.Text ?? "").Replace(" VNĐ", "").Replace(",", "").Trim();
                if (decimal.TryParse(cleanMoney, out decimal money))
                    phong.TongTien = money;
                else
                    phong.TongTien = 0;

                if (PhongDAO.SuaPhong(phong))
                {
                    MessageBox.Show("Cập nhật thành công!");
                    VeSoDoPhong();
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // legacy: keep as update/save
            if (maPhongChon == -1)
            {
                MessageBox.Show("Vui lòng chọn phòng cần lưu thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(txtTenPhong.Text.Trim()))
            {
                MessageBox.Show("Tên phòng không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenPhong.Focus();
                return;
            }

            try
            {
                PhongDTO phong = new PhongDTO();
                phong.MaPhong = maPhongChon;
                phong.TenPhong = txtTenPhong.Text.Trim();
                phong.MaLoai = cboLoaiPhong.SelectedValue != null ? Convert.ToInt32(cboLoaiPhong.SelectedValue) : 0;
                phong.TrangThai = cboTrangThai.Text;

                string cleanMoney = (txtTienTT.Text ?? "").Replace(" VNĐ", "").Replace(",", "").Trim();
                if (decimal.TryParse(cleanMoney, out decimal money))
                    phong.TongTien = money;
                else
                    phong.TongTien = 0;

                if (PhongDAO.SuaPhong(phong))
                {
                    MessageBox.Show($"Đã lưu thay đổi cho phòng {phong.TenPhong} thành công!", "Thông báo");
                    VeSoDoPhong();
                    MoKhoaTatCaO();
                    ResetForm();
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

        // New: booking handler
        private void btnDatPhong_Click(object sender, EventArgs e)
        {
            if (maPhongChon == -1)
            {
                MessageBox.Show("Vui lòng chọn phòng cần đặt trước khi đặt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Prevent booking if already occupied or under repair
            string currentStatus = cboTrangThai.Text;
            if (currentStatus == "Có khách")
            {
                MessageBox.Show("Phòng đang có khách, không thể đặt.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (currentStatus == "Sửa chữa")
            {
                MessageBox.Show("Phòng đang sửa chữa, không thể đặt.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (currentStatus == "Đã đặt")
            {
                MessageBox.Show("Phòng đã được đặt trước đó.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Confirm booking
            var dr = MessageBox.Show($"Bạn có muốn đặt phòng [{txtTenPhong.Text}] không?", "Xác nhận đặt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            try
            {
                PhongDTO phong = new PhongDTO();
                phong.MaPhong = maPhongChon;
                phong.TenPhong = txtTenPhong.Text.Trim();
                phong.MaLoai = cboLoaiPhong.SelectedValue != null ? Convert.ToInt32(cboLoaiPhong.SelectedValue) :0;
                phong.TrangThai = "Đã đặt";

                string cleanMoney = (txtTienTT.Text ?? "").Replace(" VNĐ", "").Replace(",", "").Trim();
                if (decimal.TryParse(cleanMoney, out decimal money))
                    phong.TongTien = money;
                else
                    phong.TongTien =0;

                if (PhongDAO.SuaPhong(phong))
                {
                    MessageBox.Show("Đặt phòng thành công!", "Thông báo");
                    VeSoDoPhong();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Đặt phòng thất bại! Vui lòng kiểm tra lại.", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đặt phòng: " + ex.Message, "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maPhongChon == -1)
            {
                MessageBox.Show("Vui lòng chọn một phòng cụ thể trên sơ đồ trước khi xóa!", "Thông báo");
                return;
            }

            if (cboTrangThai.Text == "Có khách")
            {
                MessageBox.Show("Phòng đang có khách ở, không thể xóa dữ liệu này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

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
            cboTrangThai.SelectedIndex =0; // Đưa về mặc định "Trống"
            MoKhoaTatCaO(); // Mở khóa các ô bị mờ để sẵn sàng nhập phòng mới
        }

        private void txtGiaGio_TextChanged(object sender, EventArgs e)
        {
            if (txtGiaGio.Focused && !string.IsNullOrEmpty(txtGiaGio.Text) && txtGiaGio.Text != "0")
            {
                txtGiaNgay.Enabled = false;
                txtGiaNgay.FillColor = Color.LightGray;
            }
            else if (string.IsNullOrEmpty(txtGiaGio.Text) || txtGiaGio.Text == "0")
            {
                MoKhoaTatCaO();
            }
            TinhTienTamTinh();
        }

        private void txtGiaNgay_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGiaNgay.Text) && txtGiaNgay.Text != "0")
            {
                txtGiaGio.Enabled = false; txtGio.Enabled = false;
                txtGiaGio.FillColor = Color.LightGray; txtGio.FillColor = Color.LightGray;
            }
            else { MoKhoaTatCaO(); }
            TinhTienTamTinh();
        }

        private void txtNgay_TextChanged(object sender, EventArgs e)
        {
            TinhTienTamTinh();
        }

        private void txtGio_TextChanged(object sender, EventArgs e)
        {
            TinhTienTamTinh();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã chọn phòng chưa
            if (maPhongChon == -1)
            {
                MessageBox.Show("Vui lòng chọn phòng cần thanh toán trên sơ đồ!", "Thông báo");
                return;
            }

            // 2. Chỉ cho phép thanh toán khi phòng đang có khách
            if (cboTrangThai.Text != "Có khách")
            {
                MessageBox.Show("Chỉ có thể thanh toán cho phòng đang ở trạng thái 'Có khách'!", "Lỗi");
                return;
            }

            // 3. Xác nhận thanh toán
            string tenPhong = txtTenPhong.Text;
            string tongTien = txtTienTT.Text; // Lấy số tiền đang hiển thị

            DialogResult dr = MessageBox.Show($"Bạn có xác nhận thanh toán cho {tenPhong}?\nSố tiền: {tongTien}",
                                              "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                //4. Gọi DAO để cập nhật Database
                if (PhongDAO.ThanhToanPhong(maPhongChon))
                {
                    // mark rental as paid
                    //PhieuThueDAO.ThanhToanPhieuThue(maPhongChon);
                    MessageBox.Show($"Thanh toán thành công cho {tenPhong}!", "Thành công");

                    //5. Cập nhật lại giao diện
                    VeSoDoPhong(); // Vẽ lại sơ đồ để phòng chuyển sang màu xanh (Trống)
                    ResetForm(); // Làm sạch các ô nhập liệu
                }
                else
                {
                    MessageBox.Show("Thanh toán thất bại, vui lòng kiểm tra lại kết nối Database!");
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}