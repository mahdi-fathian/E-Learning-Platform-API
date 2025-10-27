using E_Learning_Platform_API.DTOS;

namespace E_Learning_Platform_API.Services
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(int userId, bool? isRead = null);
        Task<NotificationDto?> GetNotificationByIdAsync(int id, int userId);
        Task<NotificationDto> CreateNotificationAsync(CreateNotificationDto createNotificationDto);
        Task<bool> MarkAsReadAsync(int id, int userId);
        Task<bool> MarkAllAsReadAsync(int userId);
        Task<int> GetUnreadCountAsync(int userId);
        Task<bool> DeleteNotificationAsync(int id, int userId);
    }
}