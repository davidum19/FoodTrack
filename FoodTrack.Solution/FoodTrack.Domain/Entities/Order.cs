using FoodTrack.Domain.Enums;
using FoodTrack.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid FoodTruckId { get; set; }
        public List<Item> Items { get; set; } = new List<Item>();
        public OrderStatus Estado { get; set; }
        public decimal Total { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
