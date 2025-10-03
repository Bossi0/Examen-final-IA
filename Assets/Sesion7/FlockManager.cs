using UnityEngine;
using IA.SteeringBehaviours;

public class FlockManager : MonoBehaviour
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

    [Space(20)]
    [Header("Screen Wrapping")]
    public bool enableWrapping = true;
    [SerializeField] private Vector3 wrapBounds = new Vector3(10f, 10f, 10f);

    public IAgent[] Boids { get; private set; }
    private void Start()
    {
        Boids = new IAgent[flockSize];
        for (int i = 0; i < flockSize; i++)
        {
            Vector3 spawnPos = transform.position + new Vector3(
                Random.Range(-spawnArea.x, spawnArea.x),
                Random.Range(-spawnArea.z, spawnArea.z),
                Random.Range(-spawnArea.z, spawnArea.z));
            GameObject boid = Instantiate(boidPrefab, spawnPos, Quaternion.identity);
            Boids[i] = boid.GetComponent<Boid>();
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
    }
}
