using LoanManagement.Application.DTOs.Requests;
using LoanManagement.Application.DTOs.Responses;
using LoanManagement.Application.Exceptions;
using LoanManagement.Application.Interfaces;
using LoanManagement.Domain.Entities;
using LoanManagement.Domain.Enums;
using LoanManagement.Domain.Interfaces;

namespace LoanManagement.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepo;

    public CustomerService(ICustomerRepository customerRepo)
    {
        _customerRepo = customerRepo;
    }

    public async Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest request)
    {
        var existing = await _customerRepo.GetByPersonalNumberAsync(request.PersonalNumber);
        if (existing != null)
            throw new DuplicateException($"Customer with personal number '{request.PersonalNumber}' already exists.");

        var customer = new Customer
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            PersonalNumber = request.PersonalNumber,
            BirthDate = request.BirthDate,
            CreditScore = request.CreditScore
        };

        var created = await _customerRepo.CreateAsync(customer);
        return MapToResponse(created);
    }

    public async Task<IEnumerable<LoanResponse>> GetCustomerLoansAsync(int customerId)
    {
        if (!await _customerRepo.ExistsAsync(customerId))
            throw new NotFoundException(nameof(Customer), customerId);

        var loans = await _customerRepo.GetLoansByCustomerIdAsync(customerId);
        return loans.Select(l => new LoanResponse(
            l.Id,
            l.CustomerId,
            $"{l.Customer?.FirstName} {l.Customer?.LastName}",
            l.Amount,
            l.InterestRate,
            l.TermMonths,
            l.MonthlyPayment,
            l.Status,
            l.CreatedAt
        ));
    }

    private static CustomerResponse MapToResponse(Customer c) => new(
        c.Id, c.FirstName, c.LastName, c.PersonalNumber, c.BirthDate, c.CreditScore, c.Age
    );
}
