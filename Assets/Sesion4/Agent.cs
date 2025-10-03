using UnityEngine;
using IA.SteeringBehaviours;

public class Agent : MonoBehaviour, IAgent
{
    public float MaxSpeed { get; set; }
    public float MaxForce { get; set; }
    public Vector3 position { get; set; }
    public Vector3 velocity { get; set; }

    public Target target;
    void Start()
    {
        target = GameObject.Find("Target").GetComponent<Target>();
        position = transform.position;
        MaxSpeed = 5f;
        MaxForce = 10f;
    }

    void Update()
    {
        velocity += SteeringBehaviours.Seek(this, target);
        position = transform.position;
        transform.position += velocity * Time.deltaTime;
    }
}
