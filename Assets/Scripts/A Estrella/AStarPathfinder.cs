using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinder : MonoBehaviour
{
    public List<AStarNode> FindPath(AStarNode startNode, AStarNode targetNode)
    {
        List<AStarNode> openSet = new List<AStarNode>();
        HashSet<AStarNode> closedSet = new HashSet<AStarNode>();

        Dictionary<AStarNode, AStarNode> cameFrom = new Dictionary<AStarNode, AStarNode>();
        Dictionary<AStarNode, float> gCost = new Dictionary<AStarNode, float>();
        Dictionary<AStarNode, float> fCost = new Dictionary<AStarNode, float>();

        openSet.Add(startNode);
        gCost[startNode] = 0f;
        fCost[startNode] = Heuristic(startNode, targetNode);

        while (openSet.Count > 0)
        {
            AStarNode current = openSet[0];

            foreach (AStarNode node in openSet)
            {
                if (fCost.ContainsKey(node) && fCost[node] < fCost[current])
                    current = node;
            }

            if (current == targetNode)
                return ReconstructPath(cameFrom, current);

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (AStarNode neighbor in current.neighbors)
            {
                if (closedSet.Contains(neighbor))
                    continue;

                float tentativeGCost = gCost[current] + Vector3.Distance(current.transform.position, neighbor.transform.position);

                if (!openSet.Contains(neighbor))
                    openSet.Add(neighbor);

                if (!gCost.ContainsKey(neighbor) || tentativeGCost < gCost[neighbor])
                {
                    cameFrom[neighbor] = current;
                    gCost[neighbor] = tentativeGCost;
                    fCost[neighbor] = tentativeGCost + Heuristic(neighbor, targetNode);
                }
            }
        }

        return null;
    }

    float Heuristic(AStarNode a, AStarNode b)
    {
        return Vector3.Distance(a.transform.position, b.transform.position);
    }

    List<AStarNode> ReconstructPath(Dictionary<AStarNode, AStarNode> cameFrom, AStarNode current)
    {
        List<AStarNode> path = new List<AStarNode>();
        path.Add(current);

        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Add(current);
        }

        path.Reverse();
        return path;
    }
}