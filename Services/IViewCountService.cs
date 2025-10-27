namespace E_Learning_Platform_API.Services
{
    public interface IViewCountService
    {
        void IncrementViewCount(int courseId);
        int GetViewCount(int courseId);
    }
}