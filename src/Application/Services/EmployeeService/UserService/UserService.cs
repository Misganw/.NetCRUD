using Application.DTOs.User;
using Application.Interfaces.UserInterface;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services.UserService;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponse> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var email = NormalizeEmail(request.UserEmail);

        if (await _userRepository.EmailExistsAsync(email, null, cancellationToken))
            throw new InvalidOperationException("A user with this email already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            UserEmail = email,
            HashPassword = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.Role,
            Status = request.Status,
            IsVerified = false,
            OtpPurpose = OtpPurpose.None,
        };

        var created = await _userRepository.CreateAsync(user, cancellationToken);
        return MapToResponse(created);
    }

    public async Task<List<UserResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return users.Select(MapToResponse).ToList();
    }

    public async Task<UserResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : MapToResponse(user);
    }

    public async Task<UserResponse?> UpdateAsync(
        Guid id,
        UpdateUserRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);

        if (user is null)
            return null;

        var email = NormalizeEmail(request.UserEmail);

        if (await _userRepository.EmailExistsAsync(email, id, cancellationToken))
            throw new InvalidOperationException("A user with this email already exists.");

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.UserEmail = email;
        user.Role = request.Role;
        user.Status = request.Status;
        user.IsVerified = request.IsVerified;

        await _userRepository.UpdateAsync(user, cancellationToken);
        return MapToResponse(user);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);

        if (user is null)
            return false;

        await _userRepository.DeleteAsync(user, cancellationToken);
        return true;
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserEmail = user.UserEmail,
            Role = user.Role,
            Status = user.Status,
            IsVerified = user.IsVerified,
            LastLogin = user.LastLogin,
        };
    }
}
