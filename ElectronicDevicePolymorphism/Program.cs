using System;

/*
 * C# Object Oriented Programming - Polymorphism Demonstration
 * 
 * This program demonstrates:
 * - Inheritance
 * - Method overriding
 * - Virtual and override keywords
 * - Runtime polymorphism
 * - Base class references to derived class objects
 */

namespace ElectronicDevicePolymorphism
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create an array of ElectronicDevice references.
            // Each element stores a different derived class object.
            ElectronicDevice[] devices = new ElectronicDevice[]
            {
                new TV(),
                new Radio(),
                new SmartPhone()
            };

            // Loop through each device in the array
            foreach (ElectronicDevice device in devices)
            {
                // Polymorphism in action:
                // The correct overridden method executes at runtime.
                Console.WriteLine(device.TurnOn());
                Console.WriteLine(device.TurnOff());
                Console.WriteLine(); // Improves readability of output
            }
        }
    }
}