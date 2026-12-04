using EventManagement.Domain.Enums;

namespace EventManagement.Application.DTOs;

public record DashboardSummaryDto(
    int TotalEvents, int PublishedEvents, int TotalBookings,
    int TotalUsers, int TotalParticipants, int TotalOrganisers);

public record EventAttendanceDto(
    int EventId, string Title, EventStatus Status,
    int Capacity, int Confirmed, int Waitlisted, int Cancelled, int Attended);

public record CategoryStatsDto(string Category, int EventCount);
