using FoodTrack.Application.Interfaces;
using FoodTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Infrastructure.Repositories
{
    public class InMemoryFoodTruckRepository : IFoodTruckRepository
    {
        private readonly List<FoodTruck> _foodTrucks = new List<FoodTruck>();

        public void Add(FoodTruck foodTruck)
        {
            _foodTrucks.Add(foodTruck);
        }

        public FoodTruck GetById(Guid id)
        {
            return _foodTrucks.FirstOrDefault(f => f.Id == id);
        }

        public List<FoodTruck> ListAll()
        {
            return _foodTrucks.ToList();
        }
    }
}
