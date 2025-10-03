using UnityEngine;
using IA.SteeringBehaviours;

public class ContainedFlockManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject boidPrefab;
    [SerializeField] private int flockSize = 100;
    [SerializeField] private Vector3 spawnArea = new Vector3(5, 5, 5);

    [Space(20)]
    [Header("Flock Settings")]
    public float maxSpeed = 5f;
    public float maxForce = 2f;
    public float neighbourRadius = 3f;
    public float separationRadius = 1f;

    [Header("Behaviour Weights")]
    public float cohesionWeight = 0.7f;
    public float alignmentWeight = 0.5f;
    public float separationWeight = 1.5f;

    [Header("Containment Settings")]
    public bool useContainment;
    public float containmentRadius = 20f;
    public float containmentThreshold = 5f;

    [Header("Path Follow Settings")]
    public PathCreator pathCreator;
    public float pathFollowWeight = 3f;

    [Space(20)]
    [Header("Screen Wrapping")]
    public bool enableWrapping = true;
    [SerializeField] private Vector3 wrapBounds = new Vector3(10f, 10f, 10f);

    public IAgent[] ContainedBoids { get; private set; }
    private void Start()
    {
        ContainedBoids = new IAgent[flockSize];
        for (int i = 0; i < flockSize; i++)
        {
            Vector3 spawnPos = transform.position + new Vector3(
                Random.Range(-spawnArea.x, spawnArea.x),
                Random.Range(-spawnArea.z, spawnArea.z),
                Random.Range(-spawnArea.z, spawnArea.z));
            GameObject boid = Instantiate(boidPrefab, spawnPos, Quaternion.identity);
            ContainedBoids[i] = boid.GetComponent<ContainedBoid>();
        }
    }
    public Vector3 GetWrappedPosition(Vector3 position)
    {
        if (!enableWrapping) return position;

        Vector3 wrapped = position;

        if (position.x > wrapBounds.x) wrapped.x = -wrapBounds.x;
        else if (position.x < -wrapBounds.x) wrapped.x = wrapBounds.x;

        if (position.y > wrapBounds.y) wrapped.y = -wrapBounds.y;
        else if (position.y < -wrapBounds.y) wrapped.y = wrapBounds.y;

        if (position.z > wrapBounds.z) wrapped.z = -wrapBounds.z;
        else if (position.z < -wrapBounds.z) wrapped.z = wrapBounds.z;

        return wrapped;
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, spawnArea * 2);
        if (enableWrapping)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireCube(Vector3.zero, wrapBounds * 2f);
        }

        if (useContainment)
        {
            Gizmos.color = new Color(0, 1, 1, 0.1f);
            Gizmos.DrawSphere(Vector3.zero, containmentRadius);
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(Vector3.zero, containmentRadius - containmentThreshold);
        }
    }
}
