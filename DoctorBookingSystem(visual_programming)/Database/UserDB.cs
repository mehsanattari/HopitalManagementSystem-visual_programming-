using DoctorBookingSystem_visual_programming_.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;
using System.Data.SQLite;

namespace DoctorBookingSystem_visual_programming_.Database
{
    public class UserDB
    {
        public static bool RegisterUser(UserModel user)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Users (FullName, Email, Password) VALUES (@name, @email, @pass)";
                    var cmd = new SQLiteCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", user.FullName);
                    cmd.Parameters.AddWithValue("@email", user.Email);
                    cmd.Parameters.AddWithValue("@pass", user.Password);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch
            {
                return false; // Email already exists
            }
        }

        public static UserModel LoginUser(string email, string password)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Email=@email AND Password=@pass";
                var cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@pass", password);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new UserModel
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Email = reader.GetString(2)
                    };
                }
                return null;
            }
        }

        public static int GetTotalPatients()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                return (int)(long)new SQLiteCommand("SELECT COUNT(*) FROM Users", conn).ExecuteScalar();
            }
        }
        public static bool LoginAdmin(string username, string password)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Admin WHERE Username=@u AND Password=@p";
                var cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                long count = (long)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }

}
