using Domain.Enums;

namespace Application.DTOs.User;

public class UserResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public UserStatus Status { get; set; }
    public bool IsVerified { get; set; }
    public DateTime? LastLogin { get; set; }
}
