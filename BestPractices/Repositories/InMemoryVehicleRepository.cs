using Best_Practices.Models;
using Best_Practices.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace Best_Practices.Infrastructure
{
    public class InMemoryVehicleRepository : IVehicleRepository
    {
        private static readonly List<Vehicle> Vehicles = new List<Vehicle>();


        public ICollection<Vehicle> GetVehicles()
        {
            return Vehicles;
        }

        public void AddVehicle(Vehicle vehicle)
        {
            Vehicles.Add(vehicle);
        }

        public Vehicle Find(string id)
        {
            return Vehicles.FirstOrDefault(v => v.Id == id);
        }
    }
}
