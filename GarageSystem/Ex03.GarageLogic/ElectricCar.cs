using System;
using System.Collections.Generic;
using Ex03.GarageLogic.Enums;

namespace Ex03.GarageLogic
{
    public class ElectricCar : Car
    {
        public ElectricEngine Engine { get; private set; }

        public ElectricCar(string i_LicenseID, string i_ModelName)
        {
            this.Engine = new ElectricEngine(4.8f);
            this.LicenseID = i_LicenseID;
            this.ModelName = i_ModelName;
            this.Wheels = new List<Wheel>();
            for (int i = 0; i < 5; i++)
            {
                this.Wheels.Add(new Wheel(32));
            }
        }

        public override Dictionary<string, string> GetVehicleProprties()
        {
            Dictionary<string, string> vehicleProprties = new Dictionary<string, string>();
            vehicleProprties.Add("current batteryHours", "");
            vehicleProprties.Add("car color", "");
            vehicleProprties.Add("number of doors", "");

            return vehicleProprties;
        }

        public override void SetVehicleProperties(Dictionary<string, string> i_VehicleProprties)
        {
            this.Engine.CurrentEnergyAmount = float.Parse(i_VehicleProprties["current batteryHours"]);
            this.CarColor = (eCarColor)Enum.Parse(typeof(eCarColor), i_VehicleProprties["car color"]);
            this.NumberOfDoors = (eNumOfDoors)Enum.Parse(typeof(eNumOfDoors), i_VehicleProprties["number of doors"]);
        }

        public override Engine GetEngine()
        {
            return this.Engine;
        }

        public override string ToString()
        {
            return string.Format(@"
Vehicle Type: Electric Car
License ID: {0}
Model Name: {1}
Wheel Manufacturer: {2}
Number of Wheels: Five
Wheel Air-Pressure: {3}
Energy Left (%): {4}
Car Color: {5}
Number of Doors: {6}",
                this.LicenseID,
                this.ModelName,
                this.Wheels[0].ManufacturerName,
                this.Wheels[0].CurrentAirPressure,
                this.EnergyPercentage,
                this.CarColor,
                this.NumberOfDoors);
        }
    }
}
