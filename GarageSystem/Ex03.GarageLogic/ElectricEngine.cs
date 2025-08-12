using System;

namespace Ex03.GarageLogic
{
    public class ElectricEngine : Engine
    {
        public ElectricEngine(float i_MaxBatteryHours)
        {
            this.CurrentEnergyAmount = 0;
            this.MaxEnergyAmount = i_MaxBatteryHours;
        }
    }
}
