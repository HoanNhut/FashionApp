using System;
using System.Data;
using System.Windows.Forms;
using ThaoTacForm.DAO;
using ThaoTacForm.DTO;

namespace ThaoTacForm
{
    public partial class frm_DanhMuc : Form
    {
        public frm_DanhMuc()
        {
            InitializeComponent();
            LoadDanhMuc();
        }
        DanhMucDAO danhMucDAO;
        void LoadDanhMuc()
        {
            try
            {
                danhMucDAO = new DanhMucDAO();
                DataTable data = danhMucDAO.GetListDanhMuc();
                dtgv_DanhMuc.DataSource = data;

                dtgv_DanhMuc.Columns["MaDM"].HeaderText = "Mã Danh Mục";
                dtgv_DanhMuc.Columns["TenDanhMuc"].HeaderText = "Tên Danh Mục";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi:" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_View_Click(object sender, EventArgs e)
        {
            LoadDanhMuc();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            string name = txt_TenDanhMuc.Text;
            
            DanhMuc danhMuc = new DanhMuc(name);
            if (danhMucDAO.InsertDanhMuc(danhMuc))
            {
                MessageBox.Show("Thêm danh mục thành công!");
                LoadDanhMuc();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không thêm vào được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string id = txt_Id.Text.Trim();
            string name = txt_TenDanhMuc.Text;

            DanhMuc danhMuc = new DanhMuc(id,name);
            if (danhMucDAO.UpdateDanhMuc(danhMuc))
            {
                MessageBox.Show("Cập nhật danh mục thành công!");
                LoadDanhMuc();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không cập nhật vào được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string id = txt_Id.Text.Trim();


            if (danhMucDAO.DeleteDanhMuc(id))
            {
                MessageBox.Show("Xoá danh mục thành công!");
                LoadDanhMuc();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không xoá được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgv_DanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_Id.Text = dtgv_DanhMuc.CurrentRow.Cells[0].Value.ToString();
            txt_TenDanhMuc.Text = dtgv_DanhMuc.CurrentRow.Cells[1].Value.ToString();
           
        }

        private void btn_TimDM_Click(object sender, EventArgs e)
        {
            string tuKhoa = txt_TenDanhMuc.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadDanhMuc(); 
                return;
            }

            try
            {
                dtgv_DanhMuc.DataSource = danhMucDAO.SearchDanhMucByName(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
