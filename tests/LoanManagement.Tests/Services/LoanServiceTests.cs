using FluentAssertions;
using LoanManagement.Application.DTOs.Requests;
using LoanManagement.Application.Exceptions;
using LoanManagement.Application.Services;
using LoanManagement.Domain.Entities;
using LoanManagement.Domain.Enums;
using LoanManagement.Domain.Interfaces;
using Moq;
using Xunit;

namespace LoanManagement.Tests.Services;

public class LoanServiceTests
{
    private readonly Mock<ILoanRepository> _loanRepoMock = new();
    private readonly Mock<ICustomerRepository> _customerRepoMock = new();
    private readonly Mock<ILoanScheduleRepository> _scheduleRepoMock = new();
    private readonly LoanService _sut;

    public LoanServiceTests()
    {
        _sut = new LoanService(_loanRepoMock.Object, _customerRepoMock.Object, _scheduleRepoMock.Object);
    }

    [Fact]
    public async Task CreateApplication_CustomerNotFound_ThrowsNotFoundException()
    {
        _customerRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Customer?)null);

        var act = () => _sut.CreateApplicationAsync(new CreateLoanApplicationRequest(1, 1000, 12));

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateApplication_CustomerUnder18_ThrowsBusinessRuleException()
    {
        var youngCustomer = new Customer
        {
            Id = 1,
            BirthDate = DateTime.UtcNow.AddYears(-17),
            CreditScore = 500
        };
        _customerRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(youngCustomer);

        var act = () => _sut.CreateApplicationAsync(new CreateLoanApplicationRequest(1, 1000, 12));

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*18*");
    }

    [Fact]
    public async Task CreateApplication_LowCreditScore_ReturnsRejected()
    {
        var customer = new Customer
        {
            Id = 1,
            BirthDate = DateTime.UtcNow.AddYears(-30),
            CreditScore = 200
        };
        _customerRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);

        var rejectedLoan = new Loan { Id = 99, Status = LoanStatus.Rejected };
        _loanRepoMock.Setup(r => r.CreateAsync(It.IsAny<Loan>())).ReturnsAsync(rejectedLoan);

        var result = await _sut.CreateApplicationAsync(new CreateLoanApplicationRequest(1, 5000, 12));

        result.Status.Should().Be(LoanStatus.Rejected);
        result.MonthlyPayment.Should().BeNull();
    }

    [Fact]
    public async Task CreateApplication_GoodCreditScore_ReturnsApproved()
    {
        var customer = new Customer
        {
            Id = 1,
            BirthDate = DateTime.UtcNow.AddYears(-30),
            CreditScore = 600
        };
        _customerRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);

        var approvedLoan = new Loan { Id = 5, Status = LoanStatus.Approved, MonthlyPayment = 887.25m };
        _loanRepoMock.Setup(r => r.CreateAsync(It.IsAny<Loan>())).ReturnsAsync(approvedLoan);
        _scheduleRepoMock.Setup(r => r.CreateRangeAsync(It.IsAny<IEnumerable<LoanSchedule>>())).Returns(Task.CompletedTask);

        var result = await _sut.CreateApplicationAsync(new CreateLoanApplicationRequest(1, 10000, 12));

        result.Status.Should().Be(LoanStatus.Approved);
        result.MonthlyPayment.Should().NotBeNull();
    }
}
