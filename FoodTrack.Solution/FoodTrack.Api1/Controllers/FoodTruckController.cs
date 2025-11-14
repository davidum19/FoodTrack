using FoodTrack.Application.Interfaces;
using FoodTrack.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace FoodTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FoodTruckController : ControllerBase
    {
        private readonly IFoodTruckRepository _foodTruckRepository;

        public FoodTruckController(IFoodTruckRepository foodTruckRepository)
        {
            _foodTruckRepository = foodTruckRepository;
        }

        // Agregar un FoodTruck
        [HttpPost]
        public IActionResult AddFoodTruck([FromBody] FoodTruck foodTruck)
        {
            _foodTruckRepository.Add(foodTruck);
            return Ok(foodTruck);
        }

        // Listar todos los FoodTrucks
        [HttpGet]
        public IActionResult ListAll()
        {
            List<FoodTruck> trucks = _foodTruckRepository.ListAll();
            return Ok(trucks);
        }
    }
}
