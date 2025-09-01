using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using ThaoTacForm.DAO;
using ThaoTacForm.DTO;
using System.IO;
using System.Data.SqlClient;

namespace ThaoTacForm
{
    public partial class frm_ThongKe : Form
    {
        public frm_ThongKe()
        {
            InitializeComponent();
            Load();
        }
        void Load()
        {
            LoadChitietHDBySelect();

            LoadComBoBoxSoHoaDon(cb_SoHoaDon);
            LoadComBoBoxMaSanPham(cb_MaSP);
        }


        ChiTietHoaDonDAO chiTietDAO;
        HoaDonDAO hoaDonDAO;
        QuanAoDAO quanAoDAO;

        void LoadChitietHDBySelect()
        {
            try
            {
                chiTietDAO = new ChiTietHoaDonDAO();
                dtgv_ThongKe.DataSource = chiTietDAO.GetListChiTietHDBySelect();

                dtgv_ThongKe.Columns["id"].HeaderText = "ID";
                dtgv_ThongKe.Columns["SoHD"].HeaderText = "Số Hóa Đơn";
                dtgv_ThongKe.Columns["MaSP"].HeaderText = "Mã Sản Phẩm";
                dtgv_ThongKe.Columns["Soluong"].HeaderText = "Số Lượng Hàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi:" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void LoadChitietHD()
        {
            try
            {
                chiTietDAO = new ChiTietHoaDonDAO();
                dtgv_ThongKe.DataSource = chiTietDAO.GetListChiTietHD();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi:" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        void LoadComBoBoxSoHoaDon(ComboBox cb)
        {
            hoaDonDAO = new HoaDonDAO();
            cb.DataSource = hoaDonDAO.GetListHoaDon();

            cb.ValueMember = "Sohd";
        }
        void LoadComBoBoxMaSanPham(ComboBox cb)
        {
            quanAoDAO = new QuanAoDAO();
            cb.DataSource = quanAoDAO.GetListQuanAo();
            cb.DisplayMember = "TenSP";
            cb.ValueMember = "MaSP";
        }
        private void btn_ThemTK_Click(object sender, EventArgs e)
        {
            string soHD = cb_SoHoaDon.SelectedValue.ToString();
            string maSP = cb_MaSP.SelectedValue.ToString();
            int soLuong = (int)nr_SoLuong.Value;

            ChiTietHoaDon chiTiet = new ChiTietHoaDon(soHD, maSP, soLuong);
            if (chiTietDAO.InsertChiTietHD(chiTiet))
            {
                MessageBox.Show("Thêm chi tiết hoá đơn thành công!");
                LoadChitietHDBySelect();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không thêm vào được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_SuaTK_Click(object sender, EventArgs e)
        {
            string id = txt_ID.Text;
            string soHD = cb_SoHoaDon.SelectedValue.ToString();
            string maSP = cb_MaSP.SelectedValue.ToString();
            int soLuong = (int)nr_SoLuong.Value;

            ChiTietHoaDon chiTiet = new ChiTietHoaDon(id, soHD, maSP, soLuong);
            if (chiTietDAO.UpdateChiTietHD(chiTiet))
            {
                MessageBox.Show("Cập nhật chi tiết hoá đơn thành công!");
                LoadChitietHDBySelect();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không cập nhật  được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgv_ThongKe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_ID.Text = dtgv_ThongKe[0, dtgv_ThongKe.CurrentRow.Index].Value.ToString();
            cb_SoHoaDon.SelectedValue = dtgv_ThongKe[1, dtgv_ThongKe.CurrentRow.Index].Value.ToString();
            cb_MaSP.SelectedValue = dtgv_ThongKe[2, dtgv_ThongKe.CurrentRow.Index].Value.ToString();
            nr_SoLuong.Value = decimal.TryParse(dtgv_ThongKe[3, dtgv_ThongKe.CurrentRow.Index].Value?.ToString(), out decimal price) ? price : 0;

        }

        private void btn_ThongKe_Click(object sender, EventArgs e)
        {
            LoadChitietHD();
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            LoadChitietHDBySelect();
        }

        private void btn_XoaTK_Click(object sender, EventArgs e)
        {
            string id = txt_ID.Text;



            if (chiTietDAO.DeleteChiTietHD(id))
            {
                MessageBox.Show("Xoá chi tiết hoá đơn thành công!");
                LoadChitietHDBySelect();
            }
            else
            {
                MessageBox.Show("Lỗi:" + "Không xoá  được", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_XuatHD_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Connection.getConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("EXEC USP_GetChiTiet", conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (!reader.HasRows)
                    {
                        MessageBox.Show("Không có dữ liệu để xuất.");
                        return;
                    }

                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "CSV file (*.csv)|*.csv";
                    saveFileDialog.Title = "Lưu file hóa đơn";
                    saveFileDialog.FileName = "HoaDon.csv";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                        {
                            writer.WriteLine("BẢNG THỐNG KÊ HÓA ĐƠN");
                            writer.WriteLine("Ngày Xuất Bảng Thống Kê: " + DateTime.Now.ToString("dd/MM/yyyy"));

                            List<string> dataLines = new List<string>();
                            int soHoaDon = 0;

                            while (reader.Read())
                            {
                                string sohd = reader["Số hoá đơn"].ToString();
                                string tenSP = reader["Tên sản phẩm"].ToString();
                                string khachHang = reader["Khách hàng"].ToString();

                                string ngayBan = Convert.ToDateTime(reader["Ngày bán"]).ToString("dd/MM/yyyy");

                                string soLuong = reader["Số lượng"].ToString();

                                string thanhTien = reader["Thành tiền"].ToString() + " VND";

                                string line = $"{sohd},{tenSP},{khachHang},{ngayBan},{soLuong},{thanhTien}";
                                dataLines.Add(line);

                                soHoaDon++;
                            }

                            writer.WriteLine("Tổng số hóa đơn: " + soHoaDon);
                            writer.WriteLine();
                            
                            writer.WriteLine("Số hoá đơn,Tên sản phẩm,Khách hàng,Ngày bán,Số lượng,Thành tiền");

                            foreach (string line in dataLines)
                            {
                                writer.WriteLine(line);
                            }
                        }

                        MessageBox.Show("Xuất file CSV thành công!");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file: " + ex.Message);
            }
        }



    }
}
