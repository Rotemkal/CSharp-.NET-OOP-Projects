using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class ElectricMotorcycle : Motorcycle
    {
        public ElectricEngine Engine { get; private set; }

        public ElectricMotorcycle(string i_LicenseID, string i_ModelName)
        {
            this.Engine = new ElectricEngine(3.2f);
            this.LicenseID = i_LicenseID;
            this.ModelName = i_ModelName;
            this.Wheels = new List<Wheel>();
            for (int i = 0; i < 2; i++)
            {
                this.Wheels.Add(new Wheel(30));
            }
        }

        public override Dictionary<string, string> GetVehicleProprties()
        {
            Dictionary<string, string> vehicleProprties = new Dictionary<string, string>();
            vehicleProprties.Add("current battery hours", "");
            vehicleProprties.Add("license type", "");
            vehicleProprties.Add("engine capacity", "");

            return vehicleProprties;
        }

        public override void SetVehicleProperties(Dictionary<string, string> i_VehicleProprties)
        {
            this.Engine.CurrentEnergyAmount = float.Parse(i_VehicleProprties["current battery hours"]);
            this.LicenseType = (eLicenseType)Enum.Parse(typeof(eLicenseType), i_VehicleProprties["license type"]);
            this.EngineCapacity = int.Parse(i_VehicleProprties["engine capacity"]);
        }

        public override Engine GetEngine()
        {
            return this.Engine;
        }

        public override string ToString()
        {
            return string.Format(@"
Vehicle Type: Electric Motorcycle
License ID: {0}
Model Name: {1}
Wheel Manufacturer: {2}
Number of Wheels: Two
Wheel Air-Pressure: {3}
Energy Left (%): {4}
License Type: {5}
Engine Capacity: {6}",
                this.LicenseID,
                this.ModelName,
                this.Wheels[0].ManufacturerName,
                this.Wheels[0].CurrentAirPressure,
                this.EnergyPercentage,
                this.LicenseType,
                this.EngineCapacity);
        }
    }
}
