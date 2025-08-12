# Garage Management System

## Authors
- **Rotem Kalir**  
- **Adi Gol**

## Overview
This project implements a **Garage Management System** in C#.  
It models a garage that manages different types of vehicles, their owners, and their current status in the garage.  
The system is object-oriented, utilizing class hierarchies, inheritance, and composition to represent real-world entities such as vehicles, engines, and wheels.

---

## Main Classes

### **GarageManager**
Represents the system that manages the garage operations.

### **GarageVehicle**
Represents a vehicle inside the garage, wrapping a `Vehicle` object with additional details:  
- Owner name  
- Owner phone number  
- Current vehicle status in the garage

### **Vehicle** (Abstract)
Base class for all vehicle types.

### **Car** (Abstract)
Inherits from `Vehicle` and adds properties specific to cars.

### **Motorcycle** (Abstract)
Inherits from `Vehicle` and adds properties specific to motorcycles.

### **Truck**
Represents a truck. Inherits from `Vehicle`.

### **Engine** (Abstract)
Base class for both fuel-based and electric engines.

### **FuelEngine**
Represents a fuel-based engine.  
Used as a data member for fuel-powered vehicles (composition).

### **ElectricEngine**
Represents an electric engine.  
Used as a data member for electric-powered vehicles (composition).

### **Wheel**
Represents a wheel.  
Every `Vehicle` subclass contains a list of `Wheel` objects.

### **FuelCar**
Represents a regular fuel-powered car.  
Inherits from `Car`.

### **ElectricCar**
Represents an electric car.  
Inherits from `Car`.

### **FuelMotorcycle**
Represents a regular fuel-powered motorcycle.  
Inherits from `Motorcycle`.

### **ElectricMotorcycle**
Represents an electric motorcycle.  
Inherits from `Motorcycle`.

---

## Enumerations

- **`eFuelType`** – Fuel type for fuel-powered vehicles entering the garage.  
- **`eVehicleStatus`** – Status of the vehicle in the garage.  
- **`eCarColor`** – Car color options.  
- **`eLicenseType`** – License type for motorcycles.  
- **`eNumOfDoors`** – Possible number of doors for a car.

---

## Inheritance Diagram
## Inheritance Diagrams
![Inheritance Diagram 1](docs/classDiagram1.png)
![Inheritance Diagram 2](docs/classDiagram2.png)

---

## How to Run
1. Open the `.csproj` file in Visual Studio.  
2. Build the project (`Ctrl+Shift+B`).  
3. Run the program (`F5` or `Ctrl+F5`).  
