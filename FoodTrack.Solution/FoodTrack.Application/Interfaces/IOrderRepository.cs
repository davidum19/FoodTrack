using FoodTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Application.Interfaces
{
    public interface IOrderRepository
    {
        void Add(Order order);
        Order GetById(Guid id);
        void Update(Order order);
        List<Order> ListByFoodTruck(Guid foodTruckId);
    }
}
