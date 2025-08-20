using Appointment.API.Model;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace Appointment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("allowCors")]
    public class AppointmentController : ControllerBase
    {
        private readonly AppointmentDbContext _context;
        public AppointmentController(AppointmentDbContext context)
        {
            _context = context;
        }
        [HttpGet("generate")]
        public IActionResult GenerateUniqueNumber()
        {
            //Guid uniqueGuid = Guid.NewGuid();
            //string uniqueNumberString = uniqueGuid.ToString();
            //return Ok(new { UniqueId = uniqueNumberString });
            // Get the current UTC time to ensure consistency across different time zones.
            DateTimeOffset now = DateTimeOffset.UtcNow;

            // Format the timestamp to a precise string, including milliseconds or even ticks.
            // Using "yyyyMMddHHmmssfff" provides year, month, day, hour, minute, second, and milliseconds.
            // Adding "ffffff" for ticks can further increase uniqueness.
            string timestampPart = now.ToString("yyyyMMddHHmmssfff");

            // For even higher uniqueness, especially in high-concurrency scenarios, 
            // a random component or a sequential counter can be appended.
            // Example with a random number:
            Random random = new Random();
            int randomNumber = random.Next(1000, 9999); // A 4-digit random number

            string uniqueId = $"{timestampPart}{randomNumber}";

            return Ok(new { UniqueId = uniqueId });
        }
        [Route("GetAllAppointment")]
        [HttpGet]
        public ActionResult GetAllAppointment()
        {
            var list = (from appointment in _context.Appointments
                        join patient in _context.Patients on appointment.patientId equals patient.patientId
                        select new
                        {
                            patientName=patient.patientName,
                            mobileNo = patient.mobileNo,
                            city=patient.city,
                            appointmentId = appointment.appointmentId,
                            appointmentDate = appointment.appointmentDate,
                            selectedSlot=appointment.selectedSlot,
                            isDone = appointment.isDone,
                        }).ToList();
            return Ok(list);
        }
        [Route("GetNewAppointment")]
        [HttpGet]
        public ActionResult GetNewAppointment()
        {
            var list = (from appointment in _context.Appointments
                        where appointment.isDone==false
                        join patient in _context.Patients on appointment.patientId equals patient.patientId
                        select new
                        {
                            patientName = patient.patientName,
                            mobileNo = patient.mobileNo,
                            city = patient.city,
                            appointmentId = appointment.appointmentId,
                            appointmentDate = appointment.appointmentDate,
                            selectedSlot=appointment.selectedSlot,
                            isDone = appointment.isDone,
                        }).ToList();
            return Ok(list);
        }
        [Route("GetDoneAppointment")]
        [HttpGet]
        public ActionResult GetDoneAppointment()
        {
            var list = (from appointment in _context.Appointments
                        where appointment.isDone == true
                        join patient in _context.Patients on appointment.patientId equals patient.patientId
                        select new
                        {
                            patientName = patient.patientName,
                            mobileNo = patient.mobileNo,
                            city = patient.city,
                            appointmentId = appointment.appointmentId,
                            appointmentDate = appointment.appointmentDate,
                            selectedSlot=appointment.selectedSlot,
                            isDone = appointment.isDone,
                        }).ToList();
            return Ok(list);
        }
        [Route("CreateNewAppointment")]
        [HttpPost]
        public IActionResult CreateNewAppointment(NewAppointmentModel obj)
        {
            var isPatatientExist=_context.Patients.SingleOrDefault(m=>m.mobileNo == obj.mobileNo);
            if (isPatatientExist == null)
            {//new Patient
              
                Patient _patient=new Patient()
                {
                    mobileNo= obj.mobileNo,
                    address=obj.address,
                    city=obj.city,
                    email=obj.email,
                    patientName=obj.patientName,
                };
                _context.Patients.Add(_patient);
                _context.SaveChanges();
                Appointments _appointments = new Appointments()
                {
                    patientId = _patient.patientId,
                    appointmentDate = obj.appointmentDate,
                    selectedSlot=obj.selectedSlot,
                    isDone = false
                };
                _context.Appointments.Add(_appointments);
                _context.SaveChanges();
             }
            else
            { //existing Patient
                Appointments _appointments = new Appointments()
                {
                    patientId = isPatatientExist.patientId,
                    appointmentDate = obj.appointmentDate,
                    selectedSlot = obj.selectedSlot,
                    isDone = false
                };
                _context.Appointments.Add(_appointments);
                _context.SaveChanges();

            }
            return Created("Appointment Created!!",obj);

        }

        [Route("ChangeStatus")]
        [HttpGet]
        public IActionResult ChangeStatus(int appointmentId)
        {
            var data=_context.Appointments.SingleOrDefault(m=>m.appointmentId == appointmentId);
            data.isDone = true;
            _context.SaveChanges();
            return Ok(data);
        }
        [Route("GetPatientByMobileNumber")]
        [HttpGet]
        public IActionResult GetPatientByMobileNumber(string mobileNo)
        {
            var data = _context.Patients.SingleOrDefault(m => m.mobileNo == mobileNo);
            
           if(data != null)
            {
                var data1 = (from a in _context.Patients
                            join b in _context.Appointments on a.patientId equals b.patientId
                            select new
                            {
                                a.mobileNo,
                                a.patientName,
                                a.email,
                                a.city,
                                a.address,
                                b.appointmentDate,
                                b.selectedSlot
                            }).Where(x=>x.mobileNo==mobileNo).FirstOrDefault();
                return Ok(data1);
            }
            else
            {
                return NotFound();
            }
        }
        [Route("GetAllPatients")]
        [HttpGet]
        public IActionResult GetAllPatients()
        {
            var data = _context.Patients.ToList();
            return Ok(data);
        }
    }
}
