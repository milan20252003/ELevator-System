using System;

namespace Elevator_Application
{
    // client code (simple demo, optional to call)
    public static class ClientCode
    {
        public static void Demo()
        {
            DatabaseHelper database = new DatabaseHelper();
            ElevatorContext context = new ElevatorContext(database);
            Console.WriteLine("Start state: " + context.CurrentState.GetName());

            context.SetState(new MovingUpState());
            context.Request();

            context.SetState(new DoorOpenState());
            context.Request();

            Console.WriteLine("End state: " + context.CurrentState.GetName());
        }
    }
}


