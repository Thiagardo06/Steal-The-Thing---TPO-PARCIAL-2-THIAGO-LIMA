using UnityEngine;
using UnityEngine.AI;

public class FleeSteering : MonoBehaviour
{
    public float fleeDistance = 8f;

    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void FleeFrom(Transform threat)
    {
        Vector3 fleeDirection = (transform.position - threat.position).normalized;
        Vector3 fleeTarget = transform.position + fleeDirection * fleeDistance;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(fleeTarget, out hit, fleeDistance, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}