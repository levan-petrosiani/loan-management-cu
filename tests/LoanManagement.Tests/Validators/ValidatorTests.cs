using FluentAssertions;
using LoanManagement.Application.DTOs.Requests;
using LoanManagement.Application.Validators;
using Xunit;

namespace LoanManagement.Tests.Validators;

public class CreateLoanApplicationValidatorTests
{
    private readonly CreateLoanApplicationValidator _validator = new();

    [Theory]
    [InlineData(499)]   // below minimum
    [InlineData(50001)] // above maximum
    public async Task Amount_OutOfRange_ShouldFail(decimal amount)
    {
        var req = new CreateLoanApplicationRequest(1, amount, 12);
        var result = await _validator.ValidateAsync(req);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Amount");
    }

    [Theory]
    [InlineData(5)]   // below 6
    [InlineData(61)]  // above 60
    public async Task TermMonths_OutOfRange_ShouldFail(int months)
    {
        var req = new CreateLoanApplicationRequest(1, 5000, months);
        var result = await _validator.ValidateAsync(req);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "TermMonths");
    }

    [Fact]
    public async Task ValidRequest_ShouldPass()
    {
        var req = new CreateLoanApplicationRequest(1, 10000, 24);
        var result = await _validator.ValidateAsync(req);
        result.IsValid.Should().BeTrue();
    }
}

public class CreateCustomerValidatorTests
{
    private readonly CreateCustomerValidator _validator = new();

    [Fact]
    public async Task Under18_ShouldFail()
    {
        var req = new CreateCustomerRequest("Ana", "Beridze", "12345678901",
            DateTime.UtcNow.AddYears(-17), 500);
        var result = await _validator.ValidateAsync(req);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "BirthDate");
    }

    [Fact]
    public async Task EmptyFirstName_ShouldFail()
    {
        var req = new CreateCustomerRequest("", "Beridze", "12345678901",
            DateTime.UtcNow.AddYears(-25), 500);
        var result = await _validator.ValidateAsync(req);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
    }

    [Fact]
    public async Task Valid_ShouldPass()
    {
        var req = new CreateCustomerRequest("Giorgi", "Beridze", "12345678901",
            DateTime.UtcNow.AddYears(-25), 650);
        var result = await _validator.ValidateAsync(req);
        result.IsValid.Should().BeTrue();
    }
}
