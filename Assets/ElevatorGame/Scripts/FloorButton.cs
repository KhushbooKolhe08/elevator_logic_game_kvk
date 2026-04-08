using UnityEngine;

public class FloorButton : MonoBehaviour
{
    // Which floor this button represents
    public int floorNumber;

    // Reference to manager
    public ElevatorManager manager;

    // Called when button is clicked
    public void OnButtonPress()
    {
        // Forward request to manager
        manager.RequestElevator(floorNumber);
    }
}