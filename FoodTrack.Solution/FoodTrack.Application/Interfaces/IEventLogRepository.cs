using FoodTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Application.Interfaces
{
    public interface IEventLogRepository
    {
        void Add(EventLog log);
        List<EventLog> ListByOrder(Guid orderId);
    }
}
