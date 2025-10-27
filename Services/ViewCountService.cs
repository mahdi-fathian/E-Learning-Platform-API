using System.Collections.Concurrent;

namespace E_Learning_Platform_API.Services
{
    public class ViewCountService : IViewCountService
    {
        private readonly ConcurrentDictionary<int, int> _viewCounts = new();

        public void IncrementViewCount(int courseId)
        {
            _viewCounts.AddOrUpdate(courseId, 1, (key, oldValue) => oldValue + 1);
        }

        public int GetViewCount(int courseId)
        {
            return _viewCounts.TryGetValue(courseId, out var count) ? count : 0;
        }
    }
}