using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;

namespace DoctorBookingSystem_visual_programming_.Database
{
    

    
        public class DatabaseHelper
        {
            private static string dbPath = "DoctorBooking.db";
            private static string connectionString = $"Data Source={dbPath};Version=3;";

            public static SQLiteConnection GetConnection()
            {
                return new SQLiteConnection(connectionString);
            }

            public static void InitializeDatabase()
            {
                using (var conn = GetConnection())
                {
                    conn.Open();

                    string createUsers = @"CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Email TEXT UNIQUE NOT NULL,
                    Password TEXT NOT NULL
                );";

                    string createDoctors = @"CREATE TABLE IF NOT EXISTS Doctors (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Specialization TEXT NOT NULL,
                    AvailableTime TEXT NOT NULL
                );";

                    string createAppointments = @"CREATE TABLE IF NOT EXISTS Appointments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER,
                    PatientName TEXT,
                    DoctorId INTEGER,
                    DoctorName TEXT,
                    AppointmentDate TEXT,
                    AppointmentTime TEXT,
                    Reason TEXT,
                    Status TEXT DEFAULT 'Pending',
                    FOREIGN KEY(UserId) REFERENCES Users(Id),
                    FOREIGN KEY(DoctorId) REFERENCES Doctors(Id)
                );";

                    string createAdmin = @"CREATE TABLE IF NOT EXISTS Admin (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL,
                    Password TEXT NOT NULL
                );";

                    new SQLiteCommand(createUsers, conn).ExecuteNonQuery();
                    new SQLiteCommand(createDoctors, conn).ExecuteNonQuery();
                    new SQLiteCommand(createAppointments, conn).ExecuteNonQuery();
                    new SQLiteCommand(createAdmin, conn).ExecuteNonQuery();

                    // Insert default admin only once
                    string checkAdmin = "SELECT COUNT(*) FROM Admin";
                    long count = (long)new SQLiteCommand(checkAdmin, conn).ExecuteScalar();
                    if (count == 0)
                    {
                        string insertAdmin = "INSERT INTO Admin (Username, Password) VALUES ('admin', 'admin123')";
                        new SQLiteCommand(insertAdmin, conn).ExecuteNonQuery();
                    }
                }
            }
        }
    
}
