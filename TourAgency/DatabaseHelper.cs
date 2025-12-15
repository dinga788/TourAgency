using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TourAgency
{
    public static class DatabaseHelper
    {
        public static string ConnectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=TourAgency;Integrated Security=True";

        public static SqlConnection Connection { get; private set; }
        public static SqlCommand Command { get; private set; }

        public static bool OpenConnection()
        {
            try
            {
                Connection = new SqlConnection(ConnectionString);
                Connection.Open();
                Command = new SqlCommand();
                Command.Connection = Connection;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД:\n{ex.Message}\n\n" +
                               $"Проверь строку подключения в DatabaseHelper.cs",
                               "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static void CloseConnection()
        {
            if (Connection != null && Connection.State == System.Data.ConnectionState.Open)
            {
                Connection.Close();
            }
        }

        public static UserSession CheckLogin(string username, string password)
        {
            try
            {
                string query = "SELECT UserId, FullName, Role FROM Users WHERE Username = @user AND Password = @pass";

                Command.CommandText = query;
                Command.Parameters.Clear();
                Command.Parameters.AddWithValue("@user", username);
                Command.Parameters.AddWithValue("@pass", password);

                using (SqlDataReader reader = Command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserSession
                        {
                            UserId = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            Role = reader.GetString(2),
                            Username = username
                        };
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки логина: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}