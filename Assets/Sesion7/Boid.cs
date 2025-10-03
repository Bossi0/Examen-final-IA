using UnityEngine;
using IA.SteeringBehaviours;
public class Boid : MonoBehaviour, IAgent
{
    public float MaxSpeed { get; set; }
    public float MaxForce { get; set; }
    public Vector3 position { get; set; }
    public Vector3 velocity { get; set; }



    private FlockManager manager;
    private float minSpeed;
    private float cohesionWeight;
    private float separationWeight;
    private float alignmentWeight;
    private void Start()
    {
        manager = FindAnyObjectByType<FlockManager>();
        position = transform.position;
        MaxForce = manager.maxForce;
        MaxSpeed = manager.maxSpeed;
        cohesionWeight = manager.cohesionWeight;
        separationWeight = manager.separationWeight;
        alignmentWeight = manager.alignmentWeight;
    }

    private void Update()
    {
        Vector3 cohesion = SteeringBehaviours.Cohesion(this, manager.Boids, manager.neighbourRadius) * cohesionWeight;
        Vector3 separation = SteeringBehaviours.Separation(this, manager.Boids, manager.separationRadius) * separationWeight;
        Vector3 alignment = SteeringBehaviours.Alignment(this, manager.Boids, manager.neighbourRadius) * alignmentWeight;


        if (manager.enableWrapping)
        {
            Vector3 wrappedPos = manager.GetWrappedPosition(position);
            if (wrappedPos != position)
            {
                position = wrappedPos;
            }
        }
        velocity += (separation + alignment + cohesion) * Time.deltaTime;
        position += velocity * Time.deltaTime;
        transform.forward = velocity.normalized;
        transform.position = position;
    }


}
