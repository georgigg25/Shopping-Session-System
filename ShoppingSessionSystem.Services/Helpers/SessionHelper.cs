using ShoppingSessionSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Helpers
{
    public static class SessionHelper
    {
        public static bool IsValidSessionPeriod(DateTime deadline)
        {
            return deadline > DateTime.Now.AddHours(1);
        }

        public static bool HasActiveSessionConflict(int shopId, DateTime newDeadline, IEnumerable<ShoppingSession> existingSessions)
        {
            return existingSessions.Any(s =>
                s.Status == "Active" &&
                s.Deadline > DateTime.Now);
        }
    }
}
