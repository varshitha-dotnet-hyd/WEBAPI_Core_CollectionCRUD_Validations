using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEBAPI_Core_CollectionCRUD_Validations.Models;
using WEBAPI_Core_CollectionCRUD_Validations.Repositories;

namespace WEBAPI_Core_CollectionCRUD_Validations.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeController(IEmployeeRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult GetEmployeeById([FromQuery] int id)
        {
            Employee employee = _repo.GetEmployeeById(id);
            if (employee == null)
                return NotFound();
            return Ok(employee);
        }

        [HttpGet("all")]
        public IActionResult GetAllEmployees()
        {
            return Ok(_repo.GetAllEmployees());
        }

        [HttpGet("Department/{department}")]
        public IActionResult GetEmployeesByDept([FromRoute]string department)
        {
            return Ok(_repo.GetEmployeesByDept(department));
        }

        [HttpPost]
        public IActionResult AddEmployee([FromBody]Employee employee)
        {
            _repo.AddEmployee(employee);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee([FromRoute]int id, [FromBody]Employee employee)
        {
            if(id!=employee.Id)
                return BadRequest("Id Mismatch");
            if (_repo.GetEmployeeById(id) == null)
                return NotFound();
            _repo.UpdateEmployee(employee);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee([FromRoute]int id)
        {
            if (_repo.GetEmployeeById(id) == null)
                return NotFound();
            _repo.DeleteEmployee(id);
            return NoContent();
        }

        [HttpPatch("{id}/{email}")]
        public IActionResult UpdateEmployeeEmail([FromRoute] int id,[FromRoute]string email)
        {
            if (_repo.GetEmployeeById(id) == null)
                return NotFound();
            _repo.UpdateEmployeeEmail(id,email);
            return NoContent();
        }

        [HttpHead]
        public IActionResult Head()
        {
            var count = _repo.GetAllEmployees().Count();
            Response.Headers.Add($"count", count.ToString());
            return Ok();
        }
        [HttpOptions]
        public IActionResult Options()
        {
            Response.Headers.Add("Allow", "Get,Post,Put,Patch,Delete,Head");
            return NoContent();
        }
    }
}
