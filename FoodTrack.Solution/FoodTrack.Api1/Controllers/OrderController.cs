using FoodTrack.Application.UseCases;
using FoodTrack.Domain.Entities;
using FoodTrack.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace FoodTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly RegisterOrderUseCase _registerOrderUseCase;
        private readonly UpdateOrderStatusUseCase _updateOrderStatusUseCase;
        private readonly ListOrdersByFoodTruckUseCase _listOrdersByFoodTruckUseCase;

        public OrderController(
            RegisterOrderUseCase registerOrderUseCase,
            UpdateOrderStatusUseCase updateOrderStatusUseCase,
            ListOrdersByFoodTruckUseCase listOrdersByFoodTruckUseCase)
        {
            _registerOrderUseCase = registerOrderUseCase;
            _updateOrderStatusUseCase = updateOrderStatusUseCase;
            _listOrdersByFoodTruckUseCase = listOrdersByFoodTruckUseCase;
        }

        // Método para registrar orden
        [HttpPost]
        public IActionResult RegisterOrder([FromBody] Order order)
        {
            _registerOrderUseCase.Execute(order);
            return Ok(order);
        }

        // Método para actualizar estado de la orden
        [HttpPut("{orderId}/status")]
        public IActionResult UpdateOrderStatus(Guid orderId, [FromBody] OrderStatus nuevoEstado)
        {
            _updateOrderStatusUseCase.Execute(orderId, nuevoEstado);
            return Ok();
        }

        // Método para listar órdenes por FoodTruck
        [HttpGet("foodtruck/{foodTruckId}")]
        public IActionResult ListOrdersByFoodTruck(Guid foodTruckId)
        {
            List<Order> orders = _listOrdersByFoodTruckUseCase.Execute(foodTruckId);
            return Ok(orders);
        }
    }
}
