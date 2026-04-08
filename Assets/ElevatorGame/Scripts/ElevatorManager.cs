using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
    // List of all elevators in scene
    public Elevator[] elevators;

    // Called when a floor button is pressed
    public void RequestElevator(int floor)
    {
        //Check if any elevator is already handling this request
        foreach (var elevator in elevators)
        {
            if (elevator.IsHandlingRequest(floor))
            {
                // Someone is already going there, ignore request
                return;
            }
        }

        //Find best elevator
        Elevator bestElevator = null;
        float minDistance = float.MaxValue;

        foreach (var elevator in elevators)
        {
            float distance = Mathf.Abs(elevator.currentFloor - floor);

            if (elevator.IsIdle() && distance < minDistance)
            {
                minDistance = distance;
                bestElevator = elevator;
            }
        }

        if (bestElevator == null)
        {
            foreach (var elevator in elevators)
            {
                float distance = Mathf.Abs(elevator.currentFloor - floor);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    bestElevator = elevator;
                }
            }
        }

        if (bestElevator != null)
        {
            bestElevator.AddRequest(floor);
        }
    }
}