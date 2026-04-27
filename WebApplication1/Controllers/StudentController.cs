using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
   // [Authorize] // 🔒 protect all APIs
    public class StudentController : ControllerBase
    {
        private readonly IStudentManager _studentManager;

        public StudentController(IStudentManager studentManager)
        {
            _studentManager = studentManager;
        }

        // 🔴 ADMIN ONLY - CREATE
        [HttpPost("create")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateStudent([FromBody] Student student)
        {
            try
            {
                await _studentManager.CreateStudent(student);
                return Ok("Student created successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // 🟢 ADMIN + USER - GET ALL
        [HttpGet("getall")]
       // [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _studentManager.GetAllStudents();
            return Ok(result);
        }

        // 🟢 ADMIN + USER - GET BY ID
        [HttpGet("getbyid")]
        //[Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _studentManager.GetStudentById(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // 🔴 ADMIN ONLY - UPDATE
        [HttpPut("update")]
       // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromBody] Student student)
        {
            try
            {
                await _studentManager.UpdateStudent(student);
                return Ok("Updated");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // 🔴 ADMIN ONLY - DELETE
        [HttpDelete("delete")]
       // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _studentManager.DeleteStudent(id);
                return Ok("Deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}