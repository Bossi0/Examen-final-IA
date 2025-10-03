using UnityEngine;
using IA.SteeringBehaviours;

public class Wanderer : MonoBehaviour, IAgent
{
    public float MaxSpeed { get; set; }
    public float MaxForce { get; set; }
    public Vector3 position { get; set; }
    public Vector3 velocity { get; set; }

    private Vector3 wanderTarget = Vector3.zero;

    [SerializeField] private float wanderRadius = 2f;
    [SerializeField] private float wanderDistance = 2f;
    [SerializeField] private float jitter = 0.1f;
    [SerializeField] private float _maxSpeed = 3f;
    [SerializeField] private float _maxForce = 5f;
    void Start()
    {
        position = transform.position;
        MaxSpeed = _maxSpeed;
        MaxForce = _maxForce;
    }

    
    void Update()
    {
        velocity += SteeringBehaviours.Wander(this, ref wanderTarget, wanderRadius, wanderDistance, jitter);
        position = transform.position;
        transform.position += velocity * Time.deltaTime;
    }
    private void OnDrawGizmos()
    {
        if (velocity == Vector3.zero) return;

        Vector3 forward = velocity.normalized;
        Vector3 wanderCircleCenter = position + forward * wanderDistance;
        Vector3 actualWanderTarget = wanderCircleCenter + wanderTarget;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(position, actualWanderTarget);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(wanderCircleCenter, wanderRadius);

        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(actualWanderTarget, 0.1f);
    }
}
