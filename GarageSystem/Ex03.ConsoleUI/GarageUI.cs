using System;
using System.Collections.Generic;
using Ex03.GarageLogic;
using Ex03.GarageLogic.Enums;

namespace Ex03.ConsoleUI
{
    public class GarageUI
    {
        public static void PrintMenu()
        {
            Console.Clear();

            Console.WriteLine(@"
===============================
    Garage Management Menu
===============================

1. Load the system with vehicles from file
2. Insert a new vehicle into the garage
3. Display all license numbers in the garage (with optional filtering by status)
4. Change the status of a vehicle in the garage
5. Inflate wheels to maximum pressure
6. Refuel a vehicle with fuel engine
7. Recharge an electric vehicle
8. Display full details of a vehicle

Please enter your choice (1-8):"
            );
        }

        public static int ReadAndValidateMenuChoice()
        {
            int userChoice = 0;
            bool isValidChoice = false, isANumber;

            while (!isValidChoice)
            {
                isANumber = int.TryParse(Console.ReadLine(), out userChoice);
                if (isANumber && userChoice >= 1 && userChoice <= 8)
                {
                    isValidChoice = true;
                }
                else
                {
                    Console.Write("Your choice is not valid, please enter a number between 1 to 8: ");
                }
            }

            return userChoice;
        }

        public static void InsertVehicle(GarageManager i_GarageManager)
        {
            string licenseID;
            string userVehicle;

            Console.Write("Please enter license id: ");
            licenseID = Console.ReadLine();

            if (i_GarageManager.IsVehicleInGarage(licenseID))
            {
                i_GarageManager.ChangeVehicleStatus(licenseID, eVehicleStatus.InRepair);
                Console.WriteLine("Your vehicle is already in the garage. Status changed to: In Repair.");
            }
            else
            {
                userVehicle = readAndValidateVehicleChoice();
                validateAndInsertVehicle(i_GarageManager, userVehicle, licenseID);
            }
        }

        private static string readAndValidateVehicleChoice()
        {
            string userVehicle;
            bool isValidVehicle = false;

            Console.Write("Please enter the type of vehicle you want to insert into the garage (each word starts with capital letter): ");
            userVehicle = Console.ReadLine();
            userVehicle = userVehicle.Replace(" ", "");
            isValidVehicle = VehicleCreator.SupportedTypes.Contains(userVehicle);

            while (!isValidVehicle)
            {          
                Console.Write("Your vehicle type is invalid. Please enter the a valid type: ");
                userVehicle = Console.ReadLine();
                userVehicle = userVehicle.Replace(" ", "");
                isValidVehicle = VehicleCreator.SupportedTypes.Contains(userVehicle);
            }

            return userVehicle;
        }

        private static void validateAndInsertVehicle(GarageManager i_GarageManager, string i_VehicleType, string i_LicenseID)
        {
            Vehicle vehicleToInsert;
            string modelName, ownerName, ownerPhone, wheelManufactureName, propertyValue;
            float currentAirPressure;
            Dictionary<string, string> vehiclePropertiesGet;
            Dictionary<string, string> vehiclePropertiesSet = new Dictionary<string, string>();
            bool isValid = false, firstTry = true;

            while (!isValid)
            {
                try
                {
                    Console.Write("Please enter model name: ");
                    modelName = Console.ReadLine();
                    Console.Write("Please enter owner's name: ");
                    ownerName = Console.ReadLine();
                    Console.Write("Please enter owner's phone: ");
                    ownerPhone = Console.ReadLine();
                    Console.Write("Please enter wheel manufacturer name: ");
                    wheelManufactureName = Console.ReadLine();
                    Console.Write("Please enter current air pressure in wheels: ");
                    currentAirPressure = float.Parse(Console.ReadLine());
                    vehicleToInsert = VehicleCreator.CreateVehicle(i_VehicleType, i_LicenseID, modelName);

                    Validation.ValidateAirPressureRange(vehicleToInsert.Wheels[0].MaxAirPressure, currentAirPressure);
                    
                    vehicleToInsert.SetManufactureNameToAllWheels(wheelManufactureName);
                    vehicleToInsert.InflateAllWheels(currentAirPressure);

                    vehiclePropertiesGet = vehicleToInsert.GetVehicleProprties();
                    foreach (string propertyName in vehiclePropertiesGet.Keys)
                    {
                        Console.Write("Please enter " + propertyName + ": ");
                        propertyValue = Console.ReadLine();
                        if (firstTry)
                        {
                            vehiclePropertiesSet.Add(propertyName, propertyValue);
                        }
                        else
                        {
                            vehiclePropertiesSet[propertyName] = propertyValue;
                        }
                    }

                    vehicleToInsert.SetVehicleProperties(vehiclePropertiesSet);
                    vehicleToInsert.EnergyPercentage = vehicleToInsert.GetCurrentEnergy() / vehicleToInsert.GetMaxEnergy() * 100;

                    Validation.ValidateEnergyAmountRange(vehicleToInsert.GetMaxEnergy(), vehicleToInsert.GetCurrentEnergy());

                    i_GarageManager.AddVehicle(vehicleToInsert, ownerName, ownerPhone);

                    isValid = true;
                }
                catch (FormatException formatEx)
                {
                    Console.WriteLine("Your input is in wrong format.");
                }
                catch (ArgumentException argumentEx)
                {
                    Console.WriteLine("You entered an invalid argumnent.");
                }
                catch (ValueOutOfRangeException outOfRangeEx)
                {
                    Console.WriteLine("Your input is out of range.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Oops! An error occurred.");
                }
                finally
                {
                    firstTry = false;
                }
            }
        }

