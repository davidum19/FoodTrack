using FoodTrack.Application.Interfaces;
using FoodTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Application.UseCases
{
    public class ListOrdersByFoodTruckUseCase
    {
        private readonly IOrderRepository _orderRepository;

        public ListOrdersByFoodTruckUseCase(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public List<Order> Execute(Guid foodTruckId)
        {
            return _orderRepository.ListByFoodTruck(foodTruckId);
        }
    }
}
