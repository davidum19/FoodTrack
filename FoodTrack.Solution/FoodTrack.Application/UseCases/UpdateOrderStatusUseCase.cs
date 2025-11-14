using FoodTrack.Application.Interfaces;
using FoodTrack.Domain.Entities;
using FoodTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Application.UseCases
{
    public class UpdateOrderStatusUseCase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IEventLogRepository _eventLogRepository;

        public UpdateOrderStatusUseCase(IOrderRepository orderRepository, IEventLogRepository eventLogRepository)
        {
            _orderRepository = orderRepository;
            _eventLogRepository = eventLogRepository;
        }

        public void Execute(Guid orderId, OrderStatus nuevoEstado)
        {
            var order = _orderRepository.GetById(orderId);
            if (order == null) return;

            var estadoAnterior = order.Estado;
            order.Estado = nuevoEstado;

            _orderRepository.Update(order);

            var log = new EventLog
            {
                OrderId = order.Id,
                EstadoAnterior = estadoAnterior.ToString(),
                EstadoNuevo = nuevoEstado.ToString(),
                Fecha = DateTime.Now
            };
            _eventLogRepository.Add(log);
        }
    }
}
