using System;
using Ex03.GarageLogic.Enums;

namespace Ex03.GarageLogic
{
    public abstract class Car : Vehicle
    {
        public eCarColor CarColor { get; set; }
        public eNumOfDoors NumberOfDoors { get; set; }

        public override void InflateAllWheels(float i_AirToAdd)
        {
            for (int i = 0; i < 5; i++)
            {
                this.Wheels[i].InflateWheel(i_AirToAdd);
            }
        }

        public override void SetManufactureNameToAllWheels(string i_ManufactureName)
        {
            for (int i = 0; i < 5; i++)
            {
                this.Wheels[i].ManufacturerName = i_ManufactureName;
            }
        }
    }
}
