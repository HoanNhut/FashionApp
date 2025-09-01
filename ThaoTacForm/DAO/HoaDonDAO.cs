using System.Data;
using System.Data.SqlClient;
using ThaoTacForm.DTO;

namespace ThaoTacForm.DAO
{
    public class HoaDonDAO
    {
        SqlDataAdapter dataAdapter;
        SqlCommand sqlCommand;

        public HoaDonDAO() { }

        public DataTable GetListHoaDon()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                string query = "SELECT * FROM dbo.HoaDon";
                sqlConnection.Open();
                dataAdapter = new SqlDataAdapter(query, sqlConnection);
                dataAdapter.Fill(dataTable);
                sqlConnection.Close();
            }
            return dataTable;
        }

        private string GenerateNewID()
        {
            string newID = "HD001";
            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                sqlConnection.Open();
                string query = "SELECT TOP 1 Sohd FROM HoaDon ORDER BY Sohd DESC";
                SqlCommand cmd = new SqlCommand(query, sqlConnection);
                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string lastID = result.ToString();
                    int number = int.Parse(lastID.Substring(2)) + 1;
                    newID = "HD" + number.ToString("D3");
                }
                sqlConnection.Close();
            }
            return newID;
        }

        public bool InsertHoaDon(HoaDon hoaDon)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "INSERT INTO HoaDon VALUES (@Sohd, @NgayLaphd, @NgayBan, @MaKH)";
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);

                string newID = string.IsNullOrEmpty(hoaDon.ID) ? GenerateNewID() : hoaDon.ID;

                sqlCommand.Parameters.Add("@Sohd", SqlDbType.NVarChar).Value = newID;
                sqlCommand.Parameters.Add("@NgayLaphd", SqlDbType.DateTime).Value = hoaDon.NgayLap;
                sqlCommand.Parameters.Add("@NgayBan", SqlDbType.DateTime).Value = hoaDon.NgayBan;
                sqlCommand.Parameters.Add("@MaKH", SqlDbType.NVarChar).Value = hoaDon.IDKH;
                sqlCommand.ExecuteNonQuery();

                hoaDon.ID = newID; 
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

        public bool UpdateHoaDon(HoaDon hoaDon)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "UPDATE HoaDon SET NgayLaphd = @NgayLaphd, NgayBan = @NgayBan, MaKH = @MaKH WHERE Sohd = @Sohd";
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.Add("@Sohd", SqlDbType.NVarChar).Value = hoaDon.ID;
                sqlCommand.Parameters.Add("@NgayLaphd", SqlDbType.DateTime).Value = hoaDon.NgayLap;
                sqlCommand.Parameters.Add("@NgayBan", SqlDbType.DateTime).Value = hoaDon.NgayBan;
                sqlCommand.Parameters.Add("@MaKH", SqlDbType.NVarChar).Value = hoaDon.IDKH;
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

        public bool DeleteHoaDon(string id)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "DELETE FROM HoaDon WHERE Sohd = @Sohd";
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.Add("@Sohd", SqlDbType.NVarChar).Value = id;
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

        public DataTable SearchHoaDonByIDOrKhachHang(string keyword)
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                string query = @"
                    SELECT hd.*
                    FROM HoaDon hd
                    LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                    WHERE hd.Sohd LIKE @kw OR kh.HoTen LIKE @kw OR kh.MaKH LIKE @kw";

                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                dataAdapter = new SqlDataAdapter(sqlCommand);
                dataAdapter.Fill(dataTable);
            }
            return dataTable;
        }

        public int DemHoaDon()
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "SELECT COUNT(*) FROM HoaDon";
            sqlConnection.Open();
            sqlCommand = new SqlCommand(query, sqlConnection);
            int result = (int)sqlCommand.ExecuteScalar();
            sqlConnection.Close();
            return result;
        }
    }
}
