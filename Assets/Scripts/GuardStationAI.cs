using UnityEngine;
using UnityEngine.AI;

public class GuardStationAI : MonoBehaviour
{
    public Transform player;
    public float catchDistance = 1.5f;

    private LineOfSight lineOfSight;
    private NavMeshAgent agent;

    private Vector3 guardPosition;

    enum State
    {
        Guard,
        Chase,
        Return
    }

    State currentState;

    void Start()
    {
        lineOfSight = GetComponent<LineOfSight>();
        agent = GetComponent<NavMeshAgent>();

        guardPosition = transform.position;

        currentState = State.Guard;
    }

    void Update()
    {
        bool seesPlayer =
            lineOfSight.IsInRange(transform, player) &&
            lineOfSight.IsInAngle(transform, player) &&
            lineOfSight.HasLineOfSight(transform, player);

        switch (currentState)
        {
            case State.Guard:

                if (seesPlayer)
                    currentState = State.Chase;

                break;

            case State.Chase:

                agent.SetDestination(player.position);

                if (!seesPlayer)
                {
                    currentState = State.Return;
                    agent.SetDestination(guardPosition);
                }

                break;

            case State.Return:

                if (agent.remainingDistance < 0.5f)
                {
                    currentState = State.Guard;
                }

                break;
        }

        if (Vector3.Distance(transform.position, player.position) < catchDistance)
        {
            FindObjectOfType<GameManager>().LoseGame();
        }
    }
}