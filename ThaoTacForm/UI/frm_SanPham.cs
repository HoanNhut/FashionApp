using System;
using System.Windows.Forms;
using ThaoTacForm.DAO;
using ThaoTacForm.DTO;

namespace ThaoTacForm
{
    public partial class frm_SanPham : Form
    {
        private QuanAoDAO quanAoDAO;
        private DanhMucDAO danhMucDAO;
        private bool isLoaded = false;

        public frm_SanPham()
        {
            InitializeComponent();
            this.Load += frm_SanPham_Load;
        }

        private void frm_SanPham_Load(object sender, EventArgs e)
        {
            LoadComBoBoxDanhMuc(cb_LoaiAo);  // Load danh mục trước
            LoadSanPham();                   // Sau đó mới load sản phẩm
            isLoaded = true;
        }

        void LoadSanPham()
        {
            try
            {
                quanAoDAO = new QuanAoDAO();
                dtgv_SanPham.DataSource = quanAoDAO.GetListQuanAo();

                dtgv_SanPham.Columns["MaSP"].HeaderText = "Mã Sản Phẩm";
                dtgv_SanPham.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
                dtgv_SanPham.Columns["Dongia"].HeaderText = "Đơn Giá";
                dtgv_SanPham.Columns["MaDM"].HeaderText = "Mã Danh Mục";

                txt_DemSP.Text = quanAoDAO.DemQuanAo().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void LoadQuanAo()
        {
            try
            {
                quanAoDAO = new QuanAoDAO();
                dtgv_SanPham.DataSource = quanAoDAO.GetListQuanAo();
                txt_DemSP.Text = quanAoDAO.DemQuanAo().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void LoadComBoBoxDanhMuc(ComboBox cb)
        {
            danhMucDAO = new DanhMucDAO();
            cb.DataSource = danhMucDAO.GetListDanhMuc();
            cb.DisplayMember = "TenDanhMuc";
            cb.ValueMember = "MaDM";
        }

        private void btn_View_Click(object sender, EventArgs e)
        {
            LoadQuanAo();
        }

        private void dtgv_SanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txt_Id.Text = dtgv_SanPham[0, e.RowIndex].Value.ToString();
                txt_TenAo.Text = dtgv_SanPham[1, e.RowIndex].Value.ToString();
                nr_Gia.Value = decimal.TryParse(dtgv_SanPham[2, e.RowIndex].Value.ToString(), out decimal price) ? price : 0;
                cb_LoaiAo.SelectedValue = dtgv_SanPham[3, e.RowIndex].Value.ToString();
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string name = txt_TenAo.Text;
            float price = (float)nr_Gia.Value;
            string iDCategory = cb_LoaiAo.SelectedValue.ToString();

            QuanAo quanAo = new QuanAo(name, price, iDCategory);
            if (quanAoDAO.InsertQuanAo(quanAo))
            {
                MessageBox.Show("Thêm quần áo thành công!");
                LoadQuanAo();
            }
            else
            {
                MessageBox.Show("Lỗi: Không thêm vào được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string id = txt_Id.Text.Trim();
            string name = txt_TenAo.Text;
            float price = (float)nr_Gia.Value;
            string iDCategory = cb_LoaiAo.SelectedValue.ToString();

            QuanAo quanAo = new QuanAo(id, name, price, iDCategory);
            if (quanAoDAO.UpdateQuanAo(quanAo))
            {
                MessageBox.Show("Sửa quần áo thành công!");
                LoadQuanAo();
            }
            else
            {
                MessageBox.Show("Lỗi: Không sửa được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string id = txt_Id.Text.Trim();
            if (quanAoDAO.DeleteQuanAo(id))
            {
                MessageBox.Show("Xoá quần áo thành công");
                LoadQuanAo();
            }
            else
            {
                MessageBox.Show("Lỗi: Không xoá được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            string name = txt_NameTim.Text;
            dtgv_SanPham.DataSource = quanAoDAO.SearchQuanAoByName(name);
        }

        private void cb_LoaiAo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoaded)
            {
                string selectedMaDM = cb_LoaiAo.SelectedValue?.ToString();
                if (!string.IsNullOrEmpty(selectedMaDM))
                {
                    dtgv_SanPham.DataSource = quanAoDAO.GetListQuanAoByComBoBox(selectedMaDM);
                }
            }
        }

        private void lb_DemSP_Click(object sender, EventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void dtgv_SanPham_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
