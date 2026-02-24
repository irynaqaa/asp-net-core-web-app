namespace WebApp.Models
{
    using Microsoft.AspNetCore.Http;
    using System.Collections.Generic;

    public class CustomUserSession : ISession
    {
        private readonly ISession _session;

        public CustomUserSession(ISession session)
        {
            _session = session;
        }

        public string UserId
        {
            get => _session.GetString("UserId");
            set => _session.SetString("UserId", value);
        }

        public List<string> Roles
        {
            get => _session.GetString("Roles")?.Split(',')?.ToList() ?? new List<string>();
            set => _session.SetString("Roles", string.Join(",", value));
        }

        public void Clear() => _session.Clear();

        public Task CommitAsync() => _session.CommitAsync();

        public void Remove(string key) => _session.Remove(key);

        public void Set(string key, byte[] value) => _session.Set(key, value);

        public byte[] Get(string key) => _session.Get(key);

        public bool TryGetValue(string key, out byte[] value) => _session.TryGetValue(key, out value);

        public string Id => _session.Id;

        public bool IsAvailable => _session.IsAvailable;

        public DateTimeOffset? LastAccessed => _session.LastAccessed;

        public TimeSpan? IdleTimeout
        {
            get => _session.IdleTimeout;
            set => _session.IdleTimeout = value;
        }

        public IDictionary<string, object> Items => _session.Items;

        public void SetString(string key, string value) => _session.SetString(key, value);

        public string GetString(string key) => _session.GetString(key);
    }
}