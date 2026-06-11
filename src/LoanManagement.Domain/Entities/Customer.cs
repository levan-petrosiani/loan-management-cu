namespace LoanManagement.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PersonalNumber { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public int CreditScore { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    public int Age => DateTime.UtcNow.Year - BirthDate.Year -
        (DateTime.UtcNow.DayOfYear < BirthDate.DayOfYear ? 1 : 0);
}
