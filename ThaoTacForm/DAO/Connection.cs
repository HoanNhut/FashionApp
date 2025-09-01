using System.Data.SqlClient;

namespace ThaoTacForm.DAO
{
    class Connection
    {
        private static string stringConnection = @"Data Source=NHUT-PHAM\CSDL;Initial Catalog=QuanLyBanQuanAo;Integrated Security=True";
        public static SqlConnection getConnection()
        {
            return new SqlConnection(stringConnection); 
        }
    }
}
