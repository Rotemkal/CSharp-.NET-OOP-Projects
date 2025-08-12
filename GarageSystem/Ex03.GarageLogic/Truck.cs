using System;
using System.Collections.Generic;
using Ex03.GarageLogic.Enums;

namespace Ex03.GarageLogic
{
    public class Truck : Vehicle
    {
        public bool CarryDangerousSubstances { get; set; }
        public float CargoCapacity { get; set; }
        public FuelEngine Engine { get; private set; }

        public Truck(string i_LicenseID, string i_ModelName)
        {
            this.Engine = new FuelEngine(eFuelType.Soler, 135);
            this.LicenseID = i_LicenseID;
            this.ModelName = i_ModelName;
            this.Wheels = new List<Wheel>();
            for (int i = 0; i < 12; i++)
            {
                this.Wheels.Add(new Wheel(27));
            }
        }

        public override Dictionary<String, String> GetVehicleProprties()
        {
            Dictionary<string, string> vehicleProprties = new Dictionary<string, string>();
            vehicleProprties.Add("current fuel amount", "");
            vehicleProprties.Add("if your truck carry dangerous substances", "");
            vehicleProprties.Add("cargo capacity", "");

            return vehicleProprties;
        }

        public override void SetVehicleProperties(Dictionary<String, String> i_VehicleProprties)
        {
            this.Engine.CurrentEnergyAmount = float.Parse(i_VehicleProprties["current fuel amount"]);
            if (i_VehicleProprties["if your truck carry dangerous substances"] == "Yes")
            {
                this.CarryDangerousSubstances = true;
            }
            else
            {
                if (i_VehicleProprties["if your truck carry dangerous substances"] == "No")
                {
                    this.CarryDangerousSubstances = false;
                }
                else
                {
                    throw new ArgumentException();
                }    
            }

            this.CargoCapacity = float.Parse(i_VehicleProprties["cargo capacity"]);
        }

        public override Engine GetEngine()
        {
            return this.Engine;
        }

        public override void InflateAllWheels(float i_AirToAdd)
        {
            for (int i = 0; i < 12; i++)
            {
                this.Wheels[i].InflateWheel(i_AirToAdd);
            }
        }

        public override void SetManufactureNameToAllWheels(string i_ManufactureName)
        {
            for (int i = 0; i < 12; i++)
            {
                this.Wheels[i].ManufacturerName = i_ManufactureName;
            }
        }

        public override string ToString()
        {
            return string.Format(@"
Vehicle Type: Truck
License ID: {0}
Model Name: {1}
Wheel Manufacturer: {2}
Number of Wheels: Twelve
Wheel Air-Pressure: {3}
Fuel Type: {4}
Energy Left (%): {5}
Does carry dangerous substances: {6}
Cargo Capacity: {7}",
                this.LicenseID,
                this.ModelName,
                this.Wheels[0].ManufacturerName,
                this.Wheels[0].CurrentAirPressure,
                this.Engine.FuelType,
                this.EnergyPercentage,
                this.CarryDangerousSubstances ? "Yes" : "No",
                this.CargoCapacity);
        }
    }
}
