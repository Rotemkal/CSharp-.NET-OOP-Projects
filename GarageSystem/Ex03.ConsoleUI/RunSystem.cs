using System;
using Ex03.GarageLogic;

namespace Ex03.ConsoleUI
{
    public class RunSystem
    {
        public static void Run()
        {
            GarageManager garageManager = new GarageManager();
            int userChoice;
            bool keepRunning = true;

            while (keepRunning)
            {
                GarageUI.PrintMenu();
                userChoice = GarageUI.ReadAndValidateMenuChoice();

                switch (userChoice)
                {
                    case 1:
                        garageManager.LoadVehiclesFromFile();
                        break;
                    case 2:
                        GarageUI.InsertVehicle(garageManager);
                        break;
                    case 3:
                        GarageUI.PrintLicenseIDs(garageManager);
                        break;
                    case 4:
                        GarageUI.ValidateAndChangeStatus(garageManager);
                        break;
                    case 5:
                        GarageUI.ValidateAndInflateToMax(garageManager);
                        break;
                    case 6:
                        GarageUI.ValidateAndFuelTheVehicle(garageManager);
                        break;
                    case 7:
                        GarageUI.ValidateAndChargeVehicle(garageManager);
                        break;
                    case 8:
                        GarageUI.PrintVehicleDetails(garageManager);
                        break;
                }

                if (!GarageUI.GoBackToMainMenu())
                {
                    Console.WriteLine("Thank you for using our garage system. Hope you found it helpfull!");
                    keepRunning = false;
                }
            }
        }
        

    }
}
