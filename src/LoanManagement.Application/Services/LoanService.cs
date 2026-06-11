using LoanManagement.Application.DTOs.Requests;
using LoanManagement.Application.DTOs.Responses;
using LoanManagement.Application.Exceptions;
using LoanManagement.Application.Interfaces;
using LoanManagement.Domain.Entities;
using LoanManagement.Domain.Enums;
using LoanManagement.Domain.Interfaces;

namespace LoanManagement.Application.Services;

public class LoanService : ILoanService
{
    private readonly ILoanRepository _loanRepo;
    private readonly ICustomerRepository _customerRepo;
    private readonly ILoanScheduleRepository _scheduleRepo;

    // Fixed interest rate for simplicity; can be configurable
    private const decimal AnnualInterestRate = 12m; // 12% per year

    public LoanService(
        ILoanRepository loanRepo,
        ICustomerRepository customerRepo,
        ILoanScheduleRepository scheduleRepo)
    {
        _loanRepo = loanRepo;
        _customerRepo = customerRepo;
        _scheduleRepo = scheduleRepo;
    }

    public async Task<LoanApplicationResponse> CreateApplicationAsync(CreateLoanApplicationRequest request)
    {
        var customer = await _customerRepo.GetByIdAsync(request.CustomerId)
            ?? throw new NotFoundException(nameof(Customer), request.CustomerId);

        // Business rule: age >= 18
        if (customer.Age < 18)
            throw new BusinessRuleException("Customer must be at least 18 years old to apply for a loan.");

        // Business rule: credit score check
        var status = customer.CreditScore < 300 ? LoanStatus.Rejected : LoanStatus.Approved;

        if (status == LoanStatus.Rejected)
        {
            var rejectedLoan = new Loan
            {
                CustomerId = customer.Id,
                Amount = request.Amount,
                InterestRate = AnnualInterestRate,
                TermMonths = request.TermMonths,
                MonthlyPayment = 0,
                Status = LoanStatus.Rejected
            };
            var saved = await _loanRepo.CreateAsync(rejectedLoan);
            return new LoanApplicationResponse(saved.Id, LoanStatus.Rejected,
                "Loan rejected due to low credit score.", null, null);
        }

        var monthlyPayment = CalculateMonthlyPayment(request.Amount, AnnualInterestRate, request.TermMonths);

        var loan = new Loan
        {
            CustomerId = customer.Id,
            Amount = request.Amount,
            InterestRate = AnnualInterestRate,
            TermMonths = request.TermMonths,
            MonthlyPayment = monthlyPayment,
            Status = LoanStatus.Approved
        };

        var createdLoan = await _loanRepo.CreateAsync(loan);

        // Generate schedule
        var schedules = GenerateSchedule(createdLoan.Id, monthlyPayment, request.TermMonths);
        await _scheduleRepo.CreateRangeAsync(schedules);

        return new LoanApplicationResponse(
            createdLoan.Id,
            LoanStatus.Approved,
            "Loan approved successfully.",
            monthlyPayment,
            AnnualInterestRate);
    }

    public async Task<LoanResponse> GetByIdAsync(int id)
    {
        var loan = await _loanRepo.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Loan), id);

        return MapToResponse(loan);
    }

    /// <summary>
    /// PMT formula: M = P * [r(1+r)^n] / [(1+r)^n - 1]
    /// P = principal, r = monthly rate, n = months
    /// </summary>
    private static decimal CalculateMonthlyPayment(decimal principal, decimal annualRate, int months)
    {
        var monthlyRate = annualRate / 100m / 12m;
        if (monthlyRate == 0) return principal / months;

        var factor = (double)monthlyRate;
        var pow = Math.Pow(1 + factor, months);
        var pmt = (double)principal * (factor * pow) / (pow - 1);
        return Math.Round((decimal)pmt, 2);
    }

    private static List<LoanSchedule> GenerateSchedule(int loanId, decimal pmt, int months)
    {
        var schedules = new List<LoanSchedule>();
        for (int i = 1; i <= months; i++)
        {
            schedules.Add(new LoanSchedule
            {
                LoanId = loanId,
                PMT = pmt,
                Date = DateTime.UtcNow.AddMonths(i)
            });
        }
        return schedules;
    }

    private static LoanResponse MapToResponse(Loan loan) => new(
        loan.Id,
        loan.CustomerId,
        $"{loan.Customer?.FirstName} {loan.Customer?.LastName}",
        loan.Amount,
        loan.InterestRate,
        loan.TermMonths,
        loan.MonthlyPayment,
        loan.Status,
        loan.CreatedAt
    );
}
