using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalApi.Models;
using RentalApi.Repositories;

namespace RentalApi.Controllers;

[Authorize(Roles = "staff,admin")]
[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly CustomerRepository _customers;

    public CustomersController(CustomerRepository customers) => _customers = customers;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _customers.GetAllAsync();
        return Ok(list.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await _customers.GetByIdAsync(id);
        return customer is null
            ? NotFound(new { message = $"Customer {id} not found." })
            : Ok(ToDto(customer));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCustomerRequest request)
    {
        var customer = new Customer
        {
            Name = request.Name.Trim(),
            Cnic = request.Cnic,
            Phone = request.Phone.Trim(),
            Email = request.Email,
            LicenceNo = request.LicenceNo.Trim(),
            LicenceExpiry = request.LicenceExpiry
        };

        try
        {
            customer.CustomerId = await _customers.AddAsync(customer);
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)   // duplicate CNIC
        {
            return Conflict(new { message = "A customer with this CNIC already exists." });
        }

        return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, ToDto(customer));
    }

    // CanRent applies the proposal's rule: no blacklisted customers, no expired licences
    private static object ToDto(Customer c) => new
    {
        c.CustomerId,
        c.Name,
        c.Cnic,
        c.Phone,
        c.Email,
        c.LicenceNo,
        c.LicenceExpiry,
        c.IsBlacklisted,
        CanRent = c.CanRent(DateTime.Today)
    };
}
