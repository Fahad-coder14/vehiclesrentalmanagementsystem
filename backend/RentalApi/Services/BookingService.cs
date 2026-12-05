using Microsoft.Data.SqlClient;
using RentalApi.Exceptions;
using RentalApi.Models;
using RentalApi.Policies;
using RentalApi.Repositories;

namespace RentalApi.Services;

public class BookingService
{
    private readonly VehicleRepository _vehicles;
    private readonly CustomerRepository _customers;
    private readonly RentalRepository _rentals;
    private readonly IDiscountPolicy _discountPolicy;

    public BookingService(
        VehicleRepository vehicles,
        CustomerRepository customers,
        RentalRepository rentals,
        IDiscountPolicy discountPolicy)
    {
        _vehicles = vehicles;
        _customers = customers;
        _rentals = rentals;
        _discountPolicy = discountPolicy;
    }

    public async Task<Rental> BookAsync(CreateBookingRequest request)
    {
        var start = request.StartDate.Date;
        var end = request.EndDate.Date;

        if (start < DateTime.Today)
            throw new ArgumentException("Start date cannot be in the past.");
        if (end < start)
            throw new ArgumentException("End date cannot be before the start date.");

        var customer = await _customers.GetByIdAsync(request.CustomerId)
            ?? throw new KeyNotFoundException($"Customer {request.CustomerId} not found.");
        var vehicle = await _vehicles.GetByIdAsync(request.VehicleId)
            ?? throw new KeyNotFoundException($"Vehicle {request.VehicleId} not found.");

        // Rule: block blacklisted customers and expired licences
        if (customer.IsBlacklisted)
            throw new CustomerNotAllowedException("This customer is blacklisted.");
        if (customer.LicenceExpiry.Date < end)
            throw new CustomerNotAllowedException("The customer's licence expires before the rental ends.");

        // Rule: no double booking, and no booking during maintenance
        if (!vehicle.IsActive)
            throw new VehicleNotAvailableException("This vehicle is not in service.");
        if (!await _rentals.IsVehicleAvailableAsync(vehicle.VehicleId, start, end))
            throw new VehicleNotAvailableException("The vehicle is already booked or under maintenance for these dates.");

        var rental = new Rental
        {
            CustomerId = customer.CustomerId,
            VehicleId = vehicle.VehicleId,
            UserId = request.UserId,
            StartDate = start,
            EndDate = end,
            Status = "booked"
        };

        // Each vehicle type calculates its own rent and deposit
        var days = rental.Days;
        rental.RentAmount = vehicle.CalculateRent(days);
        rental.Discount = _discountPolicy.Calculate(rental.RentAmount, days);
        rental.DepositAmount = vehicle.CalculateDeposit();

        var deposit = new Payment
        {
            PaymentType = "deposit",
            Amount = rental.DepositAmount,
            Method = "cash"
        };

        try
        {
            rental.RentalId = await _rentals.CreateBookingAsync(rental, deposit);
        }
        catch (SqlException ex) when (ex.Number is 50001 or 50002)   // database double-booking trigger
        {
            throw new VehicleNotAvailableException(ex.Message);
        }
        catch (SqlException ex) when (ex.Number == 547)               // foreign key problem
        {
            throw new KeyNotFoundException("The staff user does not exist.");
        }

        return rental;
    }
}