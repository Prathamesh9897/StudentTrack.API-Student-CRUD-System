using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentAPI.Repositories;

namespace PaymentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly iStudentRepositories _StudentRepositories ;

        public SchoolController(iStudentRepositories studentRepositories)
        {
            _StudentRepositories = studentRepositories ;    
        }

        [HttpGet("GetAllStudents")]

        public IActionResult GetAllStudents()
        {
            var Students = _StudentRepositories.GetAllStudents();
            return Ok(Students);
        }

        [HttpPost("AddStudent")]
        public IActionResult AddStudent([FromBody] PaymentAPI.Dto.StudentDto student)
        {
            var result = _StudentRepositories.AddStudent(student);
            return Ok(result);
        }

        [HttpPut("UpdateStudent")]
        public IActionResult UpdateStudent([FromBody] PaymentAPI.Dto.StudentDtoUpdate Updatestudent)
        {
            var result = _StudentRepositories.UpdateStudent(Updatestudent);
            return Ok(result);
        }

    }
}
