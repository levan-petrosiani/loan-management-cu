using LoanManagement.Application.DTOs.Requests;
using LoanManagement.Application.DTOs.Responses;

namespace LoanManagement.Application.Interfaces;

public interface ILoanService
{
    Task<LoanApplicationResponse> CreateApplicationAsync(CreateLoanApplicationRequest request);
    Task<LoanResponse> GetByIdAsync(int id);
}

public interface IPaymentService
{
    Task<PaymentResponse> CreatePaymentAsync(CreatePaymentRequest request);
}

public interface ICustomerService
{
    Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest request);
    Task<IEnumerable<LoanResponse>> GetCustomerLoansAsync(int customerId);
}

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
