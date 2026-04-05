using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
    public Elevator[] elevators;

    public void RequestElevator(int floor)
    {
        Elevator bestElevator = null;
        float bestDistance = Mathf.Infinity;

        foreach (var elevator in elevators)
        {
            float distance = Mathf.Abs(elevator.currentFloor - floor);

            if (!elevator.IsMoving() && distance < bestDistance)
            {
                bestDistance = distance;
                bestElevator = elevator;
            }
        }

        if (bestElevator == null)
        {
            int minQueue = int.MaxValue;

            foreach (var elevator in elevators)
            {
                if (elevator.GetQueueCount() < minQueue)
                {
                    minQueue = elevator.GetQueueCount();
                    bestElevator = elevator;
                }
            }
        }

        bestElevator.AddRequest(floor);
    }
}