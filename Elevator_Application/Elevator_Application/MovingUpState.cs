using System;

namespace Elevator_Application
{
    // concrete class (Moving Up)
    public class MovingUpState : IElevatorState
    {
        public void Handle(ElevatorContext context)
        {
            context.Database.LogEvent("Movement", "Elevator moving up", context.CurrentFloor, "MovingUp");
        }

        public string GetName()
        {
            return "MovingUp";
        }
    }
}


