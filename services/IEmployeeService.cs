using ebank.entities.dto;

namespace ebank.services
{
    public interface IEmployeeService
    {
        Task<PaginatedResponse<EmployeeDto>> GetAllAsync(int page, int limit, string search);
        Task<EmployeeDto> GetByIdAsync(string id);
        Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request);
        Task<EmployeeDto> UpdateAsync(string id, UpdateEmployeeRequest request);
        Task DeleteAsync(string id);
        Task<EmployeeAuthResponse> LoginAsync(EmployeeLoginRequest request);
        Task ChangePasswordAsync(string id, string oldPassword, string newPassword);
        Task<EmployeeDto> GetProfileAsync(string id);
    }
}
