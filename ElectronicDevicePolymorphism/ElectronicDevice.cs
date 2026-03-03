using System;

/*
 * Base Class: ElectronicDevice
 * 
 * This class defines common behavior for all electronic devices.
 * The methods are marked as virtual so derived classes can override them.
 */

namespace ElectronicDevicePolymorphism
{
    public class ElectronicDevice
    {
        // Virtual method allows derived classes to provide specific behavior
        public virtual string TurnOn()
        {
            return "Turning on the electronic device.";
        }

        // Virtual method allows derived classes to provide specific behavior
        public virtual string TurnOff()
        {
            return "Turning off the electronic device.";
        }
    }
}