using UnityEngine;
using IA.SteeringBehaviours;
public class ContainedBoid : MonoBehaviour, IAgent
{
    public float MaxSpeed { get; set; }
    public float MaxForce { get; set; }
    public Vector3 position { get; set; }
    public Vector3 velocity { get; set; }



    private ContainedFlockManager manager;
    private float minSpeed;
    private float cohesionWeight;
    private float separationWeight;
    private float alignmentWeight;
    private int pathDirection = 1;
    private int currentPathNode = 0;
    private void Start()
    {
        manager = FindAnyObjectByType<ContainedFlockManager>();
        position = transform.position;
        MaxForce = manager.maxForce;
        MaxSpeed = manager.maxSpeed;
        cohesionWeight = manager.cohesionWeight;
        separationWeight = manager.separationWeight;
        alignmentWeight = manager.alignmentWeight;
    }

    private void Update()
    {
        Vector3 cohesion = SteeringBehaviours.Cohesion(this, manager.ContainedBoids, manager.neighbourRadius) * cohesionWeight;
        Vector3 separation = SteeringBehaviours.Separation(this, manager.ContainedBoids, manager.separationRadius) * separationWeight;
        Vector3 alignment = SteeringBehaviours.Alignment(this, manager.ContainedBoids, manager.neighbourRadius) * alignmentWeight;
        //Vector3 containment = SteeringBehaviours.SphereContainment(this, manager.gameObject.transform.position, manager.containmentRadius, manager.containmentThreshold);

        Vector3 pathFollow = Vector3.zero;
        if(manager.pathCreator)
        {
            pathFollow = SteeringBehaviours.FollowPath(this, manager.pathCreator.PathNodes, ref currentPathNode, ref pathDirection, manager.pathCreator.NodeRadius, manager.pathFollowWeight);
        }

        if (manager.enableWrapping && !manager.useContainment)
        {
            Vector3 wrappedPos = manager.GetWrappedPosition(position);

            if (wrappedPos != position) position = wrappedPos;
        }

        Vector3 acceleration = separation + alignment + cohesion + pathFollow;

        /*if(containment != Vector3.zero)       
        {
            acceleration = containment * 2f + acceleration * 0.2f;
        }*/

        velocity += acceleration * Time.deltaTime;
        velocity = Vector3.ClampMagnitude(velocity, MaxSpeed);
        position += velocity * Time.deltaTime;

        if (velocity.sqrMagnitude > 0.01f)
        {
            transform.forward = velocity.normalized;
        }
        transform.position = position;
    }


}
