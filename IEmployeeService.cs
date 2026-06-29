using Dome4.DTOS;

namespace Dome4.Services
{
    public interface IEmployeeService
    {
        Task<List<EmployeeResponseDTO>> GetAllAsync();

        Task<EmployeeResponseDTO?> GetByIdAsync(int id);

        Task<EmployeeResponseDTO> CreateAsync(EmployeeCreateDTO dto);

        Task<EmployeeResponseDTO?> UpdateAsync(int id, EmployeeUpdateDTO dto);

        Task<bool> DeleteAsync(int id);

        Task<List<EmployeeResponseDTO>> GetPagedEmployeesAsync(int pageNumber, int pageSize);
    }
}

