using System;

namespace Ex03.GarageLogic
{
    public class FuelEngine : Engine
    {
        public eFuelType FuelType { get; private set; }

        public FuelEngine(eFuelType i_FuelType, float i_MaxFuelAmount)
        {
            this.FuelType = i_FuelType;
            this.CurrentEnergyAmount = 0;
            this.MaxEnergyAmount = i_MaxFuelAmount;
        }
    }
}
