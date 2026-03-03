# C# Polymorphism Assignment

## Overview

This project demonstrates Object-Oriented Programming (OOP) principles in C#, specifically **Polymorphism**.

The program uses:

- A base class (`ElectronicDevice`)
- Derived classes (`TV`, `Radio`, `SmartPhone`)
- Virtual methods
- Method overriding
- Base class references to derived class objects
- An array to store multiple device types

---

## Concepts Demonstrated

### 1. Inheritance
All device classes inherit from the `ElectronicDevice` base class.

### 2. Virtual Methods
The base class defines `TurnOn()` and `TurnOff()` as virtual methods.

### 3. Method Overriding
Each derived class overrides these methods to provide device-specific behavior.

### 4. Runtime Polymorphism
An array of `ElectronicDevice` references stores different derived objects.
When calling methods, the correct overridden version runs at runtime.

---

## How to Run

1. Open the project in Visual Studio or VS Code.
2. Build the solution.
3. Run the program.
4. Observe the console output.

---

## Expected Output


Turning on the TV
Turning off the TV

Turning on the Radio
Turning off the Radio

Turning on the smart phone
Turning off the smart phone


---
### GitHub- github.com/valientjuno/ElectronicDevicePolymorphism

## Author
Jesse Doake
