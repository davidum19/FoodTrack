using FoodTrack.Application.Interfaces;
using FoodTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Infrastructure.Repositories
{
    public class InMemoryEventLogRepository : IEventLogRepository
    {
        private readonly List<EventLog> _logs = new List<EventLog>();

        public void Add(EventLog log)
        {
            _logs.Add(log);
        }

        public List<EventLog> ListByOrder(Guid orderId)
        {
            return _logs.Where(l => l.OrderId == orderId).ToList();
        }
    }
}
