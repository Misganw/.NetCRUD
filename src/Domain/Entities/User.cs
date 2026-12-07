using Domain.Enums;

namespace Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string HashPassword { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Employee;
    public UserStatus Status { get; set; } = UserStatus.Active;
    public bool IsVerified { get; set; }
    public string? HashOtp { get; set; }
    public DateTime? OtpExpiredAt { get; set; }
    public OtpPurpose OtpPurpose { get; set; } = OtpPurpose.None;
    public DateTime? LastLogin { get; set; }

    // Navigation: one User <-> one Employee profile
    public Employee? Employee { get; set; }
}
