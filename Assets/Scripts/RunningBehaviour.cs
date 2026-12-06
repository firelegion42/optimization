using UnityEngine;

public class RunningBehaviour : EnemyBehaviour
{
    [SerializeField] private Transform[] _points;

   [SerializeField] private float _movementSpeed;

    

    public override float Evaluate()
    {
        return 1f;
    }

    public override void Execute()
    {
      agent.destination = _points[Random.Range(0, _points.Length)].position;
    }


}
