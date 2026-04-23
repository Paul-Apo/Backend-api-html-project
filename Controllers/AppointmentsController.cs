using api.Data;
using api.DTOs;
using api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AppointmentsController(AppDbContext context)
        {
            _context = context;
        }

        /*
         * POST: api/appointments
         * Expected JSON Body:
         * {
         *   "userID": 1,
         *   "serviceID": 2,
         *   "bookingDate": "2023-12-01T14:30:00",
         *   "userNotes": "Please let me know if I need to bring anything."
         * }
         */
        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verify User exists
            var userExists = await _context.Users.AnyAsync(u => u.UserID == dto.UserID);
            if (!userExists)
                return NotFound(new { message = "User not found." });

            // Verify Service exists
            var serviceExists = await _context.Services.AnyAsync(s => s.ServiceID == dto.ServiceID);
            if (!serviceExists)
                return NotFound(new { message = "Service not found." });

            var appointment = new Appointment
            {
                UserID = dto.UserID,
                ServiceID = dto.ServiceID,
                BookingDate = dto.BookingDate,
                UserNotes = dto.UserNotes,
                Status = "Pending" // Default status as requested
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return StatusCode(201, new { message = "Appointment booked successfully.", appointmentId = appointment.AppointmentID });
        }

        /*
         * GET: api/appointments/{userId}
         * No Request Body.
         * Returns all appointments for the specified user.
         */
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserAppointments(int userId)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserID == userId);
            if (!userExists)
                return NotFound(new { message = "User not found." });

            var appointments = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.User)
                .Where(a => a.UserID == userId)
                .Select(a => new AppointmentResponseDto
                {
                    AppointmentID = a.AppointmentID,
                    UserID = a.UserID,
                    UserName = a.User!.FullName,
                    ServiceID = a.ServiceID,
                    ServiceName = a.Service!.ServiceName,
                    BookingDate = a.BookingDate,
                    Status = a.Status,
                    UserNotes = a.UserNotes
                })
                .ToListAsync();

            return Ok(appointments);
        }
    }
}
