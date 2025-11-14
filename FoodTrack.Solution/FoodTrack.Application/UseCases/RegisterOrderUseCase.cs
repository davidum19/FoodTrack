using FoodTrack.Application.Interfaces;
using FoodTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Application.UseCases
{
    public class RegisterOrderUseCase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IEventLogRepository _eventLogRepository;

        public RegisterOrderUseCase(IOrderRepository orderRepository, IEventLogRepository eventLogRepository)
        {
            _orderRepository = orderRepository;
            _eventLogRepository = eventLogRepository;
        }

        public void Execute(Order order)
        {
            order.Timestamp = DateTime.Now;
            order.Estado = Domain.Enums.OrderStatus.Creada;

            
            order.Total = order.Items.Sum(i => i.Precio * i.Cantidad);

            _orderRepository.Add(order);

            
            var log = new EventLog
            {
                OrderId = order.Id,
                EstadoAnterior = null,
                EstadoNuevo = order.Estado.ToString(),
                Fecha = DateTime.Now
            };
            _eventLogRepository.Add(log);
        }
    }
}
