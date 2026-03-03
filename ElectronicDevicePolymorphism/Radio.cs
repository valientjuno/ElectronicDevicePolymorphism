using System;

/*
 * Derived Class: Radio
 * 
 * Inherits from ElectronicDevice and overrides its methods.
 */

namespace ElectronicDevicePolymorphism
{
    public class Radio : ElectronicDevice
    {
        public override string TurnOn()
        {
            return "Turning on the Radio";
        }

        public override string TurnOff()
        {
            return "Turning off the Radio";
        }
    }
}