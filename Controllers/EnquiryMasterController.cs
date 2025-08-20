using Appointment.API.Model;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.CodeDom;

namespace Appointment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("allowCors")]
    public class EnquiryMasterController : ControllerBase
    {
        private readonly EnquiryDbContext _context;
        public EnquiryMasterController(EnquiryDbContext context)
        {
           _context = context; 
        }
        [HttpGet("GetAllStatus")]
        public List<EnquiryStatus> GetEnquiryStatus()
        {
            var list=_context.EnquiryStatus.ToList();
            return list;
        }
        [HttpGet("GetAllTypes")]
        public List<EnquiryType> GetAllTypes()
        {
            var list = _context.EnquiryType.ToList();
            return list;

        }
        [HttpGet("GetAllEnquiry")]
        public List<EnquiryModel> GetAllEnquiry()
        {
            var list = _context.EnquiryModels.ToList();
            return list;

        }
    }
}
