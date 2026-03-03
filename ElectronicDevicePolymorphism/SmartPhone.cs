using System;

/*
 * Derived Class: SmartPhone
 * 
 * Inherits from ElectronicDevice and overrides its methods.
 */

namespace ElectronicDevicePolymorphism
{
    public class SmartPhone : ElectronicDevice
    {
        public override string TurnOn()
        {
            return "Turning on the smart phone";
        }

        public override string TurnOff()
        {
            return "Turning off the smart phone";
        }
    }
}