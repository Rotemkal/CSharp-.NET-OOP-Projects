using System;

namespace Ex03.GarageLogic
{
    public abstract class Motorcycle : Vehicle
    {
        public eLicenseType LicenseType { get; set; }
        public int EngineCapacity { get; set; }

        public override void InflateAllWheels(float i_AirToAdd)
        {
            for (int i = 0; i < 2; i++)
            {
                this.Wheels[i].InflateWheel(i_AirToAdd);
            }
        }

        public override void SetManufactureNameToAllWheels(string i_ManufactureName)
        {
            for (int i = 0; i < 2; i++)
            {
                this.Wheels[i].ManufacturerName = i_ManufactureName;
            }
        }
    }
}
