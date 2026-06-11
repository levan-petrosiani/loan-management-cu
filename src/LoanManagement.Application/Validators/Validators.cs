using FluentValidation;
using LoanManagement.Application.DTOs.Requests;

namespace LoanManagement.Application.Validators;

public class CreateCustomerValidator : AbstractValidator<CreateCustomerRequest>
{
    public CreateCustomerValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("FirstName is required.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("LastName is required.")
            .MaximumLength(100);

        RuleFor(x => x.PersonalNumber)
            .NotEmpty().WithMessage("PersonalNumber is required.")
            .Length(11).WithMessage("PersonalNumber must be exactly 11 characters.");

        RuleFor(x => x.BirthDate)
            .NotEmpty()
            .Must(date => DateTime.UtcNow.Year - date.Year -
                (DateTime.UtcNow.DayOfYear < date.DayOfYear ? 1 : 0) >= 18)
            .WithMessage("Customer must be at least 18 years old.");

        RuleFor(x => x.CreditScore)
            .InclusiveBetween(0, 850).WithMessage("CreditScore must be between 0 and 850.");
    }
}

public class CreateLoanApplicationValidator : AbstractValidator<CreateLoanApplicationRequest>
{
    public CreateLoanApplicationValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("CustomerId must be greater than 0.");

        RuleFor(x => x.Amount)
            .InclusiveBetween(500, 50000)
            .WithMessage("Loan amount must be between 500₾ and 50,000₾.");

        RuleFor(x => x.TermMonths)
            .InclusiveBetween(6, 60)
            .WithMessage("Loan term must be between 6 and 60 months.");
    }
}

public class CreatePaymentValidator : AbstractValidator<CreatePaymentRequest>
{
    public CreatePaymentValidator()
    {
        RuleFor(x => x.LoanId)
            .GreaterThan(0).WithMessage("LoanId must be greater than 0.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Payment amount must be greater than 0.");
    }
}
