using LoanManagement.Domain.Entities;

namespace LoanManagement.Domain.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer?> GetByPersonalNumberAsync(string personalNumber);
    Task<IEnumerable<Loan>> GetLoansByCustomerIdAsync(int customerId);
    Task<Customer> CreateAsync(Customer customer);
    Task<bool> ExistsAsync(int id);
}

public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(int id);
    Task<Loan> CreateAsync(Loan loan);
    Task UpdateAsync(Loan loan);
    Task<bool> ExistsAsync(int id);
}

public interface IPaymentRepository
{
    Task<Payment> CreateAsync(Payment payment);
}

public interface ILoanScheduleRepository
{
    Task CreateRangeAsync(IEnumerable<LoanSchedule> schedules);
    Task<IEnumerable<LoanSchedule>> GetByLoanIdAsync(int loanId);
    Task<LoanSchedule?> GetNextUnpaidAsync(int loanId);
    Task UpdateAsync(LoanSchedule schedule);
}
