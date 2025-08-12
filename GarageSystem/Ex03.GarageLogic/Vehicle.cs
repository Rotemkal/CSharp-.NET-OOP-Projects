using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public abstract class Vehicle
    {
        public string ModelName { get; set; }
        public string LicenseID { get; set; }
        public float EnergyPercentage { get; set; }
        public List<Wheel> Wheels { get; set; }

        public abstract Dictionary<string, string> GetVehicleProprties();

        public abstract void SetVehicleProperties(Dictionary<string, string> i_VehicleProprties);

        public abstract void InflateAllWheels(float i_AirToAdd);

        public abstract void SetManufactureNameToAllWheels(string i_ManufactureName);

        public float GetCurrentEnergy()
        {
            return this.GetEngine().CurrentEnergyAmount;
        }

        public float GetMaxEnergy()
        {
            return this.GetEngine().MaxEnergyAmount;
        }

        public abstract Engine GetEngine();
    }
}
