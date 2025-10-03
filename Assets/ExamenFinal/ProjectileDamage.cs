using JetBrains.Annotations;
using UnityEngine;

public class ProjectileDamage : MonoBehaviour
{
    public float projectileSpeed = 15f;    
    [SerializeField] private float projectileDamage = 20f;
    [SerializeField] private float lifetime = 4f;    

    private Vector3 moveDirection;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) Debug.LogError("ProjectileDamage requiere un rigidbody.", this);
    }
    void Start()
    {
        // El proyectil se autodestruira despues de un tiempo para que no se acumule
        Destroy(gameObject, lifetime);
    }


    void Update()
    {
        // Mueve el proyectil cambiando su posicion
        transform.position += moveDirection * projectileSpeed * Time.deltaTime;

        // Deteccion de colision manual
        if (moveDirection != Vector3.zero)
        {
            transform.forward = moveDirection;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Verifica si el objeto que colisionó tiene un componente que implemente [IDamageable]
        IDamageable damageableTarget = other.GetComponent<IDamageable>();

        if (damageableTarget != null)
        {
            // Si el objetivo es el jugador, aplicar daño
            damageableTarget.TakeDamage(projectileDamage);
            Debug.Log($"Proyectil golpeó a {other.name} y le hizo {projectileDamage} de daño");            
            Destroy(gameObject); // Destruye el proyectil al impactar
        }
        else if (!other.CompareTag("Enemy"))
        {
            Debug.Log($"Proyectil golpeó a {other.name} (no es un objetivo dañable");
            Destroy(gameObject);
        }

        //if (other.CompareTag("Wall") || other.CompareTag("Environment")) Destroy(gameObject);
    }

    public void SetDirection(Vector3 direction)
    {
        moveDirection = direction.normalized;
    }
}
