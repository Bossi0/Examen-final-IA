using UnityEngine;
namespace IA.SteeringBehaviours
{
    public class SteeringBehaviours : MonoBehaviour
    {
        static public Vector3 Seek(IAgent agent, IAgent target)
        {
            Vector3 desired;
            Vector3 steer;
            desired = (target.position - agent.position).normalized * agent.MaxSpeed;
            steer = Vector3.ClampMagnitude(desired - agent.velocity, agent.MaxForce);
            return steer;
        }

        static public Vector3 Flee(IAgent agent, IAgent target)
        {
            Vector3 desired;
            Vector3 steer;
            desired = (agent.position - target.position).normalized * agent.MaxSpeed;
            steer = Vector3.ClampMagnitude(desired - agent.velocity, agent.MaxForce);
            return steer;
        }

        static public Vector3 Arrive(IAgent agent, IAgent target, float arriveRadius)
        {
            Vector3 desired;
            Vector3 steer;
            desired = (target.position - agent.position).normalized * agent.MaxSpeed;

            // Calcular velocidad en funcion a la distancia
            if (Vector3.Distance(agent.position, target.position) < arriveRadius)
            {
                desired *= Vector3.Distance(agent.position, target.position) / arriveRadius;
            }
            steer = Vector3.ClampMagnitude(desired - agent.velocity, agent.MaxForce);
            return steer;
        }

        static public Vector3 Arrive(IAgent agent, Vector3 targetPosition, float arriveRadius)
        {
            Vector3 desired;
            Vector3 steer;

            // La lógica es la misma, pero ahora 'targetPosition' ya es un Vector3
            desired = (targetPosition - agent.position).normalized * agent.MaxSpeed;

            // Calcular velocidad en funcion a la distancia
            if (Vector3.Distance(agent.position, targetPosition) < arriveRadius)
            {
                desired *= Vector3.Distance(agent.position, targetPosition) / arriveRadius;
            }
            steer = Vector3.ClampMagnitude(desired - agent.velocity, agent.MaxForce);
            return steer;
        }

        static public Vector3 Wander(IAgent agent, ref Vector3 wanderTarget, float wanderRadius, float wanderDistance, float jitter)
        {
            wanderTarget += new Vector3(Random.Range(-1f, 1f) * jitter, 0, Random.Range(-1f, 1f) * jitter);

            wanderTarget = wanderTarget.normalized * wanderRadius;
            Vector3 targetInWorld = agent.position + (agent.velocity.normalized * wanderDistance) + wanderTarget;

            Vector3 desired = (targetInWorld - agent.position).normalized * agent.MaxSpeed;
            Vector3 steer = Vector3.ClampMagnitude(desired - agent.velocity, agent.MaxForce);
            return steer;
        }

        static public Vector3 Pursue(IAgent agent, IAgent target)
        {
            // Qué tanto vamos a predecir
            Vector3 toTarget = target.position - agent.position;
            float distance = toTarget.magnitude;

            // Estimar qué tanto nos tomará llegar
            float speed = agent.MaxSpeed;
            float predictionTime = distance / speed;

            // Predecir la posicion futura del target usando la velocidad
            Vector3 futurePosition = target.position + target.velocity * predictionTime;

            Vector3 desired = (futurePosition - agent.position).normalized * agent.MaxSpeed;
            Vector3 steer = Vector3.ClampMagnitude(desired - agent.velocity, agent.MaxForce);
            return steer;
        }

        static public Vector3 Evade(IAgent agent, IAgent pursuer)
        {
            Vector3 toTarget = pursuer.position - agent.position;
            float distance = toTarget.magnitude;

            float speed = agent.MaxSpeed;
            float predictionTime = distance / speed;

            Vector3 futurePosition = pursuer.position + pursuer.velocity * predictionTime;

            Vector3 desired = (agent.position - futurePosition).normalized * agent.MaxSpeed;
            Vector3 steer = Vector3.ClampMagnitude(desired - agent.velocity, agent.MaxForce);
            return steer;
        }

