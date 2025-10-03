using UnityEngine;

using IA.SteeringBehaviours;



public class BossSMSteerBeh : MonoBehaviour, IAgent

{

    public float MaxSpeed { get; set; }
    public float MaxForce { get; set; }
    public Vector3 position { get; set; }
    public Vector3 velocity { get; set; }


    private Vector3 wanderTarget = Vector3.zero;
    private IAgent playerIAgent;
    private float stateTimer;
    //private Rigidbody rb;

    public enum EnemyState
    {
        Patrolling,
        SeekPlayer,
        RangedAttack,
        MeleeAttack,
        FleePlayer,
        Stunned
    }

    [Header("Agent Settings")]
    [SerializeField] private float _maxSpeed = 4f;
    [SerializeField] private float _maxForce = 2f;
    [SerializeField] private float _rotationSpeed = 5f;

    [Header("Patrolling Settings")]
    [SerializeField] private float wanderRadius = 2f;
    [SerializeField] private float wanderDistance = 3f;
    [SerializeField] private float jitter = 0.5f;
    [SerializeField] private Vector3 patrolCenter = Vector3.zero;
    [SerializeField] private float containmentRadius = 10f;
    [SerializeField] private float containmentThreshold = 2f;

    [Header("Detections and Distances Settings")]
    [SerializeField] private Transform playerTargetTransform;
    [SerializeField] private float rangedAttackRange = 12f;
    [SerializeField] private float detectionRadius = 15f;
    [SerializeField] private float meleeAttackRange = 2f;
    [SerializeField] private float fleeRadius = 5f;

    [Header("Stunned and Attack Settings")]
    [SerializeField] private float attackDuration = 1f;
    [SerializeField] private float stunDuration = 3f;

    [Header("Damage Settings")]
    [SerializeField] private float attackDmg = 15f;
    [SerializeField] private float attackRangeOffset = 1f;

