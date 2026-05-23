using DoctorBookingSystem_visual_programming_.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;

namespace DoctorBookingSystem_visual_programming_.Database
{
    public class AppointmentDB
    {
        public static bool BookAppointment(AppointmentModel appt)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO Appointments 
                    (UserId, PatientName, DoctorId, DoctorName, AppointmentDate, AppointmentTime, Reason, Status)
                    VALUES (@uid, @pname, @did, @dname, @date, @time, @reason, 'Pending')";
                var cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", appt.UserId);
                cmd.Parameters.AddWithValue("@pname", appt.PatientName);
                cmd.Parameters.AddWithValue("@did", appt.DoctorId);
                cmd.Parameters.AddWithValue("@dname", appt.DoctorName);
                cmd.Parameters.AddWithValue("@date", appt.AppointmentDate);
                cmd.Parameters.AddWithValue("@time", appt.AppointmentTime);
                cmd.Parameters.AddWithValue("@reason", appt.Reason);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static List<AppointmentModel> GetUserAppointments(int userId)
        {
            var list = new List<AppointmentModel>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Appointments WHERE UserId=@uid";
                var cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new AppointmentModel
                    {
                        Id = reader.GetInt32(0),
                        PatientName = reader.GetString(2),
                        DoctorName = reader.GetString(4),
                        AppointmentDate = reader.GetString(5),
                        AppointmentTime = reader.GetString(6),
                        Reason = reader.GetString(7),
                        Status = reader.GetString(8)
                    });
                }
            }
            return list;
        }

        public static List<AppointmentModel> GetAllAppointments()
        {
            var list = new List<AppointmentModel>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var reader = new SQLiteCommand("SELECT * FROM Appointments", conn).ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new AppointmentModel
                    {
                        Id = reader.GetInt32(0),
                        PatientName = reader.GetString(2),
                        DoctorName = reader.GetString(4),
                        AppointmentDate = reader.GetString(5),
                        AppointmentTime = reader.GetString(6),
                        Status = reader.GetString(8)
                    });
                }
            }
            return list;
        }

        public static int GetTotalAppointments()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                return (int)(long)new SQLiteCommand("SELECT COUNT(*) FROM Appointments", conn).ExecuteScalar();
            }
        }

        public static int GetTodayAppointments()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string today = System.DateTime.Now.ToString("yyyy-MM-dd");
                var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Appointments WHERE AppointmentDate=@today", conn);
                cmd.Parameters.AddWithValue("@today", today);
                return (int)(long)cmd.ExecuteScalar();
            }
        }
        public static List<AppointmentModel> GetUserAppointmentsWithDetails(int userId)
        {
            var list = new List<AppointmentModel>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"SELECT a.Id, a.PatientName, d.Name, d.Specialization, 
                        a.AppointmentTime, a.AppointmentDate, a.Status 
                        FROM Appointments a 
                        JOIN Doctors d ON a.DoctorId = d.Id 
                        WHERE a.UserId = @uid";
                var cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new AppointmentModel
                    {
                        Id = reader.GetInt32(0),
                        PatientName = reader.GetString(1),
                        DoctorName = reader.GetString(2),
                        Specialization = reader.GetString(3),
                        AppointmentTime = reader.GetString(4),
                        AppointmentDate = reader.GetString(5),
                        Status = reader.GetString(6)
                    });
                }
            }
            return list;
        }
        public static bool DeleteAppointment(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "DELETE FROM Appointments WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public static bool UpdateAppointmentStatus(int id, string status)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Appointments SET Status=@status WHERE Id=@id";
                var cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
