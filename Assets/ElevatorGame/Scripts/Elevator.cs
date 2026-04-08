using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Elevator : MonoBehaviour
{
    // Current floor where elevator is
    public int currentFloor = 0;

    // Speed of movement
    public float speed = 2f;

    // Reference points for each floor
    public Transform[] floorPoints;

    // UI text to display current floor
    public TextMeshProUGUI floorText;

    // Queue to handle multiple requests
    // Using Queue because FIFO makes sense for elevator stops
    private Queue<int> requestQueue = new Queue<int>();

    private Animator animator;

    private Vector3 targetPosition;
    private bool isMoving = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (isMoving)
        {
            // Move smoothly towards target floor
            transform.position = Vector3.MoveTowards(transform.position,targetPosition,speed * Time.deltaTime);

            // Check if reached destination
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                isMoving = false;

                // Update current floor based on closest point
                currentFloor = GetClosestFloor();

                // Update UI text
                UpdateDisplay();

                //OPEN DOOR when elevator reaches floor
                animator.SetBool("isOpen", true);

                // Wait before closing
                Invoke(nameof(CloseDoor), 1.5f);

                // Remove completed request
                //requestQueue.Dequeue();
            }
        }
        else if (requestQueue.Count > 0)
        {
            // If not moving, take next request from queue
            MoveToFloor(requestQueue.Peek());
        }
    }

    // Add new floor request
    public void AddRequest(int floor)
    {
        // Avoid duplicate requests
        if (!requestQueue.Contains(floor))
        {
            requestQueue.Enqueue(floor);
        }
    }

    // Start movement towards a floor
    void MoveToFloor(int floor)
    {
        Vector3 floorPos = floorPoints[floor].position;

        // Keep current X, only change Y
        targetPosition = new Vector3(transform.position.x, floorPos.y, transform.position.z);
        isMoving = true;
    }

    // Check if this elevator is already going to this floor

    public bool IsHandlingRequest(int floor)
    {
        // If it's already in queue → it's being handled
        if (requestQueue.Contains(floor))
            return true;

        // If it's currently moving to that floor
        if (isMoving)
        {
            float targetY = floorPoints[floor].position.y;

            // Compare target position
            if (Mathf.Abs(targetPosition.y - targetY) < 0.01f)
                return true;
        }

        // If already at floor and idle
        if (!isMoving && currentFloor == floor)
            return true;

        return false;
    }

    // Find closest floor based on position
    int GetClosestFloor()
    {
        float minDist = float.MaxValue;
        int closest = currentFloor;

        for (int i = 0; i < floorPoints.Length; i++)
        {
            float dist = Vector3.Distance(transform.position, floorPoints[i].position);

            if (dist < minDist)
            {
                minDist = dist;
                closest = i;
            }
        }

        return closest;
    }

    // Update the floor display text
    void UpdateDisplay()
    {
        if (floorText != null)
        {
            floorText.text = currentFloor.ToString();
        }
    }

    void CloseDoor()
    {
        // CLOSE DOOR
        animator.SetBool("isOpen", false);

        if (requestQueue.Count > 0)
        {
            requestQueue.Dequeue();
        }
    }
    
    // Check if elevator is idle (this will be used by manager)
    public bool IsIdle()
    {
        return requestQueue.Count == 0 && !isMoving;
    }

}