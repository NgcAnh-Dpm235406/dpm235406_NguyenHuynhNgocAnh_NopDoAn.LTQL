using QLKS1.DAO; // Đảm bảo đã có dòng này để gọi được lớp DAO
using QLKS1.DTO;
using QLKS1.PUS;
using System;
using System.Data;
using System.Windows.Forms;

namespace QLKS1.GUI
{
    public partial class frmHoaDon : Form
    {
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            // Tắt tự động tạo cột để dùng cột mình đã thiết kế
            dgvHoaDon.AutoGenerateColumns = false;

            // Đổ dữ liệu
            var dt = HoaDonBUS.LayTatCa();
            if (dt != null)
            {
                dgvHoaDon.DataSource = dt;
            }
        }
    }
}