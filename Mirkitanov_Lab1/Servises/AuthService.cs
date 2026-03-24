using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mirkitanov_Lab1.Models;

namespace Mirkitanov_Lab1.Servises
{
    public static class AuthService
    {
        public static User CurrentUser { get; private set; }

        public static bool Login(string login, string password)
        {
            using (SqlConnection conn = new SqlConnection(DB.ConnectionString))
            {
                conn.Open();

                string query = @"
                SELECT Id, Login, Role, FullName 
                FROM Users 
                WHERE Login = @login AND PasswordHash = @password"; // в реальности нужно сравнивать хеш

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password); // упрощённо, без хеширования

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    CurrentUser = new User
                    {
                        Id = (int)reader["Id"],
                        Login = reader["Login"].ToString(),
                        Role = (UserRole)Enum.Parse(typeof(UserRole), reader["Role"].ToString()),
                        FullName = reader["FullName"].ToString()
                    };
                    return true;
                }
                return false;
            }
        }

        public static bool Register(string login, string password, string role, string fullName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DB.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO Users (Login, PasswordHash, Role, FullName)
                        VALUES (@login, @password, @role, @fullName)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password); // упрощённо
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@fullName", fullName);

                    cmd.ExecuteNonQuery();
                    return true;
                }
                    
            }
            catch
            {
                return false;
            }
        }
    }
}
