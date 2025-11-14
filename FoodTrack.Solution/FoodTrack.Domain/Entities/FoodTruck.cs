using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Domain.Entities
{
    public  class FoodTruck
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
        public string UbicacionActual { get; set; }
    }
}
