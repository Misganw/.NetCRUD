namespace Domain.Entities;

public class Employee
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Foreign key to Users (nullable so existing employee rows stay valid)
    public Guid? UserId { get; set; }
    public User? User { get; set; }
}
