using System;
using System.Windows.Forms;
using ThaoTacForm.DAO;
using ThaoTacForm.DTO;

namespace ThaoTacForm
{
    public partial class frm_HoaDon : Form
    {
        public frm_HoaDon()
        {
            InitializeComponent();
            LoadHoaDon();
            LoadComBoBoxKhachHang(cb_KhachHang);
        }

       

        HoaDonDAO hoaDonDAO;
        KhachHangDAO khachHangDAO;
        void LoadHoaDon()
        {
            try
            {
                hoaDonDAO = new HoaDonDAO();
                dtgv_HoaDon.DataSource = hoaDonDAO.GetListHoaDon();

                dtgv_HoaDon.Columns["Sohd"].HeaderText = "Số Hóa Đơn";
                dtgv_HoaDon.Columns["Ngaylaphd"].HeaderText = "Ngày Lập Hóa Đơn";
                dtgv_HoaDon.Columns["Ngayban"].HeaderText = "Ngày Nhận Hàng";
                dtgv_HoaDon.Columns["MaKH"].HeaderText = "Mã Khách Hàng";

                CapNhatSoLuongHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi:" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void LoadComBoBoxKhachHang(ComboBox cb)
        {
            khachHangDAO = new KhachHangDAO();
            cb.DataSource = khachHangDAO.GetListKhachHang();
            cb.DisplayMember = "HoTen";
            cb.ValueMember = "MaKH";
        }

        private void btn_ThemHD_Click(object sender, EventArgs e)
        {
            
            
            DateTime ngayLap = dtp_NgayLap.Value.Date;
            DateTime ngayBan = dtp_NgayBan.Value.Date;
            string maKH= cb_KhachHang.SelectedValue.ToString();
            HoaDon hoaDon=new HoaDon(ngayLap,ngayBan,maKH);  
            if (hoaDonDAO.InsertHoaDon(hoaDon))
            {
                MessageBox.Show("Thêm Hoá đơn thành công!");
                LoadHoaDon();
                CapNhatSoLuongHoaDon();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không thêm vào được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_SuaHD_Click(object sender, EventArgs e)
        {
            string id = txt_SoHD.Text.Trim();
            DateTime ngayLap = dtp_NgayLap.Value.Date;
            DateTime ngayBan = dtp_NgayBan.Value.Date;
            string maKH = cb_KhachHang.SelectedValue.ToString();
            HoaDon hoaDon = new HoaDon(id,ngayLap, ngayBan, maKH);
            if (hoaDonDAO.UpdateHoaDon(hoaDon))
            {
                MessageBox.Show("Cập nhật Hoá đơn thành công!");
                LoadHoaDon();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không cập nhật vào được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgv_HoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_SoHD.Text = dtgv_HoaDon[0, dtgv_HoaDon.CurrentRow.Index].Value.ToString();
            dtp_NgayLap.Text = dtgv_HoaDon[1, dtgv_HoaDon.CurrentRow.Index].Value.ToString();
            dtp_NgayBan.Text = dtgv_HoaDon[2, dtgv_HoaDon.CurrentRow.Index].Value.ToString();
            cb_KhachHang.SelectedValue = dtgv_HoaDon[3, dtgv_HoaDon.CurrentRow.Index].Value.ToString();
           
        }

        private void btn_XoaHD_Click(object sender, EventArgs e)
        {
            string id = txt_SoHD.Text.Trim();
            if (hoaDonDAO.DeleteHoaDon(id))
            {
                MessageBox.Show("Xoá Hoá đơn thành công!");
                LoadHoaDon();
                CapNhatSoLuongHoaDon();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không Xoá được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_TimKH_Click(object sender, EventArgs e)
        {
            string id = txt_NameTimKH.Text;

            dtgv_HoaDon.DataSource = hoaDonDAO.SearchHoaDonByIDOrKhachHang(id);
        }

        private void lb_Dem_Click(object sender, EventArgs e)
        {
            txt_Dem.Text = hoaDonDAO.DemHoaDon().ToString();
        }

        private void btn_ViewHD_Click(object sender, EventArgs e)
        {
            LoadHoaDon();
        }

        private void CapNhatSoLuongHoaDon()
        {
            if (hoaDonDAO != null)
            {
                txt_Dem.Text = hoaDonDAO.DemHoaDon().ToString();
            }
        }

        private void dtgv_HoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txt_Dem_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
