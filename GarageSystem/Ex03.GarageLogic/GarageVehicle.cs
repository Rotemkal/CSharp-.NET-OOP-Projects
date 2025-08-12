using System;

namespace Ex03.GarageLogic
{
    class GarageVehicle
    {
        public Vehicle Vehicle { get; set; }
        public string OwnerName { get; }
        public string OwnerPhone { get; }
        public eVehicleStatus Status { get; set; }

        public GarageVehicle(Vehicle i_Vehicle, string i_OwnerName, string i_OwnerPhone)
        {
            this.Vehicle = i_Vehicle;
            this.OwnerName = i_OwnerName;
            this.OwnerPhone = i_OwnerPhone;
            this.Status = eVehicleStatus.InRepair;
        }

        public override string ToString()
        {
            return string.Format(@"
------- Vehicle Details -------
Owner Name: {0}
Owner Phone: {1}",
                this.OwnerName,
                this.OwnerPhone) + this.Vehicle.ToString();
        }
    }
}
