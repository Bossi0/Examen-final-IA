using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LerpPathMovimiento : MonoBehaviour
{
    [SerializeField] private List<Vector3> waypoints = new List<Vector3>();
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool isPingPong = false;

    private float progress = 0f;
    private int currentSegment = 0;
    private bool isMovingForward = false;
    private bool hasReachedTheEnd = false;

    private void Start()
    {
        if (waypoints.Count < 2)
        {
            waypoints.Add(transform.position);
            waypoints.Add(transform.position + Vector3.right * 5);
        }
    }


    private void Update()
    {
        float segmentLength = Vector3.Distance(waypoints[currentSegment], waypoints[currentSegment + 1]);
        progress += (isMovingForward ? 1 : -1) * Time.deltaTime * speed / segmentLength;

        if (isMovingForward && progress >= 1f)
        {
            if (currentSegment < waypoints.Count - 2)
            {
                currentSegment++;
                progress = 0f;
            }
            else
            {
                if (isPingPong)
                {
                    isMovingForward = false;
                    progress = 1f;
                }
                else
                {
                    transform.position = waypoints[waypoints.Count - 1];
                    hasReachedTheEnd |= true;
                    return;
                }
            }
        }
        else if ( !isMovingForward && progress <= 0)
        {
            if (currentSegment > 0)
            {
                currentSegment--;
                progress = 1f;
            }
            else
            {
                isMovingForward = true;
                progress = 0f;
            }
        }
        transform.position = Vector3.Lerp(waypoints[currentSegment], waypoints[currentSegment + 1], progress);
    }

    private void OnDrawGizmos()
    {
        if (waypoints.Count == 0) return;
        Gizmos.color = Color.red;
        for (int i = 0; i < waypoints.Count; i++)
        {
            Gizmos.DrawSphere(waypoints[i], 0.2f);
            if (i < waypoints.Count -1)
            {
                Gizmos.DrawLine(waypoints[i], waypoints[i + 1]);
            }
        }
    }
}
