using System.Collections.Generic;

namespace api.Models
{
    public class Service
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? Duration { get; set; }

        // Navigation property
        public ICollection<Appointment>? Appointments { get; set; }
    }
}
