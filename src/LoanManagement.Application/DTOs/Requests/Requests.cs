namespace LoanManagement.Application.DTOs.Requests;

public record CreateCustomerRequest(
    string FirstName,
    string LastName,
    string PersonalNumber,
    DateTime BirthDate,
    int CreditScore
);

public record CreateLoanApplicationRequest(
    int CustomerId,
    decimal Amount,
    int TermMonths
);

public record CreatePaymentRequest(
    int LoanId,
    decimal Amount
);

public record LoginRequest(
    string Username,
    string Password
);
