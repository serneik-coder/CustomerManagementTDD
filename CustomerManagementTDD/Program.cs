using CustomerManagementTDD.Data;
using CustomerManagementTDD.Services;
using Microsoft.EntityFrameworkCore;
using System;

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseInMemoryDatabase("TestDB")
    .Options;

var context = new AppDbContext(options);
var service = new CustomerService(context);

Console.WriteLine("=== CUSTOMER SYSTEM ===");

var customer = new CustomerManagementTDD.Models.Customer
{
    Name = "John Doe",
    Dni = "12345678",
    Phone = "999888777"
};

service.AddCustomer(customer);

Console.WriteLine("Customer added successfully!");

var result = service.GetCustomerByDni("12345678");

Console.WriteLine($"Found: {result.Name}");
