using LoanManagement.Application.DTOs.Requests;
using LoanManagement.Application.DTOs.Responses;
using LoanManagement.Application.Exceptions;
using LoanManagement.Application.Interfaces;
using LoanManagement.Domain.Entities;
using LoanManagement.Domain.Enums;
using LoanManagement.Domain.Interfaces;

namespace LoanManagement.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepo;
    private readonly ILoanRepository _loanRepo;
    private readonly ILoanScheduleRepository _scheduleRepo;

    public PaymentService(
        IPaymentRepository paymentRepo,
        ILoanRepository loanRepo,
        ILoanScheduleRepository scheduleRepo)
    {
        _paymentRepo = paymentRepo;
        _loanRepo = loanRepo;
        _scheduleRepo = scheduleRepo;
    }

    public async Task<PaymentResponse> CreatePaymentAsync(CreatePaymentRequest request)
    {
        var loan = await _loanRepo.GetByIdAsync(request.LoanId)
            ?? throw new NotFoundException(nameof(Loan), request.LoanId);

        if (loan.Status == LoanStatus.Closed)
            throw new BusinessRuleException("Cannot make payment on a closed loan.");

        if (loan.Status == LoanStatus.Rejected)
            throw new BusinessRuleException("Cannot make payment on a rejected loan.");

        var payment = new Payment
        {
            LoanId = loan.Id,
            Amount = request.Amount,
            PaymentDate = DateTime.UtcNow
        };

        var created = await _paymentRepo.CreateAsync(payment);

        // Mark next unpaid schedule entry as paid
        var nextSchedule = await _scheduleRepo.GetNextUnpaidAsync(loan.Id);
        if (nextSchedule != null)
        {
            nextSchedule.IsPaid = true;
            await _scheduleRepo.UpdateAsync(nextSchedule);
        }

        // Check if all schedule entries are paid → close the loan
        var allSchedules = await _scheduleRepo.GetByLoanIdAsync(loan.Id);
        if (allSchedules.All(s => s.IsPaid))
        {
            loan.Status = LoanStatus.Closed;
            await _loanRepo.UpdateAsync(loan);
        }

        return new PaymentResponse(created.Id, created.LoanId, created.Amount, created.PaymentDate, loan.Status);
    }
}
