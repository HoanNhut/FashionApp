using System;
using System.Windows.Forms;

namespace ThaoTacForm
{
    public partial class frm_QuanLyBanHang : Form
    {
        public frm_QuanLyBanHang()
        {
            InitializeComponent();
        }

        private Form currentFormChild;
        private void OpenChildForm(Form childForm)
        {
            if(currentFormChild != null)
            {
                currentFormChild.Close();
            }
                currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panel_body.Controls.Add(childForm);
            panel_body.Tag = childForm; 
            childForm.BringToFront();
            childForm.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_DanhMuc());
            label1.Text = button1.Text;
        }
        
        private void button2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_SanPham());
            label1.Text = button2.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_KhachHang());
            label1.Text = button3.Text;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            label1.Text = "Clothing Fashion Managent";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_HoaDon());
            label1.Text = button4.Text;
        }

        private void btn_ThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_ThongKe());
            label1.Text = btn_ThongKe.Text;
        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn đăng xuất!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if(result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