        public static void PrintLicenseIDs(GarageManager i_GarageManager)
        {
            string filter;
            eVehicleStatus status;
            bool isValid = false;

            while (!isValid)
            {
                Console.Write("Please enter filter (All / InRepair / Repaired / Paid): ");
                filter = Console.ReadLine();

                try
                {
                    if (filter == "All")
                    {
                        Console.WriteLine(i_GarageManager.GetAllLicenseIDs());
                    }
                    else
                    {
                        status = (eVehicleStatus)Enum.Parse(typeof(eVehicleStatus), filter);
                        Console.WriteLine(i_GarageManager.GetFilteredLicenseIDs(status));
                    }

                    isValid = true;
                }
                catch (FormatException formatEx)
                {
                    Console.WriteLine("Your input is in wrong format.");
                }
                catch (ArgumentException argumentEx)
                {
                    Console.WriteLine("You entered an invalid status.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Oops! An error occurred.");
                }
            }
        }

        public static void ValidateAndChangeStatus(GarageManager i_GarageManager)
        {
            string licenseID;
            bool isValid = false;
            eVehicleStatus status;

            while (!isValid)
            {
                Console.Write("Please enter License ID: ");
                licenseID = Console.ReadLine();

                try
                {
                    Console.Write("Please enter new status for your vehicle: ");
                    status = (eVehicleStatus)Enum.Parse(typeof(eVehicleStatus), Console.ReadLine());

                    i_GarageManager.ChangeVehicleStatus(licenseID, status);

                    isValid = true;
                }
                catch (FormatException formatEx)
                {
                    Console.WriteLine("Your input is in wrong format.");
                }
                catch (ArgumentException argumentEx)
                {
                    if (argumentEx.Message.StartsWith("Your vehicle"))
                    {
                        Console.WriteLine(argumentEx.Message);
                    }
                    else
                    {
                        Console.WriteLine("Invalid status.");
                    }
                        
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Oops! An error occurred.");
                }
            }
        }

        public static void ValidateAndInflateToMax(GarageManager i_GarageManager)
        {
            string licenseID;
            bool isValid = false;
              
            while (!isValid)
            {
                Console.Write("Please enter License ID: ");
                licenseID = Console.ReadLine();

                try
                {
                    i_GarageManager.InflateToMax(licenseID);

                    isValid = true;
                }
                catch (ArgumentException argumentEx)
                {
                    Console.WriteLine("Your vehicle is not in our garage.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Oops! An error occurred.");
                }
            }
        }

        public static void ValidateAndFuelTheVehicle(GarageManager i_GarageManager)
        {
            string licenseID;
            bool isValid = false;
            float litersToRefuel;
            eFuelType fuelType;

            while (!isValid)
            {
                Console.Write("Please enter License ID: ");
                licenseID = Console.ReadLine();

                try
                {
                    Console.Write("Please Enter fuel type (Octan98 / Octan96 / Octan95 / Soler): ");
                    fuelType = (eFuelType)Enum.Parse(typeof(eFuelType), Console.ReadLine());
                    Console.Write("Please enter amount of liters to refuel: ");
                    litersToRefuel = float.Parse(Console.ReadLine());
                    i_GarageManager.FuelTheVehicle(licenseID, fuelType, litersToRefuel);


                    isValid = true;
                }
                catch (ArgumentException argumentEx)
                {
                    Console.WriteLine(argumentEx.Message);
                }
                catch (ValueOutOfRangeException outOfRangeEx)
                {
                    Console.WriteLine("Your input is out of range.");
                }
                catch (FormatException formatEx)
                {
                    Console.WriteLine("Your input is in wrong format.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Oops! An error occurred.");
                }
            }
        }

        public static void ValidateAndChargeVehicle(GarageManager i_GarageManager)
        {
            string licenseID;
            bool isValid = false;
            float minutesToCharge;

            while (!isValid)
            {
                Console.Write("Please enter License ID: ");
                licenseID = Console.ReadLine();

                try
                {
                    Console.Write("Please enter number of minutes to charge: ");
                    minutesToCharge = float.Parse(Console.ReadLine());
                    i_GarageManager.ChargeVehicle(licenseID, minutesToCharge);

                    isValid = true;
                }
                catch (ArgumentException argumentEx)
                {
                    Console.WriteLine(argumentEx.Message);
                }
                catch (ValueOutOfRangeException outOfRangeEx)
                {
                    Console.WriteLine("Your input is out of range.");
                }
                catch (FormatException formatEx)
                {
                    Console.WriteLine("Your input is in wrong format.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Oops! An error occurred.");
                }
            }
        }

        public static void PrintVehicleDetails(GarageManager i_GarageManager)
        {
            string licenseID;
            bool isValid = false;

            while (!isValid)
            {
                Console.Write("Please enter License ID: ");
                licenseID = Console.ReadLine();

                try
                {
                    Console.WriteLine(i_GarageManager.VehicleDetailsStr(licenseID));

                    isValid = true;
                }
                catch (ArgumentException argumentEx)
                {
                    Console.WriteLine(argumentEx.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Oops! An error occurred.");
                }
            }
        }

        public static bool GoBackToMainMenu()
        {
            string keyPrresed;
            bool goBack;

            Console.WriteLine("Enter 'R' to go back to the main menu.");
            keyPrresed = Console.ReadLine();
            if (keyPrresed == "R")
            {
                goBack = true;
            }
            else
            {
                goBack = false;
            }

            return goBack;
        }
    }
}
