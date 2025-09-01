using System.Data;
using System.Data.SqlClient;
using ThaoTacForm.DTO;

namespace ThaoTacForm.DAO
{
    public class KhachHangDAO
    {
        SqlDataAdapter dataAdapter;
        SqlCommand sqlCommand;
        public KhachHangDAO() { }

        public DataTable GetListKhachHang()
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                string query = "SELECT MaKH, HoTen, GioiTinh, NgaySinh, DiaChi, DienThoai FROM dbo.KhachHang";
                sqlConnection.Open();
                dataAdapter = new SqlDataAdapter(query, sqlConnection);
                dataAdapter.Fill(dataTable);
                sqlConnection.Close();
            }
            return dataTable;
        }

        private string TaoMaKH()
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "SELECT TOP 1 MaKH FROM dbo.KhachHang ORDER BY MaKH DESC";
            sqlCommand = new SqlCommand(query, sqlConnection);

            sqlConnection.Open();
            object result = sqlCommand.ExecuteScalar();
            sqlConnection.Close();

            if (result != null)
            {
                string lastID = result.ToString(); 
                int num = int.Parse(lastID.Substring(2)); 
                return "KH" + (num + 1).ToString("D3"); 
            }
            else
            {
                return "KH001";
            }
        }

        public bool InsertKhachHang(KhachHang khachHang)
        {
            SqlConnection sqlConnection = Connection.getConnection();

            string idKH = string.IsNullOrWhiteSpace(khachHang.ID) ? TaoMaKH() : khachHang.ID;

            string query = "INSERT INTO dbo.KhachHang (MaKH, HoTen, GioiTinh, NgaySinh, DiaChi, DienThoai) " +
                           "VALUES (@MaKH, @HoTen, @GioiTinh, @NgaySinh, @DiaChi, @DienThoai)";
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.AddWithValue("@MaKH", idKH);
                sqlCommand.Parameters.AddWithValue("@HoTen", khachHang.Name);
                sqlCommand.Parameters.AddWithValue("@GioiTinh", khachHang.Sex);
                sqlCommand.Parameters.AddWithValue("@NgaySinh", khachHang.DateOfBirth);
                sqlCommand.Parameters.AddWithValue("@DiaChi", khachHang.Address);
                sqlCommand.Parameters.AddWithValue("@DienThoai", khachHang.PhoneNumber);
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

        public bool UpdateKhachHang(KhachHang khachHang)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "UPDATE dbo.KhachHang SET HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, DiaChi = @DiaChi, DienThoai = @DienThoai WHERE MaKH = @MaKH";

            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.AddWithValue("@MaKH", khachHang.ID);
                sqlCommand.Parameters.AddWithValue("@HoTen", khachHang.Name);
                sqlCommand.Parameters.AddWithValue("@GioiTinh", khachHang.Sex);
                sqlCommand.Parameters.AddWithValue("@NgaySinh", khachHang.DateOfBirth);
                sqlCommand.Parameters.AddWithValue("@DiaChi", khachHang.Address);
                sqlCommand.Parameters.AddWithValue("@DienThoai", khachHang.PhoneNumber);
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

        public bool DeleteKhachHang(string id)
        {
            SqlConnection sqlConnection = Connection.getConnection();
            string query = "DELETE FROM dbo.KhachHang WHERE MaKH = @MaKH";
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.AddWithValue("@MaKH", id);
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

        public DataTable SearchKhachHang(string keyword)
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                string query = "SELECT MaKH AS [Mã KH], HoTen AS [Họ tên], GioiTinh AS [Giới tính], NgaySinh AS [Ngày sinh], DiaChi AS [Địa chỉ], DienThoai AS [SĐT] " +
                               "FROM dbo.KhachHang WHERE MaKH LIKE @Keyword OR HoTen LIKE @Keyword";
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                dataAdapter = new SqlDataAdapter(sqlCommand);
                dataAdapter.Fill(dataTable);
                sqlConnection.Close();
            }
            return dataTable;
        }
    }
}
