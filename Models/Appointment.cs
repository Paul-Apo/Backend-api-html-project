using System;

namespace api.Models
{
    public class Appointment
    {
        public int AppointmentID { get; set; }
        public int UserID { get; set; }
        public int ServiceID { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; } = "Pending";
        public string? UserNotes { get; set; }

        // Navigation properties
        public User? User { get; set; }
        public Service? Service { get; set; }
    }
}
