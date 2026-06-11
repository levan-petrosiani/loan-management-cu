using LoanManagement.Domain.Enums;

namespace LoanManagement.Application.DTOs.Responses;

public record CustomerResponse(
    int Id,
    string FirstName,
    string LastName,
    string PersonalNumber,
    DateTime BirthDate,
    int CreditScore,
    int Age
);

public record LoanResponse(
    int Id,
    int CustomerId,
    string CustomerFullName,
    decimal Amount,
    decimal InterestRate,
    int TermMonths,
    decimal MonthlyPayment,
    LoanStatus Status,
    DateTime CreatedAt
);

public record LoanApplicationResponse(
    int LoanId,
    LoanStatus Status,
    string Message,
    decimal? MonthlyPayment,
    decimal? InterestRate
);

public record PaymentResponse(
    int Id,
    int LoanId,
    decimal Amount,
    DateTime PaymentDate,
    LoanStatus LoanStatus
);

public record LoanScheduleResponse(
    int Id,
    int LoanId,
    decimal PMT,
    DateTime Date,
    bool IsPaid
);

public record AuthResponse(
    string Token,
    DateTime Expires
);

public record ErrorResponse(
    string Message,
    int StatusCode,
    Dictionary<string, string[]>? Errors = null
);
