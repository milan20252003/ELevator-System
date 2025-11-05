using System;

namespace Elevator_Application
{
    // context
    public class ElevatorContext
    {
        public IElevatorState CurrentState { get; private set; }
        public DatabaseHelper Database { get; private set; }
        public int CurrentFloor { get; set; }

        public ElevatorContext(DatabaseHelper db)
        {
            Database = db;
            CurrentFloor = 1;
            // default state is idle
            CurrentState = new IdleState();
            Database.LogEvent("StateChange", "Elevator initialized", CurrentFloor, "Idle");
        }

        public void SetState(IElevatorState state)
        {
            string oldState = CurrentState.GetName();
            CurrentState = state;
            string newState = state.GetName();
            Database.LogEvent("StateChange", $"State changed from {oldState} to {newState}", CurrentFloor, newState);
        }

        public void Request()
        {
            // delegate behavior to the current state
            CurrentState.Handle(this);
        }
    }
}


