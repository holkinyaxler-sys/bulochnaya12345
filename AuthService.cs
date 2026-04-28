using System.Data.SqlClient;

namespace bulochnaya
{
    public static class AuthService
    {
        public static string Login(string login, string password)
        {
            using (SqlConnection conn = new SqlConnection(Database.connectionString))
            {
                conn.Open();

                string query = "SELECT Role FROM Users WHERE Login=@login AND Password=@password";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);

                var result = cmd.ExecuteScalar();

                if (result != null)
                    return result.ToString(); // admin или user

                return null;
            }
        }
    }
}