    [Header("Ranged Attack Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 15f;
    [SerializeField] private float arriveRadiusForRangedAttack = 2f;

    [Header("Ground Detection")]
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Current State (Debug)")]
    [SerializeField] private EnemyState currentState;

    [Header("References")]
    [SerializeField] private Animator enemyAnimator;

    void Start()
    {
        position = transform.position;
        MaxSpeed = _maxSpeed;
        MaxForce = _maxForce;

        /*rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody no encontrado en el GameObject del Boss");
        }
        else
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }*/

        if (playerTargetTransform != null)
        {
            playerIAgent = playerTargetTransform.GetComponent<IAgent>();
        }
        else
        {
            GameObject playerGO = GameObject.FindWithTag("Target");
            if (playerGO != null)
            {
                playerTargetTransform = playerGO.transform;
                playerIAgent = playerGO.GetComponent<IAgent>();
            }
            else Debug.LogWarning("Player no encontrado");
        }

        ChangeState(EnemyState.Patrolling);

        if (enemyAnimator != null)
        {
            enemyAnimator = GetComponent<Animator>();
            if (enemyAnimator == null) Debug.LogWarning("Animator no encontrado en el GameObject del enemigo");
        }
    }


    void Update()
    {
        position = transform.position;
        if (stateTimer > 0) stateTimer -= Time.deltaTime;
        Vector3 steeringForce = Vector3.zero;
        float distanceToPlayer = (playerIAgent != null) ? Vector3.Distance(position, playerIAgent.position) : Mathf.Infinity;

        switch (currentState)
        {
            case EnemyState.Patrolling:
                // Calcular fuerza del Wander
                steeringForce += SteeringBehaviours.Wander(this, ref wanderTarget, wanderRadius, wanderDistance, jitter);

                // Calcular fuerza de SphereContainment

                steeringForce += SteeringBehaviours.SphereContainment(this, patrolCenter, containmentRadius, containmentThreshold);

                if (distanceToPlayer <= detectionRadius)
                {
                    ChangeState(EnemyState.SeekPlayer);
                }
            break;


            case EnemyState.SeekPlayer:
                // Calcular fuerza del Seek
                steeringForce += SteeringBehaviours.Seek(this, playerIAgent);

                // Transiciones
                if (distanceToPlayer <= meleeAttackRange) ChangeState(EnemyState.MeleeAttack);
                else if (distanceToPlayer <= rangedAttackRange * 1.1f && distanceToPlayer >= rangedAttackRange * 0.9f) ChangeState(EnemyState.RangedAttack);
                else if (distanceToPlayer <= fleeRadius) ChangeState(EnemyState.FleePlayer);
                else if (distanceToPlayer > detectionRadius * 1.2f) ChangeState(EnemyState.Patrolling);
            break;


            case EnemyState.MeleeAttack:
                // El enemigo se detiene para atacar
                steeringForce = Vector3.Lerp(velocity, Vector3.zero, Time.deltaTime * _rotationSpeed);

                // Logica de ataque (animaciones, daño al jugador)

                if (stateTimer <= 0)
                {
                    // Despues de atacar, que sucedera despues
                    if (distanceToPlayer <= meleeAttackRange) ChangeState(EnemyState.MeleeAttack);
                    else if (distanceToPlayer <= fleeRadius) ChangeState(EnemyState.FleePlayer);
                    else ChangeState(EnemyState.SeekPlayer);
                }

                if (distanceToPlayer <= fleeRadius * 0.75f && velocity.magnitude < 0.1f)
                {
                    ChangeState(EnemyState.FleePlayer);
                }
            break;


            case EnemyState.RangedAttack:
                Vector3 idealRangedPosition = playerIAgent.position + (position - playerIAgent.position).normalized * rangedAttackRange;
                steeringForce += SteeringBehaviours.Arrive(this, idealRangedPosition, arriveRadiusForRangedAttack);              


                // Transiciones desde RangedAttack:
                if (stateTimer <= 0)
                {
                    if (distanceToPlayer <= meleeAttackRange) ChangeState(EnemyState.MeleeAttack);
                    else if (distanceToPlayer > rangedAttackRange * 1.5f) ChangeState(EnemyState.SeekPlayer);
                    else if (distanceToPlayer <= fleeRadius) ChangeState(EnemyState.FleePlayer);
                }
            break;


            case EnemyState.FleePlayer:
                // Calcular fuerza de Flee
                steeringForce += SteeringBehaviours.Evade(this, playerIAgent);

                // Transiciones
                if (distanceToPlayer > fleeRadius * 1.5f)
                {
                    ChangeState(EnemyState.SeekPlayer);
                }
                else if (distanceToPlayer <= meleeAttackRange)
                {
                    // Podria ser un estado de "PanicFlee" o seguir huyendo
                    // O podría intentar un ataque de oportunidad si es viable
                }
            break;


            case EnemyState.Stunned:
                steeringForce = Vector3.zero;
                // Logica de invulnerabilidad, animacion de stun
                if (stateTimer <= 0)
                {
                    // Cuando termina el stun, decide el siguiente estado
                    if (distanceToPlayer <= detectionRadius) ChangeState(EnemyState.SeekPlayer);
                    else ChangeState(EnemyState.Patrolling);
                }
            break;
        }
        
        // 2. Aplicar la fuerza de steering a la velocidad
        velocity += steeringForce * Time.deltaTime;

        // 3. Clamp la velocidad total a MaxSpeed
        velocity = Vector3.ClampMagnitude(velocity, MaxSpeed);

        // 4. Forzar la detencion de la velocidad en estados especificos
        if (currentState == EnemyState.MeleeAttack || currentState == EnemyState.RangedAttack || currentState == EnemyState.Stunned)
        {
            velocity = Vector3.Lerp(velocity, Vector3.zero, Time.deltaTime * _rotationSpeed * 2f);
        }

        float groundCheckDistance = 0.1f;
        LayerMask groundLayer = LayerMask.GetMask("Ground");

        bool isGrounded = Physics.Raycast(position, Vector3.down, out RaycastHit hit, groundCheckDistance, groundLayer);
        Debug.DrawRay(position, Vector3.down * groundCheckDistance, isGrounded ? Color.green : Color.red);

        Vector3 tempVelocity = velocity;

        if (!isGrounded)
        {
            tempVelocity.y += Physics.gravity.y * Time.deltaTime;
        }
        else if (tempVelocity.y < 0)
        {
            tempVelocity.y = -0.5f;
        }
        velocity = tempVelocity;

        /*if (rb != null)
        {
            rb.MovePosition(rb.position + velocity * Time.deltaTime);
        }*/
   
        transform.position += velocity * Time.deltaTime;
        // 5. Orientar al agente en la direccion de su velocidad
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0, velocity.z);
        if (horizontalVelocity.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(horizontalVelocity.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * _rotationSpeed);
        }

        // 6. Actualizar el Animator
        if (enemyAnimator != null)
        {
            float animationVelocity = velocity.magnitude;
            if (currentState == EnemyState.MeleeAttack || currentState == EnemyState.RangedAttack || currentState == EnemyState.Stunned)
            {
                animationVelocity = 0f;
            }
            enemyAnimator.SetFloat("velocity", animationVelocity);
        }
    }

    // Este metodo sera llamado por un Animation Event

    public void DealDamageToPlayer()
    {
        if (playerIAgent != null)
        {
            float currentDistanceToPlayer = Vector3.Distance(position, playerIAgent.position);

            if (currentDistanceToPlayer <= meleeAttackRange + attackRangeOffset)
            {
                IDamageable playerDamageable = playerTargetTransform.GetComponent<IDamageable>();
                if (playerDamageable != null)
                {
                    playerDamageable.TakeDamage(attackDmg);
                    Debug.Log($"Enemigo ha golpeado al jugador por {attackDmg} daño");
                    // Instanciar efectos de partículas, sonidos de golpe o numero cantidad
                }
                else Debug.LogWarning("El jugador no tiene un componente IDamageable para recibir daño");
            }
        }
    }

    public void PerformRangedAttack()
    {
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("No se ha asignado el prefab del proyectil o el fire point");
            return;
        }


        // Instanciar el proyectil
        GameObject projectileGO = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        ProjectileDamage projectile = projectileGO.GetComponent<ProjectileDamage>();

        // Calcular la direccion hacia el jugador 
        if (projectile != null)
        {
            Vector3 directionToPlayer = (playerIAgent.position - firePoint.position).normalized;

            // Pasar la direccion y la velocidad al script del proyectil
            projectile.SetDirection(directionToPlayer);
            projectile.projectileSpeed = projectileSpeed;
        }
        else Debug.LogError("El Prefab del proyectil no tiene el script ProjectileDamage");

        // Darle velocidad al proyectil | 
        Debug.Log("Enemigo ha disparado un proyectil");
    }

