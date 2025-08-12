using System;


namespace Ex03.GarageLogic
{
    public class Validation
    {
        public static void ValidateAirPressureRange(float i_MaxAirPressure, float i_AirPressureToCheck)
        {
            if (i_AirPressureToCheck > i_MaxAirPressure || i_AirPressureToCheck < 0)
            {
                throw new ValueOutOfRangeException(0, i_MaxAirPressure);
            }
        }

        public static void ValidateEnergyAmountRange(float i_MaxEnergyAmount, float i_EnergyAmountToCheck)
        {
            if (i_EnergyAmountToCheck > i_MaxEnergyAmount || i_EnergyAmountToCheck < 0)
            {
                throw new ValueOutOfRangeException(0, i_MaxEnergyAmount);
            }
        }
    }
}
