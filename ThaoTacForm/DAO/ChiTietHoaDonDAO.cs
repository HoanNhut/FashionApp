using System.Data;
using System.Data.SqlClient;
using ThaoTacForm.DTO;

namespace ThaoTacForm.DAO
{
    public class ChiTietHoaDonDAO
    {
        SqlDataAdapter dataAdapter;
        SqlCommand sqlCommand;

        public ChiTietHoaDonDAO() { }

        public DataTable GetListChiTietHDBySelect()
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                string query = "SELECT * FROM dbo.ChiTiet";
                sqlConnection.Open();
                dataAdapter = new SqlDataAdapter(query, sqlConnection);
                dataAdapter.Fill(dataTable);
                sqlConnection.Close();
            }
            return dataTable;
        }

        public DataTable GetListChiTietHD()
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                string query = "EXEC USP_GetChitiet";
                sqlConnection.Open();
                dataAdapter = new SqlDataAdapter(query, sqlConnection);
                dataAdapter.Fill(dataTable);
                sqlConnection.Close();
            }
            return dataTable;
        }

        private string GenerateNewID()
        {
            string newID = "CT001";
            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                sqlConnection.Open();
                string query = "SELECT TOP 1 id FROM ChiTiet ORDER BY id DESC";
                SqlCommand cmd = new SqlCommand(query, sqlConnection);
                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string lastID = result.ToString();
                    int number = int.Parse(lastID.Substring(2)) + 1;
                    newID = "CT" + number.ToString("D3");
                }
                sqlConnection.Close();
            }
            return newID;
        }

        public bool InsertChiTietHD(ChiTietHoaDon chiTiet)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "INSERT INTO ChiTiet VALUES (@id, @Sohd, @MaSP, @SoLuong)";
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);

                string newID = string.IsNullOrEmpty(chiTiet.Id) ? GenerateNewID() : chiTiet.Id;

                sqlCommand.Parameters.Add("@id", SqlDbType.NVarChar).Value = newID;
                sqlCommand.Parameters.Add("@Sohd", SqlDbType.NVarChar).Value = chiTiet.IdHD;
                sqlCommand.Parameters.Add("@MaSP", SqlDbType.NVarChar).Value = chiTiet.IdSP;
                sqlCommand.Parameters.Add("@SoLuong", SqlDbType.Int).Value = chiTiet.Quantity;

                sqlCommand.ExecuteNonQuery();
                chiTiet.Id = newID; 
            }
            catch
            {
                return false;
            }
            finally
            {
                sqlConnection.Close();
            }
            return true;
        }

        public bool UpdateChiTietHD(ChiTietHoaDon chiTiet)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "UPDATE ChiTiet SET Sohd = @Sohd, MaSP = @MaSP, SoLuong = @SoLuong WHERE id = @id";
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);

                sqlCommand.Parameters.Add("@id", SqlDbType.NVarChar).Value = chiTiet.Id;
                sqlCommand.Parameters.Add("@Sohd", SqlDbType.NVarChar).Value = chiTiet.IdHD;
                sqlCommand.Parameters.Add("@MaSP", SqlDbType.NVarChar).Value = chiTiet.IdSP;
                sqlCommand.Parameters.Add("@SoLuong", SqlDbType.Int).Value = chiTiet.Quantity;

                sqlCommand.ExecuteNonQuery();
            }
            catch
            {
                return false;
            }
            finally
            {
                sqlConnection.Close();
            }
            return true;
        }

        public bool DeleteChiTietHD(string id)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "DELETE FROM ChiTiet WHERE id = @id";
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.Add("@id", SqlDbType.NVarChar).Value = id;
                sqlCommand.ExecuteNonQuery();
            }
            catch
            {
                return false;
            }
            finally
            {
                sqlConnection.Close();
            }
            return true;
        }
    }
}
