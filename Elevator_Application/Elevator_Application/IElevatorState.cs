using System;

namespace Elevator_Application
{
    // interface (state)
    public interface IElevatorState
    {
        void Handle(ElevatorContext context);
        string GetName();
    }
}


