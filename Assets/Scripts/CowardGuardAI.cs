using UnityEngine;
using UnityEngine.AI;

public class CowardGuardAI : MonoBehaviour
{
    public Transform player;
    public float safeDistance = 12f;

    private LineOfSight lineOfSight;
    private FleeSteering flee;
    private NavMeshAgent agent;

    private Vector3 startPosition;

    enum State
    {
        Watch,
        Flee,
        Return
    }

    State currentState;

    void Start()
    {
        lineOfSight = GetComponent<LineOfSight>();
        flee = GetComponent<FleeSteering>();
        agent = GetComponent<NavMeshAgent>();

        startPosition = transform.position;
        currentState = State.Watch;
    }

    void Update()
    {
        bool seesPlayer =
            lineOfSight.IsInRange(transform, player) &&
            lineOfSight.IsInAngle(transform, player) &&
            lineOfSight.HasLineOfSight(transform, player);

        switch (currentState)
        {
            case State.Watch:
                if (seesPlayer)
                {
                    currentState = State.Flee;
                }
                break;

            case State.Flee:
                flee.FleeFrom(player);

                float distanceToPlayer = Vector3.Distance(transform.position, player.position);

                if (distanceToPlayer >= safeDistance)
                {
                    currentState = State.Return;
                    agent.SetDestination(startPosition);
                }
                break;

            case State.Return:
                if (seesPlayer)
                {
                    currentState = State.Flee;
                }

                if (!agent.pathPending && agent.remainingDistance < 0.5f)
                {
                    currentState = State.Watch;
                }
                break;
        }
    }
}