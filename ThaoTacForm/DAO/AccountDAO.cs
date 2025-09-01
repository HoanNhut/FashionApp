using System.Data;
using System.Data.SqlClient;
using ThaoTacForm.DTO;

namespace ThaoTacForm.DAO
{
     class AccountDAO
    {
        

        public bool Login(Account account)
        {
            DataTable dataTable = new DataTable();
            string query = "SELECT * FROM dbo.Account WHERE UserName = @UserName AND PassWord = @PassWord";

            using (SqlConnection sqlConnection = Connection.getConnection())
            {
                sqlConnection.Open();
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = account.UserName;
                    sqlCommand.Parameters.Add("@PassWord", SqlDbType.NVarChar).Value = account.PassWord;

                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                }
            }

            
            return dataTable.Rows.Count > 0;
        }
    }
}
