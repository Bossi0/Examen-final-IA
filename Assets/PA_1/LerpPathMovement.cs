using UnityEngine;
using System.Collections.Generic;

public class LerpPathMovement : MonoBehaviour
{
    [SerializeField] private List<Vector3> waypoints = new List<Vector3>();
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool isPingPong = false;
    [SerializeField] private float waitTimeMin = 2f;
    [SerializeField] private float waitTimeMax = 5f;

    private float progress = 0;
    
    private int currentSegment = 0;
    private bool isMovingForward = true;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    private float segmentLength = 0f;
    private bool isReturningToStart = false;

    private Animator animator;
    private void Start()
    {
        animator = GetComponent<Animator>();

        if (animator == null ) enabled = false;

        if (waypoints.Count < 2)
        {
            waypoints.Add(transform.position);
            waypoints.Add(transform.position + Vector3.right * 5f);
        }
        if (waypoints.Count >= 2) CalculateSegmentLength();

        SetIsWalking(false);
    }

    private void Update()
    {
        if (waypoints.Count < 2 || animator == null) return;

        if (isWaiting)
        {
            SetIsWalking(false);
            waitTimer -= Time.deltaTime;
            Debug.Log($"Esperando... Tiempo restante: {waitTimer:F2} segundos");
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                Debug.Log("Espera terminada.");
                if (currentSegment == waypoints.Count - 2 && isMovingForward && progress >= 1f && !isReturningToStart)
                {
                    waypoints.Add(waypoints[0]); 
                    CalculateSegmentLength();
                    isReturningToStart = true;
                    currentSegment++; 
                    progress = 0f;
                    SetIsWalking(true);
                }
                else if (isReturningToStart && progress >= 1f)
                {
                    waypoints.RemoveAt(waypoints.Count - 1); 
                    isReturningToStart = false;
                    currentSegment = 0;
                    progress = 0f;
                    CalculateSegmentLength();
                    SetIsWalking(true);
                }
                else if (isPingPong && currentSegment == 0 && !isMovingForward && progress <= 0f)
                {
                    currentSegment = 1;
                    progress = 0f;
                    CalculateSegmentLength();
                    SetIsWalking(true);
                }
                else if (isPingPong && !isMovingForward && currentSegment > 0)
                {
                    currentSegment--;
                    progress = 1f;
                    CalculateSegmentLength();
                    SetIsWalking(true);
                }
                else if (isMovingForward && currentSegment < waypoints.Count - 2)
                {
                    currentSegment++;
                    progress = 0f;
                    CalculateSegmentLength();
                    SetIsWalking(true);
                }
            }
            return;
        }

        SetIsWalking(true);


        progress += (isMovingForward ? 1 : -1) * Time.deltaTime * speed / segmentLength;
        progress = Mathf.Clamp01(progress);

        transform.position = Vector3.Lerp(waypoints[currentSegment], waypoints[currentSegment + 1], progress);

        if (progress >= 1f && isMovingForward)
        {
            if (currentSegment < waypoints.Count - 2 && !isReturningToStart)
            {
                isWaiting = true;
                waitTimer = Random.Range(waitTimeMin, waitTimeMax);
            }
            else if (currentSegment == waypoints.Count - 2 && !isReturningToStart)
            {
                isWaiting = true;
                waitTimer = Random.Range(waitTimeMin, waitTimeMax);
            }
            else if (isReturningToStart && currentSegment == waypoints.Count - 1)
            {
                isWaiting = true;
                waitTimer = Random.Range(waitTimeMin, waitTimeMax); 
            }
            else if (!isPingPong && !isReturningToStart && currentSegment == waypoints.Count - 2)
            {
                isWaiting = true;
                waitTimer = Random.Range(waitTimeMin, waitTimeMax);
            }
            else if (isPingPong && currentSegment == waypoints.Count - 2 && !isReturningToStart)
            {
                isWaiting = true;
                waitTimer = Random.Range(waitTimeMin, waitTimeMax);
            }
        }
        else if (progress <= 0f && !isMovingForward && isPingPong)
        {
            if (currentSegment > 1)
            {
                isWaiting = true;
                waitTimer = Random.Range(waitTimeMin, waitTimeMax);
            }
            else
            {
                isMovingForward = true;
                isWaiting = true;
                waitTimer = Random.Range(waitTimeMin, waitTimeMax);
                currentSegment++;
                progress = 0f;
                CalculateSegmentLength();
            }
        }
    }

    private void CalculateSegmentLength()
    {
        if (waypoints.Count >= currentSegment + 2)
        {
            segmentLength = Vector3.Distance(waypoints[currentSegment], waypoints[currentSegment + 1]);
        }
        else if (waypoints.Count == currentSegment + 1 && isReturningToStart)
        {
            segmentLength = Vector3.Distance(waypoints[currentSegment], waypoints[0]);
        }
        else
        {
            segmentLength = 1f;
            Debug.LogError("Error: No hay suficientes waypoints para calcular segmentLength.");
        }
    }

    private void SetIsWalking(bool isWalking)
    {
        if (animator != null) animator.SetBool("IsWalking", isWalking);
    }

    private void OnDrawGizmos()
    {
        if (waypoints.Count == 0) return;
        Gizmos.color = Color.red;
        for (int i = 0; i < waypoints.Count - (isReturningToStart ? 1 : 0); i++)
        {
            Gizmos.DrawSphere(waypoints[i], 0.2f);
            if (i < waypoints.Count - 1 - (isReturningToStart ? 1 : 0))
            {
                Gizmos.DrawLine(waypoints[i], waypoints[i + 1]);
            }
        }
        if (waypoints.Count > 1 && !isReturningToStart)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(waypoints[waypoints.Count - 1], waypoints[0]);
        }
        else if (isReturningToStart && waypoints.Count > 1)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(waypoints[waypoints.Count - 2], waypoints[waypoints.Count - 1]);
        }
    }
}