        public static Vector3 Cohesion(IAgent agent, IAgent[] neighbours, float radius)
        {
            Vector3 center = Vector3.zero;
            int count = 0;
            float sqrRadius = radius * radius;
            int neighbourCount = neighbours.Length;
            for (int i = 0; i < neighbourCount; i++)
            {
                IAgent neighbour = neighbours[i];
                Vector3 offset = neighbour.position - agent.position;
                float sqrDistance = offset.sqrMagnitude;
                if (sqrDistance < sqrRadius && sqrDistance > 0.0001f)
                {
                    center += neighbour.position;
                    count++;
                }
            }
            if (count == 0) return Vector3.zero;
            center /= count; // calculando el centro de la masa

            return Seek(agent, new SimpleAgent(center));
        }

        public static Vector3 Separation(IAgent agent, IAgent[] neighbours, float separationRadius)
        {
            Vector3 steer = Vector3.zero;
            int count = 0;
            float sqrRadius = separationRadius * separationRadius;
            int neighbourCount = neighbours.Length;
            for (int i = 0; i < neighbourCount; i++)
            {
                IAgent neighbour = neighbours[i];
                Vector3 offset = agent.position - neighbour.position;
                float sqrDistance = offset.sqrMagnitude;
                if (sqrDistance < sqrRadius && sqrDistance > 0.0001f)
                {
                    float distance = Mathf.Sqrt(sqrDistance);
                    Vector3 diff = offset / distance;
                    steer += diff / Mathf.Max(distance, 0.0001f);
                    count++;
                }
            }

            if (count > 0)
            {
                steer = steer.normalized * agent.MaxSpeed;
            }
            return steer;
        }

        public static Vector3 Alignment(IAgent agent, IAgent[] neighbours, float radius)
        {
            Vector3 avgVelocity = Vector3.zero;
            int count = 0;
            float sqrRadius = radius * radius;
            int neighbourCount = neighbours.Length;
            for (int i = 0; i < neighbourCount; i++)
            {
                IAgent neighbour = neighbours[i];
                float sqrDistance = (agent.position - neighbour.position).sqrMagnitude;
                if (sqrDistance < sqrRadius && sqrDistance > 0.0001f)
                {
                    avgVelocity += neighbour.velocity;
                    count++;
                }
            }
            if (count == 0) return Vector3.zero;

            avgVelocity /= count; //calculando la velocidad promedio de las vecinos locales
            return avgVelocity.normalized * agent.MaxSpeed - agent.velocity;
        }

        public static Vector3 SphereContainment(IAgent agent, Vector3 circleCenter, float containmentRadius, float threshold)
        {
            float distanceToEdge = Vector3.Distance(agent.position, circleCenter) - containmentRadius;
            if (distanceToEdge > -threshold)
            {
                float pullStrength = Mathf.Clamp01((distanceToEdge + threshold) / threshold);
                Vector3 desired = (circleCenter - agent.position).normalized * agent.MaxSpeed;
                return Vector3.ClampMagnitude(desired * pullStrength, agent.MaxForce);
            }
            return Vector3.zero;
        }

        public static Vector3 FollowPath(IAgent agent, Transform[] pathNodes, ref int currentNode, ref int pathDirection, float nodeRadius, float pathFollowWeight)
        {
            if (pathNodes == null || pathNodes.Length == 0) return Vector3.zero;

            currentNode = Mathf.Clamp(currentNode, 0, pathNodes.Length);
            Transform targetNode = pathNodes[currentNode];
            if(!targetNode) return Vector3.zero;

            Vector3 target = targetNode.position;
            if (Vector3.Distance(agent.position, target) <= nodeRadius)
            {
                currentNode += pathDirection;
                if(currentNode < pathNodes.Length || currentNode < 0)
                {
                    pathDirection *= -1;
                    currentNode += pathDirection;
                }
            }
            return Seek(agent, new SimpleAgent(target)) * pathFollowWeight;
        } 
        private class SimpleAgent : IAgent
        {
            public float MaxSpeed { get; set; }
            public float MaxForce { get; set; }
            public Vector3 position { get; set; }
            public Vector3 velocity { get; set; }

            public SimpleAgent(Vector3 pos)
            {
                position = pos;
                velocity = Vector3.zero;
                MaxSpeed = 0;
                MaxForce = 0;
            }
        }
    }
}
