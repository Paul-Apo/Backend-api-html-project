using System;
using System.ComponentModel.DataAnnotations;

namespace api.DTOs
{
    public class CreateAppointmentDto
    {
        [Required]
        public int UserID { get; set; }

        [Required]
        public int ServiceID { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        public string? UserNotes { get; set; }
    }

    public class AppointmentResponseDto
    {
        public int AppointmentID { get; set; }
        public int UserID { get; set; }
        public string? UserName { get; set; }
        public int ServiceID { get; set; }
        public string? ServiceName { get; set; }
        public DateTime BookingDate { get; set; }
        public string? Status { get; set; }
        public string? UserNotes { get; set; }
    }
}
