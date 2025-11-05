using System;

namespace Elevator_Application
{
    // model class for elevator events
    public class ElevatorEvent
    {
        public int Id { get; set; }
        public string EventType { get; set; }  // "ButtonPress", "StateChange", "DoorAction", "Movement"
        public string Description { get; set; }
        public int Floor { get; set; }
        public string State { get; set; }  // "Idle", "MovingUp", "MovingDown", "DoorOpen", etc.
        public DateTime Timestamp { get; set; }
    }
}

