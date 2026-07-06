using UnityEngine;
using UnityEngine.AI;

public class PursueSteering : MonoBehaviour
{
    public Transform target;
    public float predictionTime = 2.5f;

    private SeekSteering seek;
    private Vector3 lastTargetPosition;
    private Vector3 targetVelocity;

    void Start()
    {
        seek = GetComponent<SeekSteering>();

        if (target != null)
        {
            lastTargetPosition = target.position;
        }
    }

    void Update()
    {
        if (target == null) return;

        targetVelocity = (target.position - lastTargetPosition) / Time.deltaTime;
        lastTargetPosition = target.position;
    }

    public void Pursue()
    {
        if (target == null) return;

        Vector3 futurePosition = target.position + targetVelocity * predictionTime;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(futurePosition, out hit, 3f, NavMesh.AllAreas))
        {
            seek.Seek(hit.position);
            Debug.DrawLine(transform.position, hit.position, Color.red);
        }
        else
        {
            seek.Seek(target.position);
        }
    }
}