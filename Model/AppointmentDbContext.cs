using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Appointment.API.Model
{
    public class AppointmentDbContext:DbContext
    {
        public AppointmentDbContext(DbContextOptions<AppointmentDbContext> options) : base(options) { }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointments> Appointments { get; set; }
    }
    [Table("patient")]
    public class Patient
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int patientId { get; set; }
        [Required]
        public string patientName { get; set; }=string.Empty;
        [Required]
        public string mobileNo { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        [Required]
        public string city { get; set; } = string.Empty;
        [Required]
        public string address { get; set; } = string.Empty;
    }
    [Table("appointments")]
    public class Appointments
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int appointmentId { get; set; }
        [Required]
        public int patientId { get; set; }
        [Required]
        public DateTime appointmentDate { get; set; }
        [Required]
        public string selectedSlot { get; set; }
        [Required]
        public bool isDone { get; set; }
        public Nullable<double> fees { get; set; }
    }
    public class NewAppointmentModel
    {
        public int patientId { get; set; }
        [Required]
        public string patientName { get; set; } = string.Empty;
        [Required]
        public string mobileNo { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        [Required]
        public string city { get; set; } = string.Empty;
        [Required]
        public string address { get; set; } = string.Empty;
        [Required]
        public DateTime appointmentDate { get; set; }
        [Required]
        public string selectedSlot { get; set; } = string.Empty;
    }
}
