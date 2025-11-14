using FoodTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Application.Interfaces
{
    public interface IFoodTruckRepository
    {
        void Add(FoodTruck foodTruck);
        FoodTruck GetById(Guid id);
        List<FoodTruck> ListAll();
    }
}
