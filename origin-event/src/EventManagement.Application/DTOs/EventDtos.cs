using System.ComponentModel.DataAnnotations;
using EventManagement.Domain.Enums;

namespace EventManagement.Application.DTOs;

public record CategoryDto(int Id, string Name, string? Description);

public record EventDto(
    int Id, string Title, string? Description,
    int CategoryId, string? CategoryName,
    DateTime StartDate, DateTime EndDate,
    string? Venue, bool IsOnline, string? OnlineLink,
    int Capacity, int WaitlistCapacity, EventStatus Status,
    string? OrganiserName,
    int ConfirmedCount, int WaitlistedCount,
    DateTime? PublishedAt);

public record EventCreateDto(
    [Required, MaxLength(150)] string Title,
    string? Description,
    [Range(1, int.MaxValue)] int CategoryId,
    DateTime StartDate,
    DateTime EndDate,
    [MaxLength(200)] string? Venue,
    bool IsOnline,
    string? OnlineLink,
    [Range(1, 100000)] int Capacity,
    [Range(0, 1000)] int WaitlistCapacity);

public record EventUpdateDto(
    [MaxLength(150)] string? Title,
    string? Description,
    int? CategoryId,
    DateTime? StartDate,
    DateTime? EndDate,
    [MaxLength(200)] string? Venue,
    bool? IsOnline,
    string? OnlineLink,
    [Range(1, 100000)] int? Capacity,
    [Range(0, 1000)] int? WaitlistCapacity);
