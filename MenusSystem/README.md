# Hierarchical Console Menu System

## Authors
- **Rotem Kalir**  
- **Adi Gol**

## Overview
This project implements a **hierarchical menu management system** in C# for console applications.  
The system allows developers to easily create and manage nested menus with selectable items, where each item can either perform an action or lead to a submenu.  

Two different implementations are provided:
1. **Interface-based implementation** (`Ex04.Menus.Interfaces`)
2. **Delegates-based implementation** (`Ex04.Menus.Events`)

A **test application** (`Ex04.Menus.Test`) demonstrates the use of both approaches.

---

## Objectives
- Practice **object-oriented design** and **polymorphism**
- Implement menu systems using **interfaces**
- Implement menu systems using **delegates** (`Action<T>`)
- Work with **collections**
- Manage **multi-project solutions** in C#

---

## Project Structure
```
Solution
│
├── Ex04.Menus.Interfaces   # Interface-based implementation
├── Ex04.Menus.Events       # Delegates-based implementation
└── Ex04.Menus.Test         # Console app demonstrating both
```

---

## Main Components

### **MainMenu**
- Represents the root menu and manages menu display, navigation, and user input.

### **MenuItem**
- Represents a single menu option.
- Can either:
  - Execute an **action** (leaf node)
  - Open a **submenu** containing additional `MenuItem` objects.

### **Interfaces Implementation**
- Defines an `IMenuItem` interface to enforce required behaviors.
- The `MainMenu` holds and interacts with objects that implement this interface.

### **Delegates Implementation**
- Uses `Action` delegates to bind functions directly to menu items.

---

## Example Menus
**Menu 1 – Letters and Version**  
- *Show Version* – Displays: `App Version: 25.2.4.4480`
- *Count Lowercase Letters* – Prompts for a sentence and counts lowercase letters.

**Menu 2 – Show Current Date/Time**  
- *Show Current Date* – Displays today’s date.
- *Show Current Time* – Displays current time.

---

## Sample Output
```
** Delegates Main Menu **
------------------------
1. Letters and Version
2. Show Current Date/Time
0. Exit
Please enter your choice (1-2 or 0 to exit):

>> 1

** Letters and Version **
-------------------------
1. Show Version
2. Count Lowercase Letters
0. Back
```

---

## How to Run
1. Open the solution in Visual Studio.
2. Set `Ex04.Menus.Test` as the startup project.
3. Build the solution (`Ctrl+Shift+B`).
4. Run the program (`F5` or `Ctrl+F5`).
5. Navigate through the menus and test both implementations.
