using System;

namespace Elevator_Application
{
    // concrete class (Door Open)
    public class DoorOpenState : IElevatorState
    {
        public void Handle(ElevatorContext context)
        {
            context.Database.LogEvent("DoorAction", "Doors opened", context.CurrentFloor, "DoorOpen");
        }

        public string GetName()
        {
            return "DoorOpen";
        }
    }
}


