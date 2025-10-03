using UnityEngine;

public class NPCStateMachine : MonoBehaviour
{
    public enum NPCState
    {
        Idle,
        Walking
    }

    [Header("Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float idleDuration = 0.5f;
    [SerializeField] private float walkDuration = 3f;
    [SerializeField] private float walkDistance = 3f;

    [Header("Debug")]
    [SerializeField] private NPCState currentState;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool isMovingForward = true;
    private float stateTimer;

    private void Start()
    {
        startPosition = transform.position;
        targetPosition = startPosition + Vector3.right * walkDistance;
    }

    
    private void Update()
    {
        stateTimer -= Time.deltaTime;

        switch (currentState)
        {
            case NPCState.Idle:
                if(stateTimer <= 0f)
                {
                    // Animation
                    ChangeState(NPCState.Walking);
                }
                break;

            case NPCState.Walking:
                float step = Time.deltaTime * walkSpeed;
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);

                if (Vector3.Distance(transform.position, targetPosition) < 0.1f || stateTimer <= 0f)
                {
                    isMovingForward = !isMovingForward;
                    targetPosition = isMovingForward ? startPosition + Vector3.right * walkDistance : startPosition;

                    ChangeState(NPCState.Idle);
                }
                break;
        }
    }

    private void ChangeState(NPCState newState)
    {
        currentState = newState;

        switch(currentState)
        {
            case NPCState.Idle:
                stateTimer = idleDuration;
                print("Idle State");
                break;

            case NPCState.Walking:
                stateTimer = walkDuration;
                print("now Walking" + (isMovingForward ? "right" : "left"));
                break;
        }
    }
}
