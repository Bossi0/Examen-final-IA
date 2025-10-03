using UnityEngine;

public class ArrivePA : MonoBehaviour
{
    [SerializeField] private Transform target; 
    [SerializeField] private float speed = 5f; 
    [SerializeField] private float slowingRadius = 3f; 
    [SerializeField] private float stoppingDistance = 0.5f; 
    [SerializeField] private float acceleration = 10f; 

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (target == null || rb == null) return;

        Vector3 targetPosition = target.position;
        Vector3 currentPosition = transform.position;
        Vector3 directionToTarget = targetPosition - currentPosition;
        float distanceToTarget = directionToTarget.magnitude;

        Vector3 desiredVelocity;

        if (distanceToTarget < slowingRadius && distanceToTarget > stoppingDistance)
        {
            desiredVelocity = directionToTarget.normalized * speed * (distanceToTarget / slowingRadius);
        }
        else if (distanceToTarget > slowingRadius)
        {
            desiredVelocity = directionToTarget.normalized * speed;
        }
        else
        {
            desiredVelocity = Vector3.zero;
        }

        Vector3 steeringForce = desiredVelocity - rb.velocity;
        steeringForce = Vector3.ClampMagnitude(steeringForce, acceleration * Time.fixedDeltaTime);

        rb.AddForce(steeringForce, ForceMode.VelocityChange);

        if (distanceToTarget <= stoppingDistance && rb.velocity.magnitude < 0.1f)
        {
            rb.velocity = Vector3.zero;
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
