using System.ComponentModel.DataAnnotations;

namespace UserManagement.Api;

public sealed record User(int Id, string Name, string Email);

// Raw JSON input is normalized before data-annotation validation.
public sealed class UserRequest
{
    public string? Name { get; init; }
    public string? Email { get; init; }
}

public sealed class UserInput
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = string.Empty;
}
