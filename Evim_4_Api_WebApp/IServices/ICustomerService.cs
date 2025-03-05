using Evim_4_Api_WebApp.DTOs;

namespace Evim_4_Api_WebApp.IServices
{
    public interface ICustomerService
    {
        Task<List<CustomerDto>> GetAll();
        Task<CustomerDto> Get(int id);
        Task<CustomerDto> CreateAsync(CustomerDto customerDto);
        Task UpdateAsync(CustomerDto customerDto);
        Task Delete(int id);
    }
}
