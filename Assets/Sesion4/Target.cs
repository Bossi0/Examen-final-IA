using UnityEngine;
using IA.SteeringBehaviours;

public class Target : MonoBehaviour, IAgent, IDamageable
{
    public float MaxSpeed { get; set; } = 5f;
    public float MaxForce { get; set; } = 2f;
    public Vector3 position { get; set; }
    public Vector3 velocity { get; set; }

    [SerializeField] private float playerMoveSpeed = 5f;
    [SerializeField] private float playerHealth = 100f;

    private Rigidbody _rb;

    [Header("Player Ground Detection")]
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    public void TakeDamage(float amount)
    {
        playerHealth -= amount;
        Debug.LogWarning($"Jugador recibio {amount} de daño. Vida restante: {playerHealth}");

        if (playerHealth <= 0f)
        {
            playerHealth = 0f;
            // Animacion de muerte del jugador
            Debug.LogWarning("Jugador Derrotado...");
            gameObject.SetActive(false);
        }
    }
    void Start()
    {       
        position = transform.position;
        velocity = Vector3.zero;

        _rb = GetComponent<Rigidbody>();
        if (_rb == null)
        {
            Debug.LogError("¡Rigidbody no encontrado en el GameObject del Jugador! Añádelo.");
        }
        else
        {
            // Configurar el Rigidbody del jugador como Kinematic
            _rb.isKinematic = true;    // El movimiento sera controlado por script
            _rb.useGravity = false;    // La gravedad se manejará manualmente
            _rb.constraints = RigidbodyConstraints.FreezeRotation; // Evita rotaciones no deseadas
        }
    }


    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(horizontal, 0f, vertical).normalized;
        Vector3 desiredPlayerVelocity = moveDirection * playerMoveSpeed;

        velocity = desiredPlayerVelocity;
        velocity = Vector3.ClampMagnitude(velocity, MaxSpeed);

        transform.position += velocity * Time.deltaTime;
        position = transform.position;
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }        
}
