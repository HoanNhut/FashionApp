using System;
using System.Windows.Forms;
using ThaoTacForm.DAO;
using ThaoTacForm.DTO;

namespace ThaoTacForm
{
    public partial class frm_DangNhap : Form
    {
        public frm_DangNhap()
        {
            InitializeComponent();
        }
        AccountDAO accountDAO;
        private void button1_Click(object sender, EventArgs e)
        {
            string userName = txt_UserName.Text;
            string passWord=txt_PassWord.Text;

            if (Login(userName,passWord)){

                this.Hide();
                frm_QuanLyBanHang f = new frm_QuanLyBanHang();
                f.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Sai tên tài khoản hoặc mật khẩu!");
            }
        }
        bool Login(string userName, string passWord)
        {
            accountDAO = new AccountDAO();
          

            Account account = new Account(userName, passWord);
            return accountDAO.Login(account);
        }

        private void frm_DangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {

            if (MessageBox.Show("Bạn có thật sự muốn thoát chương trình?", "Thông báo", MessageBoxButtons.OKCancel) != System.Windows.Forms.DialogResult.OK)
            {
                e.Cancel = true;
            }
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txt_UserName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
