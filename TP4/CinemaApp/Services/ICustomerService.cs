using CinemaApp.Models;
using CinemaApp.ViewModels;

namespace CinemaApp.Services
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllAsync();
        Task<List<CustomerListItem>> GetLightAsync();
        Task<List<MembershipType>> GetMembershipsAsync();
        Task CreateAsync(Customer customer);
        Task<int> CreateForUserAsync(string name, string email);
    }
}
