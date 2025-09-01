using System;
using System.Data;
using System.Data.SqlClient;
using ThaoTacForm.DTO;

namespace ThaoTacForm.DAO
{
    public class QuanAoDAO
    {
        SqlDataAdapter dataAdapter;
        SqlCommand sqlCommand;

        public QuanAoDAO() { }

        public DataTable GetListQuanAo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = Connection.getConnection())
            {
                string query = "SELECT * FROM dbo.SanPham";
                conn.Open();
                dataAdapter = new SqlDataAdapter(query, conn);
                dataAdapter.Fill(dt);
                conn.Close();
            }
            return dt;
        }

        private string GenerateNewMaSP()
        {
            using (SqlConnection conn = Connection.getConnection())
            {
                conn.Open();
                string query = "SELECT TOP 1 MaSP FROM dbo.SanPham ORDER BY CAST(SUBSTRING(MaSP, 3, LEN(MaSP)) AS INT) DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                var result = cmd.ExecuteScalar();
                conn.Close();

                if (result != null)
                {
                    string lastID = result.ToString(); 
                    int num = int.Parse(lastID.Substring(2));
                    return "SP" + (num + 1).ToString("D3");
                }
                else
                {
                    return "SP001";
                }
            }
        }

        public bool InsertQuanAo(QuanAo quanAo)
        {
            using (SqlConnection conn = Connection.getConnection())
            {
                string query = "INSERT INTO dbo.SanPham (MaSP, TenSP, Dongia, MaDM) VALUES (@MaSP, @TenSP, @Dongia, @MaDM)";
                try
                {
                    conn.Open();
                    sqlCommand = new SqlCommand(query, conn);

                    string newMaSP = GenerateNewMaSP();

                    sqlCommand.Parameters.Add("@MaSP", SqlDbType.VarChar).Value = newMaSP;
                    sqlCommand.Parameters.Add("@TenSP", SqlDbType.NVarChar).Value = quanAo.Name;
                    sqlCommand.Parameters.Add("@Dongia", SqlDbType.Money).Value = quanAo.Price;
                    sqlCommand.Parameters.Add("@MaDM", SqlDbType.VarChar).Value = quanAo.IDCategory;

                    sqlCommand.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message);
                    return false;
                }
            }
        }

        public bool UpdateQuanAo(QuanAo quanAo)
        {
            using (SqlConnection conn = Connection.getConnection())
            {
                string query = "UPDATE dbo.SanPham SET TenSP = @TenSP, Dongia = @Dongia, MaDM = @MaDM WHERE MaSP = @MaSP";
                try
                {
                    conn.Open();
                    sqlCommand = new SqlCommand(query, conn);

                    sqlCommand.Parameters.Add("@MaSP", SqlDbType.VarChar).Value = quanAo.ID;
                    sqlCommand.Parameters.Add("@TenSP", SqlDbType.NVarChar).Value = quanAo.Name;
                    sqlCommand.Parameters.Add("@Dongia", SqlDbType.Money).Value = quanAo.Price;
                    sqlCommand.Parameters.Add("@MaDM", SqlDbType.VarChar).Value = quanAo.IDCategory;

                    sqlCommand.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Lỗi khi sửa sản phẩm: " + ex.Message);
                    return false;
                }
            }
        }

        public bool DeleteQuanAo(string id)
        {
            using (SqlConnection conn = Connection.getConnection())
            {
                string query = "DELETE FROM dbo.SanPham WHERE MaSP = @MaSP";
                try
                {
                    conn.Open();
                    sqlCommand = new SqlCommand(query, conn);
                    sqlCommand.Parameters.Add("@MaSP", SqlDbType.VarChar).Value = id;
                    sqlCommand.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Lỗi khi xoá sản phẩm: " + ex.Message);
                    return false;
                }
            }
        }

        public DataTable GetListQuanAoByComBoBox(string maDM)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = Connection.getConnection())
            {
                string query = "SELECT * FROM dbo.SanPham WHERE MaDM = @MaDM";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaDM", maDM);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable SearchQuanAo(string keyword)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = Connection.getConnection())
            {
                string query = "SELECT * FROM dbo.SanPham WHERE MaSP LIKE @kw OR TenSP LIKE @kw";
                conn.Open();
                sqlCommand = new SqlCommand(query, conn);
                sqlCommand.Parameters.Add("@kw", SqlDbType.NVarChar).Value = "%" + keyword + "%";
                dataAdapter = new SqlDataAdapter(sqlCommand);
                dataAdapter.Fill(dt);
                conn.Close();
            }
            return dt;
        }

        public int DemQuanAo()
        {
            using (SqlConnection conn = Connection.getConnection())
            {
                string query = "SELECT COUNT(*) FROM dbo.SanPham";
                conn.Open();
                sqlCommand = new SqlCommand(query, conn);
                int count = (int)sqlCommand.ExecuteScalar();
                conn.Close();
                return count;
            }
        }

        public DataTable SearchQuanAoByName(string name) => SearchQuanAo(name);
    }

}
