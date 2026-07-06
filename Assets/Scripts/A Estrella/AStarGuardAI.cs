using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AStarGuardAI : MonoBehaviour
{
    public AStarNode startNode;
    public AStarNode targetNode;

    public float nodeReachDistance = 0.5f;

    private AStarPathfinder pathfinder;
    private NavMeshAgent agent;

    private List<AStarNode> currentPath;
    private int currentPathIndex = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        pathfinder = FindObjectOfType<AStarPathfinder>();

        currentPath = pathfinder.FindPath(startNode, targetNode);

        if (currentPath != null && currentPath.Count > 0)
        {
            currentPathIndex = 0;
            agent.SetDestination(currentPath[currentPathIndex].transform.position);
        }
    }

    void Update()
    {
        if (currentPath == null || currentPath.Count == 0)
            return;

        if (!agent.pathPending && agent.remainingDistance <= nodeReachDistance)
        {
            currentPathIndex++;

            if (currentPathIndex >= currentPath.Count)
            {
                Debug.Log("A* llegó al destino");
                return;
            }

            agent.SetDestination(currentPath[currentPathIndex].transform.position);
        }
    }
}