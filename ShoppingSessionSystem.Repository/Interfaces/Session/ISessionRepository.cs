using ShoppingSessionSystem.Models;
using ShoppingSessionSystem.Repository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Interfaces.Session
{
    public interface ISessionRepository : IBaseRepository<ShoppingSession, SessionFilter, SessionUpdate>
    {
        Task<List<ShoppingSession>> GetActiveSessions();
        Task<bool> CloseSession(int sessionId);
        Task<double> CalculateSessionTotal(int sessionId);
    }
}
