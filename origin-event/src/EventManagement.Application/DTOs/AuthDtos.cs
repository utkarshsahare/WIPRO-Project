using System.ComponentModel.DataAnnotations;

namespace EventManagement.Application.DTOs;

public record RegisterDto(
    [Required, MaxLength(50)] string FullName,
    [Required, MaxLength(30)] string Username,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password);

public record LoginDto(
    [Required] string Username,
    [Required] string Password);

public record AuthResponseDto(string Token, string Username, string FullName, IList<string> Roles);

public record ProfileUpdateDto(
    [MaxLength(50)] string? FullName,
    [EmailAddress] string? Email,
    [MinLength(6)] string? NewPassword,
    string? CurrentPassword);

public record ChangePasswordDto(
    [Required] string CurrentPassword,
    [Required, MinLength(6)] string NewPassword);
