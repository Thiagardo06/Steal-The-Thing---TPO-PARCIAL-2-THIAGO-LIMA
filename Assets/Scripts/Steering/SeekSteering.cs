using UnityEngine;
using UnityEngine.AI;

public class SeekSteering : MonoBehaviour
{
    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void Seek(Vector3 targetPosition)
    {
        agent.SetDestination(targetPosition);
    }
}