using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ex03.GarageLogic
{
    public class GarageManager
    {
        private Dictionary<string, GarageVehicle> m_GarageVehicles;
        public GarageManager()
        {
            m_GarageVehicles = new Dictionary<string, GarageVehicle>();
        }

        public void LoadVehiclesFromFile()
        {
            string[] lines, vehicleValues;

            if (!File.Exists("Vehicles.db"))
            {
                throw new FileNotFoundException("Vehicles.db file does not exist.");
            }

            lines = File.ReadAllLines("Vehicles.db");

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith("*"))
                {
                    break;
                }

                vehicleValues = lines[i].Split(',');

                try
                {
                    this.ValidateAndInsertVehicleFromFile(vehicleValues);
                }
                catch (FormatException formatEx)
                {
                    throw new FormatException("Wrong format in line " + (i + 1));
                }

                catch (Exception ex)
                {
                    Console.WriteLine("Oops! An error occurred.");
                }
            }
        }

        public void ValidateAndInsertVehicleFromFile(string[] i_VehicleValues )
        {
            if (!this.IsVehicleInGarage(i_VehicleValues[1]))
            {
                Vehicle vehicleToLoadFromFile;
                float currentEnergyAmount;
                string[] spesificProperties = new string[3];
                int j = 0;
                bool firstTry = true;
                Dictionary<string, string> vehiclePropertiesGet;
                Dictionary<string, string> vehiclePropertiesSet = new Dictionary<string, string>();

                vehicleToLoadFromFile = VehicleCreator.CreateVehicle(i_VehicleValues[0], i_VehicleValues[1], i_VehicleValues[2]);
                vehicleToLoadFromFile.EnergyPercentage = float.Parse(i_VehicleValues[3]);
                currentEnergyAmount = vehicleToLoadFromFile.EnergyPercentage / 100 * vehicleToLoadFromFile.GetMaxEnergy();

                Validation.ValidateAirPressureRange(vehicleToLoadFromFile.Wheels[0].MaxAirPressure, float.Parse(i_VehicleValues[5]));

                vehicleToLoadFromFile.SetManufactureNameToAllWheels(i_VehicleValues[4]);
                vehicleToLoadFromFile.InflateAllWheels(float.Parse(i_VehicleValues[5]));
                this.AddVehicle(vehicleToLoadFromFile, i_VehicleValues[6], i_VehicleValues[7]);
                vehiclePropertiesGet = vehicleToLoadFromFile.GetVehicleProprties();

                spesificProperties[0] = currentEnergyAmount.ToString();
                spesificProperties[1] = i_VehicleValues[8];
                spesificProperties[2] = i_VehicleValues[9];

                foreach (string propertyName in vehiclePropertiesGet.Keys)
                {
                    if (j < spesificProperties.Length)
                    {
                        if (firstTry)
                        {
                            vehiclePropertiesSet.Add(propertyName, spesificProperties[j]);
                        }
                        else
                        {
                            vehiclePropertiesSet[propertyName] = spesificProperties[j];
                        }
                        j++;
                    }
                }

                vehicleToLoadFromFile.SetVehicleProperties(vehiclePropertiesSet);
            }
            else
            {
                this.ChangeVehicleStatus(i_VehicleValues[1], eVehicleStatus.InRepair);
            }
        }

        public void AddVehicle(Vehicle i_VehicleToAdd, string i_OwnerName, string i_OwnerPhone)
        {
            GarageVehicle newGarageVehicle = new GarageVehicle(i_VehicleToAdd, i_OwnerName, i_OwnerPhone);
            m_GarageVehicles.Add(i_VehicleToAdd.LicenseID, newGarageVehicle);
        }

        public bool IsVehicleInGarage(string i_LicenseID)
        {
            bool isInGrg;

            if (m_GarageVehicles.TryGetValue(i_LicenseID, out GarageVehicle o_GarageVehicle))
            {
                isInGrg = true;
            }
            else
            {
                isInGrg = false;
            }

            return isInGrg;
        }

        public StringBuilder GetAllLicenseIDs()
        {
            StringBuilder result = new StringBuilder();

            foreach (string licenseId in this.m_GarageVehicles.Keys)
            {
                result.Append(licenseId + Environment.NewLine);

            }

            return result;
        }

        public StringBuilder GetFilteredLicenseIDs(eVehicleStatus i_FilterByStatus)
        {
            StringBuilder result = new StringBuilder();

            foreach (GarageVehicle gv in this.m_GarageVehicles.Values)
            {
                if (gv.Status == i_FilterByStatus)
                {
                    result.Append(gv.Vehicle.LicenseID + Environment.NewLine);
                }
            }

            return result;
        }

        public void ChangeVehicleStatus(string i_LicenseID, eVehicleStatus i_VehicleStatus)
        {
            if (m_GarageVehicles.TryGetValue(i_LicenseID, out GarageVehicle o_GarageVehicle))
            {
                o_GarageVehicle.Status = i_VehicleStatus;
            }
            else
            {
                throw new ArgumentException("Your vehicle is not in our garage.");
            }
        }

        public void InflateToMax(string i_LicenseID)
        {
            float airToAdd;

            if (m_GarageVehicles.TryGetValue(i_LicenseID, out GarageVehicle o_GarageVehicle))
            {
                List<Wheel> wheels = o_GarageVehicle.Vehicle.Wheels;

                foreach (Wheel wheel in wheels)
                {
                    airToAdd = wheel.MaxAirPressure - wheel.CurrentAirPressure;
                    wheel.InflateWheel(airToAdd);
                }
            }
            else
            {
                throw new ArgumentException("Your vehicle is not in our garage.");
            }
        }

        public void FuelTheVehicle(string i_LicenseID, eFuelType i_FuelType, float i_LitersToFuel)
        {
            if (m_GarageVehicles.TryGetValue(i_LicenseID, out GarageVehicle o_GarageVehicle))
            {
                if (o_GarageVehicle.Vehicle.GetEngine() is FuelEngine fuelEngine)
                {
                    if (fuelEngine.FuelType == i_FuelType)
                    {
                        o_GarageVehicle.Vehicle.GetEngine().EnergizeVehicle(i_LitersToFuel);
                        o_GarageVehicle.Vehicle.EnergyPercentage = o_GarageVehicle.Vehicle.GetCurrentEnergy() / o_GarageVehicle.Vehicle.GetMaxEnergy() * 100;
                    }
                    else
                    {
                        throw new ArgumentException("The fuel type does not suitable for your vehicle.");
                    }
                }
                else
                {
                    throw new ArgumentException("Your vehicle does not have fuel engine.");
                }

            }
            else
            {
                throw new ArgumentException("Your vehicle is not in our garage.");
            }
        }

        public void ChargeVehicle(string i_LicenseID, float i_MinutesToCharge)
        {
            if (m_GarageVehicles.TryGetValue(i_LicenseID, out GarageVehicle o_GarageVehicle))
            {
                if (o_GarageVehicle.Vehicle.GetEngine() is ElectricEngine electricEngine)
                {
                    o_GarageVehicle.Vehicle.GetEngine().EnergizeVehicle(i_MinutesToCharge / 60);
                    o_GarageVehicle.Vehicle.EnergyPercentage = o_GarageVehicle.Vehicle.GetCurrentEnergy() / o_GarageVehicle.Vehicle.GetMaxEnergy() * 100;
                }
                else
                {
                    throw new ArgumentException("Your vehicle does not have electric engine.");
                }
            }
            else
            {
                throw new ArgumentException("Your vehicle is not in our garage.");
            }
        }

        public string VehicleDetailsStr(string i_LicenseID)
        {
            if (m_GarageVehicles.TryGetValue(i_LicenseID, out GarageVehicle o_GarageVehicle))
            {
                return o_GarageVehicle.ToString();
            }
            else
            {
                throw new ArgumentException("Your vehicle is not in our garage.");
            }
        }
    }
}