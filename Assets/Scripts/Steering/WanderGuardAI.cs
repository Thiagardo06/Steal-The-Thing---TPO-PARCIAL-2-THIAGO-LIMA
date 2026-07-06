using UnityEngine;
using UnityEngine.AI;

public class WanderGuardAI : MonoBehaviour
{
    public Transform player;
    public float wanderRadius = 10f;
    public float catchDistance = 1.5f;

    LineOfSight lineOfSight;
    NavMeshAgent agent;

    enum State
    {
        Wander,
        Chase
    }

    State currentState;

    void Start()
    {
        lineOfSight = GetComponent<LineOfSight>();
        agent = GetComponent<NavMeshAgent>();

        currentState = State.Wander;

        ChooseNewDestination();
    }

    void Update()
    {
        if (lineOfSight.IsInRange(transform, player) &&
            lineOfSight.IsInAngle(transform, player) &&
            lineOfSight.HasLineOfSight(transform, player))
        {
            currentState = State.Chase;
        }
        else if (currentState == State.Chase)
        {
            currentState = State.Wander;
            ChooseNewDestination();
        }

        switch (currentState)
        {
            case State.Wander:
                Wander();
                break;

            case State.Chase:
                Chase();
                break;
        }

        if (Vector3.Distance(transform.position, player.position) < catchDistance)
        {
            FindObjectOfType<GameManager>().LoseGame();
        }
    }

    void Wander()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            ChooseNewDestination();
        }
    }

    void ChooseNewDestination()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += transform.position;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void Chase()
    {
        agent.SetDestination(player.position);
    }
}