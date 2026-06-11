using LoanManagement.Domain.Entities;
using LoanManagement.Domain.Interfaces;
using LoanManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _db;
    public CustomerRepository(AppDbContext db) => _db = db;

    public async Task<Customer?> GetByIdAsync(int id) =>
        await _db.Customers.FindAsync(id);

    public async Task<Customer?> GetByPersonalNumberAsync(string personalNumber) =>
        await _db.Customers.FirstOrDefaultAsync(c => c.PersonalNumber == personalNumber);

    public async Task<IEnumerable<Loan>> GetLoansByCustomerIdAsync(int customerId) =>
        await _db.Loans
            .Include(l => l.Customer)
            .Where(l => l.CustomerId == customerId)
            .ToListAsync();

    public async Task<Customer> CreateAsync(Customer customer)
    {
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
        return customer;
    }

    public async Task<bool> ExistsAsync(int id) =>
        await _db.Customers.AnyAsync(c => c.Id == id);
}

public class LoanRepository : ILoanRepository
{
    private readonly AppDbContext _db;
    public LoanRepository(AppDbContext db) => _db = db;

    public async Task<Loan?> GetByIdAsync(int id) =>
        await _db.Loans.Include(l => l.Customer).FirstOrDefaultAsync(l => l.Id == id);

    public async Task<Loan> CreateAsync(Loan loan)
    {
        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();
        return loan;
    }

    public async Task UpdateAsync(Loan loan)
    {
        _db.Loans.Update(loan);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id) =>
        await _db.Loans.AnyAsync(l => l.Id == id);
}

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _db;
    public PaymentRepository(AppDbContext db) => _db = db;

    public async Task<Payment> CreateAsync(Payment payment)
    {
        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();
        return payment;
    }
}

public class LoanScheduleRepository : ILoanScheduleRepository
{
    private readonly AppDbContext _db;
    public LoanScheduleRepository(AppDbContext db) => _db = db;

    public async Task CreateRangeAsync(IEnumerable<LoanSchedule> schedules)
    {
        _db.LoanSchedules.AddRange(schedules);
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<LoanSchedule>> GetByLoanIdAsync(int loanId) =>
        await _db.LoanSchedules.Where(s => s.LoanId == loanId).ToListAsync();

    public async Task<LoanSchedule?> GetNextUnpaidAsync(int loanId) =>
        await _db.LoanSchedules
            .Where(s => s.LoanId == loanId && !s.IsPaid)
            .OrderBy(s => s.Date)
            .FirstOrDefaultAsync();

    public async Task UpdateAsync(LoanSchedule schedule)
    {
        _db.LoanSchedules.Update(schedule);
        await _db.SaveChangesAsync();
    }
}
