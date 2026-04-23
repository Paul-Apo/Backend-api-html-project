using System;
using System.Collections.Generic;

namespace api.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime SignupDate { get; set; } = DateTime.Now;

        // Navigation property
        public ICollection<Appointment>? Appointments { get; set; }
    }
}
