using UnityEngine;

namespace IA.SteeringBehaviours
{
    public interface IAgent 
    {
        float MaxSpeed { get; set; }
        float MaxForce { get; set; }
        Vector3 position { get; set; }
        Vector3 velocity { get; set; }
    }
}
