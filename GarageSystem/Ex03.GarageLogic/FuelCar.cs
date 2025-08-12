using System;
using System.Collections.Generic;
using Ex03.GarageLogic.Enums;

namespace Ex03.GarageLogic
{
    public class FuelCar : Car
    {
        public FuelEngine Engine { get; private set; }

        public FuelCar(string i_LicenseID, string i_ModelName)
        {
            this.Engine = new FuelEngine(eFuelType.Octan95, 48);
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
            vehicleProprties.Add("current fuel amount", "");
            vehicleProprties.Add("car color", "");
            vehicleProprties.Add("number of doors", "");

            return vehicleProprties;
        }

        public override void SetVehicleProperties(Dictionary<string, string> i_VehicleProprties)
        {
            this.Engine.CurrentEnergyAmount = float.Parse(i_VehicleProprties["current fuel amount"]);
            this.CarColor = (eCarColor)Enum.Parse(typeof(eCarColor), i_VehicleProprties["car color"]);
            string strValue = i_VehicleProprties["number of doors"];

            if (int.TryParse(i_VehicleProprties["number of doors"], out int numOfDoors) && Enum.IsDefined(typeof(eNumOfDoors), numOfDoors))
            {
                this.NumberOfDoors = (eNumOfDoors)numOfDoors;
            }
            else
            {
                throw new ArgumentException();
            }   
        }

        public override Engine GetEngine()
        {
            return this.Engine;
        }
        public override string ToString()
        {
            return string.Format(@"
Vehicle Type: Fuel Car
License ID: {0}
Model Name: {1}
Wheel Manufacturer: {2}
Number of Wheels: Five
Wheel Air-Pressure: {3}
Fuel Type: {4}
Energy Left (%): {5}
Car Color: {6}
Number of Doors: {7}",
                this.LicenseID,
                this.ModelName,
                this.Wheels[0].ManufacturerName,
                this.Wheels[0].CurrentAirPressure,
                this.Engine.FuelType,
                this.EnergyPercentage,
                this.CarColor,
                this.NumberOfDoors);
        }
    }
}
