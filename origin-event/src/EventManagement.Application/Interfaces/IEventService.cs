using EventManagement.Application.DTOs;
using EventManagement.Domain.Enums;

namespace EventManagement.Application.Interfaces;

public interface IEventService
{
    Task<IEnumerable<EventDto>> GetPublishedAsync(string? search, int? categoryId);
    Task<IEnumerable<EventDto>> GetAllAsync(EventStatus? status, string? search, int? categoryId, string? organiserId);
    Task<IEnumerable<CategoryDto>> GetCategoriesAsync();
    Task<EventDto?> GetByIdAsync(int id);
    Task<EventDto> CreateAsync(string organiserId, EventCreateDto dto);
    Task<EventDto?> UpdateAsync(int id, string organiserId, bool isAdmin, EventUpdateDto dto);
    Task<bool> PublishAsync(int id, string organiserId, bool isAdmin);
    Task<bool> CancelEventAsync(int id, string organiserId, bool isAdmin);
    Task<bool> DeleteAsync(int id, string organiserId, bool isAdmin);
}
