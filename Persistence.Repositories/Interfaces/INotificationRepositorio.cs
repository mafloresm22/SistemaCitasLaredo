using NotiBridge.Entities.Model;

namespace Persistence.Repositories.Interfaces
{
    public interface INotificationRepositorio
    {
        Task<int> CreateNotificationAsync(NotificationEntity notification);
    }
}
