using LoanManagement.Application.DTOs.Requests;
using LoanManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers;

/// <summary>
/// Loan application management
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    /// <summary>
    /// Create a new loan application
    /// </summary>
    /// <remarks>
    /// Automatically approves or rejects based on credit score.
    /// CreditScore &lt; 300 → Rejected, otherwise → Approved.
    /// Monthly payment is calculated using the PMT formula.
    /// </remarks>
    [HttpPost("CreateApplication")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateApplication([FromBody] CreateLoanApplicationRequest request)
    {
        var result = await _loanService.CreateApplicationAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Get loan by ID including current status
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var loan = await _loanService.GetByIdAsync(id);
        return Ok(loan);
    }
}
