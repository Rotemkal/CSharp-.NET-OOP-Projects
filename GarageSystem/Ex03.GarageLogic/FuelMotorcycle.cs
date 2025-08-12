using System;
using System.Collections.Generic;
using Ex03.GarageLogic.Enums;

namespace Ex03.GarageLogic
{
    public class FuelMotorcycle : Motorcycle
    {
        public FuelEngine Engine { get; private set; }

        public FuelMotorcycle(string i_LicenseID, string i_ModelName)
        {
            this.Engine = new FuelEngine(eFuelType.Octan98, 5.8f);
            this.LicenseID = i_LicenseID;
            this.ModelName = i_ModelName;
            this.Wheels = new List<Wheel>();
            for (int i = 0; i < 2; i++)
            {
                this.Wheels.Add(new Wheel(30));
            }
        }

        public override Engine GetEngine()
        {
            return this.Engine;
        }

        public override Dictionary<string, string> GetVehicleProprties()
        {
            Dictionary<string, string> vehicleProprties = new Dictionary<string, string>();
            vehicleProprties.Add("current fuel amount", "");
            vehicleProprties.Add("license type", "");
            vehicleProprties.Add("engine capacity", "");

            return vehicleProprties;
        }

        public override void SetVehicleProperties(Dictionary<string, string> i_VehicleProprties)
        {
            this.Engine.CurrentEnergyAmount = float.Parse(i_VehicleProprties["current fuel amount"]);
            this.LicenseType = (eLicenseType)Enum.Parse(typeof(eLicenseType), i_VehicleProprties["license type"]);
            this.EngineCapacity = int.Parse(i_VehicleProprties["engine capacity"]);
        }

        public override string ToString()
        {
            return string.Format(@"
Vehicle Type: Fuel Motorcycle
License ID: {0}
Model Name: {1}
Wheel Manufacturer: {2}
Number of Wheels: Two
Wheel Air-Pressure: {3}
Fuel Type: {4}
Energy Left (%): {5}
License Type: {6}
Engine Capacity: {7}",
                this.LicenseID,
                this.ModelName,
                this.Wheels[0].ManufacturerName,
                this.Wheels[0].CurrentAirPressure,
                this.Engine.FuelType,
                this.EnergyPercentage,
                this.LicenseType,
                this.EngineCapacity);
        }
    }
}
