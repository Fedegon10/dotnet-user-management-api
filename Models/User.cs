using System.ComponentModel.DataAnnotations;

namespace UserManagement.Api;

public sealed record User(int Id, string Name, string Email);

public sealed class UserInput
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = string.Empty;
}
