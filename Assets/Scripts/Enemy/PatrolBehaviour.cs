using UnityEngine;
using UnityEngine.Assemblies;
using static UnityEngine.GraphicsBuffer;
using VContainer;

public class PatrolBehaviour : EnemyBehaviour
{

    [SerializeField] private float distanceToTarget;


    [Inject] private Spawner _spawner;
    [Inject] private PatrolPoints _patrolPoints;

    public override float Evaluate()
    {
            return 1f;
        
    }

    public override void Execute()
    {
        moveSpeedCoef = 0.8f;

        agent.speed = moveSpeed * moveSpeedCoef;

        Debug.Log("Entered Patrol");

        Transform bestTarget = FindClosestTarget();

        agent.destination = bestTarget.position;

        float distance = Vector3.Distance(transform.position, bestTarget.position);
        
        if (distance < 1f)
        {
            _spawner.ReleaseEnemy(GetComponent<BehaviourManager>());
        }


    }

    private Transform FindClosestTarget()
    {
        Transform bestTarget = null;
        {
            Vector3 currentposition = agent.transform.position;
            float closestDistance = float.MaxValue;

            foreach (GameObject obj in _patrolPoints.Points)
            {
                Vector3 differenceToTarget = obj.transform.position - currentposition;
                float distance = differenceToTarget.sqrMagnitude;

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    bestTarget = obj.transform;
                    Debug.Log("Found Closest Target");
                }

            }

            return bestTarget;
        }
    }
}
