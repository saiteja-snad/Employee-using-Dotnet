using Asp.Versioning;
using Dome4.DTOS;
using Dome4.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Dome4.Controllers
{

    [ApiController]
    [ApiVersion("2.0")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Route("api/v{version:apiVersion}/Employee")]
    [SwaggerTag ("employee management api 2")]
    public class EmployeeV2Controller : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeV2Controller(IEmployeeService service)
        {
            _service = service;
        }
        [HttpGet]
        [SwaggerOperation(summary: "get all employees",description: "return all employees")]
        public IActionResult Get()
        {
            var employees = new List<EmployeeResponseV2DTO>()
            {
                new EmployeeResponseV2DTO
                {
                    EmployeeId = 1,
                    EmployeeName = "Sai",
                    Email = "sai@gmail.com",
                    Department = "IT",
                    Salary = 50000,
                    Phone = "9876543210",
                    Address = "Hyderabad",
                    JoiningDate = new DateTime(2025,1,1)
                }
            };

            return Ok(employees);
        }
        [HttpGet("{id}")]
        [SwaggerOperation(
         Summary = "Get Employee By Id",
         Description = "Returns an employee by Employee ID.")]
        public async Task<ActionResult<EmployeeResponseDTO>> GetById([SwaggerParameter(description: "employee id", Required = true)] int id)
        {
            var employee = await _service.GetByIdAsync(id);

            return Ok(employee);
        }

        //===================================================================================================================

        [HttpPost]
        [SwaggerOperation(summary: "add the employee", description: "add employee")]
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
        [SwaggerOperation(summary: "Update employee by id", description: "Use id to update")]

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
    }
}
