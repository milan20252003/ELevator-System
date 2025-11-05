using System;

namespace Elevator_Application
{
    // concrete class (Idle)
    public class IdleState : IElevatorState
    {
        public void Handle(ElevatorContext context)
        {
            // elevator is idle, nothing to do
            context.Database.LogEvent("StateChange", "Elevator is idle", context.CurrentFloor, "Idle");
        }

        public string GetName()
        {
            return "Idle";
        }
    }
}


