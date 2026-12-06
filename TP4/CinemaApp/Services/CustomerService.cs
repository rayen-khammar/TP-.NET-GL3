using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IGenericRepository<Customer> _customers;
        private readonly IGenericRepository<MembershipType> _memberships;

        public CustomerService(IGenericRepository<Customer> customers, IGenericRepository<MembershipType> memberships)
        {
            _customers = customers;
            _memberships = memberships;
        }

        public async Task<List<Customer>> GetAllAsync()
            => await _customers.Query().AsNoTracking()
                .Include(c => c.MembershipType)
                .OrderBy(c => c.Name)
                .ToListAsync();

        public async Task<List<CustomerListItem>> GetLightAsync()
            => await _customers.Query().AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CustomerListItem
                {
                    Name = c.Name,
                    Email = c.Email,
                    MembershipName = c.MembershipType!.Name,
                    DiscountPercent = c.MembershipType.DiscountPercent
                })
                .ToListAsync();

        public async Task<List<MembershipType>> GetMembershipsAsync()
            => await _memberships.Query().AsNoTracking().ToListAsync();

        public async Task CreateAsync(Customer customer)
        {
            await _customers.AddAsync(customer);
            await _customers.SaveChangesAsync();
        }

        public async Task<int> CreateForUserAsync(string name, string email)
        {
            var customer = new Customer { Name = name, Email = email, MembershipTypeId = 1 };
            await _customers.AddAsync(customer);
            await _customers.SaveChangesAsync();
            return customer.Id;
        }
    }
}
