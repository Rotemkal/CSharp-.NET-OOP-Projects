using System;

namespace Ex03.GarageLogic
{
    public class Wheel
    {
        public string ManufacturerName { get; set; }
        public float CurrentAirPressure { get; set; }
        public float MaxAirPressure { get; set; }

        public Wheel(float i_MaxAirPressure)
        {
            this.MaxAirPressure = i_MaxAirPressure;
        }

        public void InflateWheel(float i_AirToAdd)
        {
            if (this.CurrentAirPressure + i_AirToAdd <= this.MaxAirPressure)
            {
                this.CurrentAirPressure += i_AirToAdd;
            }
            else
            {
                throw new ValueOutOfRangeException(0, this.MaxAirPressure - this.CurrentAirPressure);
            }
        }
    }
}
