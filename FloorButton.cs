using UnityEngine;

public class FloorButton : MonoBehaviour
{
    public int floorNumber;
    public ElevatorManager manager;

    public void OnButtonPress()
    {
        manager.RequestElevator(floorNumber);
    }
}