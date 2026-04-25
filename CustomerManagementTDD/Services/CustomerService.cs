using CustomerManagementTDD.Data;
using CustomerManagementTDD.Models;
using System;
using System.Linq;

namespace CustomerManagementTDD.Services
{
    public class CustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public void AddCustomer(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.Dni))
                throw new ArgumentException("DNI cannot be empty");

            if (customer.Dni.Length != 8)
                throw new ArgumentException("DNI must be 8 digits");

            _context.Customers.Add(customer);
            _context.SaveChanges();
        }

        public Customer GetCustomerByDni(string dni)
        {
            return _context.Customers.FirstOrDefault(c => c.Dni == dni);
        }
    }
}
