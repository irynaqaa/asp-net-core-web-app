namespace WebApp.Services
{
    public interface IEventBus
    {
        void Emit(string eventName, object data);
    }
}