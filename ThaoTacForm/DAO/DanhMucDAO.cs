using System.Data;
using System.Data.SqlClient;
using ThaoTacForm.DTO;

namespace ThaoTacForm.DAO
{
    public class DanhMucDAO
    {
        SqlDataAdapter dataAdapter;
        SqlCommand sqlCommand;

        public DanhMucDAO() { }

        public DataTable GetListDanhMuc()
        {
            DataTable data = new DataTable();
            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                string query = "SELECT * FROM dbo.DanhMuc";
                sqlConnection.Open();
                dataAdapter = new SqlDataAdapter(query, sqlConnection);
                dataAdapter.Fill(data);
                sqlConnection.Close();
            }
            return data;
        }

        public DataTable SearchDanhMucByName(string tenDanhMuc)
        {
            DataTable data = new DataTable();
            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                string query = "SELECT * FROM DanhMuc WHERE TenDanhMuc LIKE @TenDanhMuc";
                sqlConnection.Open();
                SqlCommand cmd = new SqlCommand(query, sqlConnection);
                cmd.Parameters.AddWithValue("@TenDanhMuc", "%" + tenDanhMuc + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(data);

                sqlConnection.Close();
            }
            return data;
        }

        public string GenerateNewMaDM()
        {
            string newMa = "DM001";
            using (SqlConnection conn = Connection.getConnection())
            {
                conn.Open();
                string query = "SELECT TOP 1 MaDM FROM DanhMuc ORDER BY MaDM DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string lastMa = result.ToString();
                    int number = int.Parse(lastMa.Substring(2)); 
                    number++;
                    newMa = "DM" + number.ToString("D3");
                }

                conn.Close();
            }
            return newMa;
        }

        public bool InsertDanhMuc(DanhMuc danhMuc)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "INSERT INTO DanhMuc (MaDM, TenDanhMuc) VALUES (@MaDM, @TenDanhMuc)";
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);

                string maDM = GenerateNewMaDM(); 
                sqlCommand.Parameters.Add("@MaDM", SqlDbType.NVarChar).Value = maDM;
                sqlCommand.Parameters.Add("@TenDanhMuc", SqlDbType.NVarChar).Value = danhMuc.Name;

                sqlCommand.ExecuteNonQuery();
                danhMuc.ID = maDM; 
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

        public bool UpdateDanhMuc(DanhMuc danhMuc)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "UPDATE DanhMuc SET TenDanhMuc = @TenDanhMuc WHERE MaDM = @MaDM";

            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.Add("@MaDM", SqlDbType.NVarChar).Value = danhMuc.ID;
                sqlCommand.Parameters.Add("@TenDanhMuc", SqlDbType.NVarChar).Value = danhMuc.Name;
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

        public bool DeleteDanhMuc(string id)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "DELETE FROM DanhMuc WHERE MaDM = @MaDM";

            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.Add("@MaDM", SqlDbType.NVarChar).Value = id;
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
