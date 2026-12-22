using WebAPI.Models;
using WebAPI.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using WebAPI.Helpers;

namespace WebAPI.Services
{
    public interface ICustomerService
    {
        Task<PaginationResult<Customer>> GetCustomersPagedAndSortedAsync(string? searchTerm, int pageNumber, int pageSize);
        Task<Customer> GetCustomerByIdAsync(Guid id);
        Task AddCustomerAsync(Customer customer);
        Task UpdateCustomerAsync(Customer customer);
        Task DeleteCustomerAsync(Guid id);
    }
    public class CustomerService : ICustomerService
    {
        private readonly InvoicikaDbContext _context;

        public CustomerService(InvoicikaDbContext context)
        {
            _context = context;
        }

        public async Task<PaginationResult<Customer>> GetCustomersPagedAndSortedAsync(string? searchTerm, int pageNumber, int pageSize)
        {
            var query = _context.Customers.AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(c => c.Name.ToLower().Contains(searchTerm) || (c.Email != null && c.Email.ToLower().Contains(searchTerm)));
            }
            var totalCount = await query.CountAsync();
            var customers = await query
                .OrderByDescending(i => i.CreationDate) // Sorting by creation date
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginationResult<Customer>(customers, totalCount, pageNumber, pageSize);
        }

        public async Task<Customer> GetCustomerByIdAsync(Guid id)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(i => i.CustomerId == id);
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            if (await _context.Customers.AnyAsync(c => c.Email == customer.Email))
            {
                throw new CustomerAlreadyExistsException("Customer email already exists.");
            }

            if (await _context.Customers.AnyAsync(c => c.CustomerId == customer.CustomerId))
            {
                throw new CustomerAlreadyExistsException("Customer id already exists.");
            }

            _context.Customers.Add(customer);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Customers_Email" })
            {
                throw new CustomerAlreadyExistsException("Customer email already exists.", ex);
            }
        }

        public async Task UpdateCustomerAsync(Customer customer)
        {
            if (await _context.Customers.AnyAsync(c => c.Email == customer.Email && c.CustomerId != customer.CustomerId))
            {
                throw new CustomerAlreadyExistsException("Customer email already exists.");
            }

            _context.Customers.Update(customer);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Customers_Email" })
            {
                throw new CustomerAlreadyExistsException("Customer email already exists.", ex);
            }
        }

        public async Task DeleteCustomerAsync(Guid id)
        {
            var customer = await GetCustomerByIdAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }
    }
 }


