using System;

namespace Ex03.GarageLogic
{
    public abstract class Engine
    {
        public float CurrentEnergyAmount { get; set; }
        public float MaxEnergyAmount { get; set; }

        public void EnergizeVehicle(float i_AmountOfEnergy)
        {
            if (this.CurrentEnergyAmount + i_AmountOfEnergy <= this.MaxEnergyAmount)
            {
                this.CurrentEnergyAmount += i_AmountOfEnergy;
            }
            else
            {
                throw new ValueOutOfRangeException(0 , this.MaxEnergyAmount - this.CurrentEnergyAmount);
            }
        }

    }
}
