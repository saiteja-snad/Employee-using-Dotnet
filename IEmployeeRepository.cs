using Dome4.Models;

namespace Dome4.Repository
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();

        Task<Employee?> GetByIdAsync(int id);

        Task<Employee> AddAsync(Employee employee);

        Task<Employee?> UpdateAsync(Employee employee);

        Task<bool> DeleteAsync(int id);

        Task<List<Employee>> GetPagedEmployeesAsync(int pageNumber, int pageSize);

    }
}
