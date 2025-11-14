using FoodTrack.Application.Interfaces;
using FoodTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Infrastructure.Repositories
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new List<Order>();

        public void Add(Order order)
        {
            _orders.Add(order);
        }

        public Order GetById(Guid id)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }

        public void Update(Order order)
        {
            
        }

        public List<Order> ListByFoodTruck(Guid foodTruckId)
        {
            return _orders.Where(o => o.FoodTruckId == foodTruckId).ToList();
        }
    }
}
