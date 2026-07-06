using UnityEngine;
using UnityEngine.AI;

public class PursueGuardAI : MonoBehaviour
{
    public Transform player;
    public float predictionTime = 1.0f;
    public float catchDistance = 1.5f;

    private NavMeshAgent agent;
    private LineOfSight lineOfSight;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        lineOfSight = GetComponent<LineOfSight>();
    }

    void Update()
    {
        bool seesPlayer =
            lineOfSight.IsInRange(transform, player) &&
            lineOfSight.IsInAngle(transform, player) &&
            lineOfSight.HasLineOfSight(transform, player);

        if (seesPlayer)
        {
            Pursue();
        }

        if (Vector3.Distance(transform.position, player.position) < catchDistance)
        {
            FindObjectOfType<GameManager>().LoseGame();
        }
    }

    void Pursue()
    {
        CharacterController controller = player.GetComponent<CharacterController>();

        Vector3 futurePosition = player.position;

        if (controller != null)
        {
            futurePosition += controller.velocity * predictionTime;
        }

        agent.SetDestination(futurePosition);
    }
}