using DoctorBookingSystem_visual_programming_.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;

namespace DoctorBookingSystem_visual_programming_.Database
{
    public class DoctorDB
    {
        public static bool AddDoctor(DoctorModel doctor)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Doctors (Name, Specialization, AvailableTime) VALUES (@name, @spec, @time)";
                var cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", doctor.Name);
                cmd.Parameters.AddWithValue("@spec", doctor.Specialization);
                cmd.Parameters.AddWithValue("@time", doctor.AvailableTime);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static List<DoctorModel> GetAllDoctors()
        {
            var list = new List<DoctorModel>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var reader = new SQLiteCommand("SELECT * FROM Doctors", conn).ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new DoctorModel
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Specialization = reader.GetString(2),
                        AvailableTime = reader.GetString(3)
                    });
                }
            }
            return list;
        }

        public static bool DeleteDoctor(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM Doctors WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool UpdateDoctor(DoctorModel doctor)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Doctors SET Name=@name, Specialization=@spec, AvailableTime=@time WHERE Id=@id";
                var cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", doctor.Name);
                cmd.Parameters.AddWithValue("@spec", doctor.Specialization);
                cmd.Parameters.AddWithValue("@time", doctor.AvailableTime);
                cmd.Parameters.AddWithValue("@id", doctor.Id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static int GetTotalDoctors()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                return (int)(long)new SQLiteCommand("SELECT COUNT(*) FROM Doctors", conn).ExecuteScalar();
            }
        }

        public static List<DoctorModel> SearchDoctors(string keyword)
        {
            var list = new List<DoctorModel>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Doctors WHERE Name LIKE @kw OR Specialization LIKE @kw";
                var cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new DoctorModel
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Specialization = reader.GetString(2),
                        AvailableTime = reader.GetString(3)
                    });
                }
            }
            return list;
        }
    }
}
