namespace WebApp.Services
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IEventBus
    {
        void Subscribe<T>(Func<T, Task> handler) where T : class;
        void Publish<T>(T eventMessage) where T : class;
    }

    public class SignOutEvent
    {
        public string UserId { get; set; }
        public DateTime SignOutTime { get; set; }
    }

    public class EventBus : IEventBus
    {
        private readonly Dictionary<Type, List<Func<object, Task>>> _handlers = new();

        public void Subscribe<T>(Func<T, Task> handler) where T : class
        {
            if (!_handlers.ContainsKey(typeof(T)))
            {
                _handlers[typeof(T)] = new List<Func<object, Task>>();
            }
            _handlers[typeof(T)].Add(async (e) => await handler((T)e));
        }

        public async void Publish<T>(T eventMessage) where T : class
        {
            if (_handlers.ContainsKey(typeof(T)))
            {
                var tasks = new List<Task>();
                foreach (var handler in _handlers[typeof(T)])
                {
                    tasks.Add(handler(eventMessage));
                }
                await Task.WhenAll(tasks);
            }
        }
    }
}