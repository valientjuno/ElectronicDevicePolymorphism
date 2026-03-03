using System;

/*
 * Derived Class: TV
 * 
 * Inherits from ElectronicDevice and overrides its methods.
 */

namespace ElectronicDevicePolymorphism
{
    public class TV : ElectronicDevice
    {
        public override string TurnOn()
        {
            return "Turning on the TV";
        }

        public override string TurnOff()
        {
            return "Turning off the TV";
        }
    }
}