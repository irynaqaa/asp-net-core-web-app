using System;

namespace WebApp.Interfaces
{
    public interface IUserSession
    {
        string GetCurrentSessionID();
        void ClearSessionVariables(string sessionId);
    }
}