    // METODO PARA CAMBIAR DE ESTADO
    public void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;
        currentState = newState;
        Debug.Log("El estado de Enemy cambio a: " + currentState);

        switch (currentState)
        {

            case EnemyState.Patrolling:

                wanderTarget = Vector3.zero;

                break;



            case EnemyState.MeleeAttack:

                stateTimer = attackDuration;



                // Iniciar animacion de ataque

                if (enemyAnimator != null) enemyAnimator.SetTrigger("AttackTrigger");



                // Generar daño aqui o en un punto especifico de la animacion

                break;



            case EnemyState.RangedAttack:

                stateTimer = attackDuration;

                if (enemyAnimator != null) enemyAnimator.SetTrigger("RangedAttackTrigger");

                break;





            case EnemyState.Stunned:

                stateTimer = stunDuration;

                if (enemyAnimator != null) enemyAnimator.SetTrigger("StunTrigger");

                break;



            case EnemyState.SeekPlayer:



                break;



            case EnemyState.FleePlayer:

                break;

        }

    }





    // MANEJO DE ATAQUES (para transicion a Stunned)



    public void TakeDamage(float dmg)

    {

        // Logica de la vida del enemigo

        //enemyHealth -= damageAmount;



        // Transicion a Stunned si no esta ya aturdido o atacando (para evitar interrupciones)

        if (currentState != EnemyState.Stunned && currentState != EnemyState.MeleeAttack)

        {

            ChangeState(EnemyState.Stunned);

        }

    }

    // G I Z M O S

    void OnDrawGizmos()

    {

        if (Application.isPlaying)
        {

            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(position, detectionRadius); // Radio de deteccion esferica



            Gizmos.color = Color.blue;

            Gizmos.DrawWireSphere(position, meleeAttackRange); // Rango de ataque



            Gizmos.color = Color.yellow;

            Gizmos.DrawWireSphere(position, fleeRadius); // Rango de huida



            Gizmos.color = Color.cyan;

            Gizmos.DrawWireSphere(position, containmentRadius); // Area de patrullaje





            // Visualizacion especifica de WANDER

            if (currentState == EnemyState.Patrolling && velocity.magnitude > 0.1f)

            {

                Vector3 forward = velocity.normalized;

                Vector3 wanderCircleCenter = position + forward * wanderDistance;

                Vector3 actualWanderTarget = wanderCircleCenter + wanderTarget;



                Gizmos.color = Color.green;

                Gizmos.DrawLine(position, actualWanderTarget);



                Gizmos.color = Color.white;

                Gizmos.DrawWireSphere(wanderCircleCenter, wanderRadius);



                Gizmos.color = Color.magenta;

                Gizmos.DrawSphere(actualWanderTarget, 0.2f);

            }

        }

        else // Dibuja gizmos en el editor

        {

            Gizmos.color = Color.cyan;

            Gizmos.DrawWireSphere(patrolCenter, containmentRadius);

        }

    }

}
