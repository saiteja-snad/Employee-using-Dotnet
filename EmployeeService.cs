using Dome4.DTOS;
using Dome4.Exceptions;
using Dome4.Models;
using Dome4.Repository;

namespace Dome4.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EmployeeResponseDTO>> GetAllAsync()
        {
            var employees = await _repository.GetAllAsync();

            return employees.Select(e => new EmployeeResponseDTO
            {
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                Email = e.Email,
                Department = e.Department,
                Salary = e.Salary
            }).ToList();
        }

        public async Task<EmployeeResponseDTO?> GetByIdAsync(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
            {
                throw new EmployeeNotFoundException(
                    $"Employee with Id {id} not found.");
            }

            return new EmployeeResponseDTO
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary
            };
        }

        public async Task<EmployeeResponseDTO> CreateAsync(EmployeeCreateDTO dto)
        {
            Employee employee = new Employee
            {
                EmployeeName = dto.EmployeeName,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
            };

            var result = await _repository.AddAsync(employee);

            return new EmployeeResponseDTO
            {
                EmployeeId = result.EmployeeId,
                EmployeeName = result.EmployeeName,
                Email = result.Email,
                Department = result.Department,
                Salary = result.Salary
            };
        }

        public async Task<EmployeeResponseDTO?> UpdateAsync(int id, EmployeeUpdateDTO dto)
        {
            Employee employee = new Employee
            {
                EmployeeId = id,
                EmployeeName = dto.EmployeeName,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
            };

            var result = await _repository.UpdateAsync(employee);

            if (result == null)
            {
                throw new EmployeeNotFoundException(
                   $"Employee with Id {id} not found.");
            }
            return new EmployeeResponseDTO
            {
                EmployeeId = result.EmployeeId,
                EmployeeName = result.EmployeeName,
                Email = result.Email,
                Department = result.Department,
                Salary = result.Salary
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<List<EmployeeResponseDTO>> GetPagedEmployeesAsync(int pageNumber, int pageSize)
        {
            var employees = await _repository
                .GetPagedEmployeesAsync(pageNumber, pageSize);

            return employees.Select(e => new EmployeeResponseDTO
            {
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                Email = e.Email,
                Department = e.Department,
                Salary = e.Salary
            }).ToList();
        }
    }
}

