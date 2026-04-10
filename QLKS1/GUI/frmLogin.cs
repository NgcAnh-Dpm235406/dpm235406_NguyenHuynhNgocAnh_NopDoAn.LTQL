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
    public partial class frmLogin : Form
    {
        // Khởi tạo lớp nghiệp vụ
        AccountBUS accBus = new AccountBUS();

        public frmLogin()
        {
            InitializeComponent();
        }

        // Sự kiện khi nhấn nút Login
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtTen.Text; // Lấy từ txtTen bạn đã thiết kế
            string pass = txtMatKhau.Text; // Lấy từ txtPass bạn đã thiết kế

            AccountDTO loginAcc = accBus.CheckLogin(user, pass);

            if (loginAcc != null)
            {
                MessageBox.Show("Đăng nhập thành công! Chào " + loginAcc.HoTen);

                // Mở Form Main ở đây (Sau khi bạn tạo frmMain)
                // frmMain f = new frmMain(loginAcc);
                // this.Hide();
                // f.ShowDialog();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
            }
        }

        // Sự kiện nhấn vào nút PictureBox1 (Icon Shutdown)
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Hiện mật khẩu khi nhấn giữ chuột vào icon con mắt
        private void showPASS_MouseDown(object sender, MouseEventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = false;
        }

        private void showPASS_MouseUp(object sender, MouseEventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = true;
        }
    }
}
