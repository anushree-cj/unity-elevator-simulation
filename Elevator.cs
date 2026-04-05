using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Elevator : MonoBehaviour
{
    public int currentFloor = 0;
    public float speed = 2f;
    public float floorHeight = 3f;

    private Queue<int> requests = new Queue<int>();
    private bool isMoving = false;

    void Update()
    {
        if (!isMoving && requests.Count > 0)
        {
            int targetFloor = requests.Dequeue();
            StartCoroutine(MoveToFloor(targetFloor));
        }
    }

    public void AddRequest(int floor)
    {
        if (!requests.Contains(floor))
        {
            requests.Enqueue(floor);
        }
    }

    IEnumerator MoveToFloor(int floor)
    {
        isMoving = true;

        Vector3 targetPos = new Vector3(
            transform.position.x,
            floor * floorHeight,
            transform.position.z
        );

        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                speed * Time.deltaTime
            );

            yield return null;
        }

        currentFloor = floor;
        isMoving = false;
    }

    public bool IsMoving()
    {
        return isMoving;
    }

    public int GetQueueCount()
    {
        return requests.Count;
    }
}