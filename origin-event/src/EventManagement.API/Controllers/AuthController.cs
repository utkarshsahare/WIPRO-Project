using EventManagement.Application.DTOs;
using EventManagement.Domain.Entities;
using EventManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, TokenService tokens) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = new ApplicationUser
        {
            UserName = dto.Username,
            Email = dto.Email,
            FullName = dto.FullName
        };
        var result = await users.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        // Default role: Participant (Admin assigns Organiser/Admin later)
        await users.AddToRoleAsync(user, "Participant");

        return Ok(await BuildResponseAsync(user));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await users.FindByNameAsync(dto.Username)
                   ?? await users.FindByEmailAsync(dto.Username);
        if (user is null) return Unauthorized("Invalid username or password.");

        var check = await signIn.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: false);
        if (!check.Succeeded) return Unauthorized("Invalid username or password.");

        return Ok(await BuildResponseAsync(user));
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> Profile()
    {
        var user = await users.GetUserAsync(User);
        return user is null ? NotFound() : Ok(await BuildResponseAsync(user));
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(ProfileUpdateDto dto)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return NotFound();

        if (!string.IsNullOrWhiteSpace(dto.FullName)) user.FullName = dto.FullName;
        if (!string.IsNullOrWhiteSpace(dto.Email)) user.Email = dto.Email;

        if (!string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            var change = await users.ChangePasswordAsync(user,
                dto.CurrentPassword ?? string.Empty, dto.NewPassword);
            if (!change.Succeeded) return BadRequest(change.Errors.Select(e => e.Description));
        }

        await users.UpdateAsync(user);
        return Ok(await BuildResponseAsync(user));
    }

    private async Task<AuthResponseDto> BuildResponseAsync(ApplicationUser user)
        => new(await tokens.CreateTokenAsync(user), user.UserName ?? string.Empty, user.FullName,
               await users.GetRolesAsync(user));
}
