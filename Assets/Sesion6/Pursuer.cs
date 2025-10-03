using UnityEngine;
using IA.SteeringBehaviours;

public class Pursuer : MonoBehaviour, IAgent
{
    public float MaxSpeed { get; set; }
    public float MaxForce { get; set; }
    public Vector3 position { get; set; }
    public Vector3 velocity { get; set; }

    public Wanderer target;
    [SerializeField] private float _maxSpeed = 5f;
    [SerializeField] private float _maxForce = 2f;

    void Start()
    {
        target = GameObject.Find("Wanderer").GetComponent<Wanderer>();
        position = transform.position;
        MaxSpeed = _maxSpeed;
        MaxForce = _maxForce;
    }

    void Update()
    {
        velocity += SteeringBehaviours.Pursue(this, target);
        position = transform.position;
        transform.position += velocity * Time.deltaTime;
    }
}
