using Asp.Versioning;
using Dome4.DTOS;
using Dome4.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Dome4.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [Route("api/v{version:apiVersion}/Employee")]
    [SwaggerTag("Employee Management APIs")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

//===============================================================================================================

        [HttpGet]
        [SwaggerOperation(Summary = "Get All Employees",
              Description = "Returns all employee records from the database.")]
        public async Task<ActionResult<List<EmployeeResponseDTO>>> GetAll()
        {
            var employees = await _service.GetAllAsync();

            return Ok(employees);
        }
//====================================================================================================================

        [HttpGet("{id}")]
        [SwaggerOperation(
         Summary = "Get Employee By Id",
         Description = "Returns an employee by Employee ID.")]
        public async Task<ActionResult<EmployeeResponseDTO>> GetById([SwaggerParameter(description: "employee id",Required =true )]int id)
        {
            var employee = await _service.GetByIdAsync(id);

            return Ok(employee);
        }

//===================================================================================================================

        [HttpPost]
        [SwaggerOperation(summary: "add the employee",description: "add employee")]
        public async Task<ActionResult<EmployeeResponseDTO>> Create(EmployeeCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var employee = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = employee.EmployeeId, version = "1.0" },
                employee);
        }
        //===================================================================================================
        [HttpPut("{id}")]
        [SwaggerOperation (summary:"Update employee by id",description: "Use id to update")]

        public async Task<ActionResult<EmployeeResponseDTO>> Update([SwaggerParameter(description:"employee id",Required =true )]
            int id,
            EmployeeUpdateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var employee = await _service.UpdateAsync(id, dto);

            return Ok(employee);
        }
        //=======================================================================================================

        [HttpDelete("{id}")]
        [SwaggerOperation(summary: "delete employee by id")]
        public async Task<IActionResult> Delete([SwaggerParameter(description: "employee id", Required = true)] int id)
        {
            var deleted = await _service.DeleteAsync(id);

            return NoContent();
        }
        //========================================================================================================
        [HttpGet("paged")]
        [SwaggerOperation(summary:"see employee by sing pagination")]
        public async Task<ActionResult<List<EmployeeResponseDTO>>> GetPagedEmployees([FromQuery] PaginationDTO pagination)
        {
            var employees = await _service.GetPagedEmployeesAsync(
                pagination.PageNumber,
                pagination.PageSize);

            return Ok(employees);
        }
    }
}
