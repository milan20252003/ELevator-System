using System;

namespace Elevator_Application
{
    // concrete class (Moving Down)
    public class MovingDownState : IElevatorState
    {
        public void Handle(ElevatorContext context)
        {
            context.Database.LogEvent("Movement", "Elevator moving down", context.CurrentFloor, "MovingDown");
        }

        public string GetName()
        {
            return "MovingDown";
        }
    }
}


