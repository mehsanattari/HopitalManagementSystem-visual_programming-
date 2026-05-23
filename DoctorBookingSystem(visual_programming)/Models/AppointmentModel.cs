using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorBookingSystem_visual_programming_.Models
{
   
    public class AppointmentModel
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public string PatientName { get; set; }
            public int DoctorId { get; set; }
            public string DoctorName { get; set; }
            public string Specialization { get; set; }
            public string AppointmentDate { get; set; }
            public string AppointmentTime { get; set; }
            public string Reason { get; set; }
            public string Status { get; set; }
        }
    
}
