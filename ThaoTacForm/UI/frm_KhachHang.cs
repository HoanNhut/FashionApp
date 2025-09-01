using System;
using System.Windows.Forms;
using ThaoTacForm.DAO;
using ThaoTacForm.DTO;

namespace ThaoTacForm
{
    public partial class frm_KhachHang : Form
    {
        public frm_KhachHang()
        {
            InitializeComponent();
            int tuoi = DateTime.Now.Year - dtp_NgaySinh.Value.Year + 1;
            txt_Tuoi.Text = tuoi.ToString();
            LoadKhachHang();
        }
        KhachHangDAO khachHangDAO;
        void LoadKhachHang()
        {
            try
            {
                khachHangDAO = new KhachHangDAO();
                dtgv_KhachHang.DataSource = khachHangDAO.GetListKhachHang();

                dtgv_KhachHang.Columns["MaKH"].HeaderText = "Mã Khách Hàng";
                dtgv_KhachHang.Columns["HoTen"].HeaderText = "Tên Khách Hàng";
                dtgv_KhachHang.Columns["GioiTinh"].HeaderText = "Giới Tính";
                dtgv_KhachHang.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                dtgv_KhachHang.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                dtgv_KhachHang.Columns["DienThoai"].HeaderText = "Số Điện Thoại";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi:" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_ThemKH_Click(object sender, EventArgs e)
        {
            string id = txt_MaKH.Text;
            string name = txt_TenKH.Text;
            string sex = (rd_Nam.Checked ? rd_Nam.Text : rd_Nu.Text);
            DateTime dateOfBirth = dtp_NgaySinh.Value;
            string address = txt_DiaChi.Text;
            string phone = txt_DienThoai.Text;
            KhachHang khachHang = new KhachHang(id, name, sex, dateOfBirth, address, phone);
            if (khachHangDAO.InsertKhachHang(khachHang))
            {
                MessageBox.Show("Thêm Khách hàng thành công!");
                LoadKhachHang();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không thêm vào được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgv_KhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            txt_MaKH.Text = dtgv_KhachHang[0, dtgv_KhachHang.CurrentRow.Index].Value.ToString();
            txt_TenKH.Text = dtgv_KhachHang[1, dtgv_KhachHang.CurrentRow.Index].Value.ToString();
            string gioiTinh = dtgv_KhachHang[2, dtgv_KhachHang.CurrentRow.Index].Value.ToString();
            if (gioiTinh == "Nam")
            {
                rd_Nam.Checked = true;
            }
            else if (gioiTinh == "Nữ")
            {
                rd_Nu.Checked = true;
            }
            dtp_NgaySinh.Text = dtgv_KhachHang[3, dtgv_KhachHang.CurrentRow.Index].Value.ToString();
            txt_DiaChi.Text = dtgv_KhachHang[4, dtgv_KhachHang.CurrentRow.Index].Value.ToString();
             txt_DienThoai.Text = dtgv_KhachHang[5, dtgv_KhachHang.CurrentRow.Index].Value.ToString();
        }

        private void btn_SuaKH_Click(object sender, EventArgs e)
        {
            string id = txt_MaKH.Text;
            string name = txt_TenKH.Text;
            string sex = (rd_Nam.Checked ? rd_Nam.Text : rd_Nu.Text);
            DateTime dateOfBirth = dtp_NgaySinh.Value;
            string address = txt_DiaChi.Text;
            string phone = txt_DienThoai.Text;
            KhachHang khachHang = new KhachHang(id, name, sex, dateOfBirth, address, phone);
            if (khachHangDAO.UpdateKhachHang(khachHang))
            {
                MessageBox.Show("Cập nhật Khách hàng thành công!");
                LoadKhachHang();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không cập nhật được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_XoaKH_Click(object sender, EventArgs e)
        {
            string id = txt_MaKH.Text;
            
            
            if (khachHangDAO.DeleteKhachHang(id))
            {
                MessageBox.Show("Xoá Khách hàng thành công!");
                LoadKhachHang();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không xoá được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_TimKH_Click(object sender, EventArgs e)
        {
            dtgv_KhachHang.DataSource = khachHangDAO.SearchKhachHang(txt_NameTimKH.Text);
        }

        private void btn_ViewKH_Click(object sender, EventArgs e)
        {
            LoadKhachHang();
        }

        private void dtp_NgaySinh_ValueChanged(object sender, EventArgs e)
        {
            int tuoi = DateTime.Now.Year - dtp_NgaySinh.Value.Year + 1;
            txt_Tuoi.Text = tuoi.ToString();
        }
    }
}
