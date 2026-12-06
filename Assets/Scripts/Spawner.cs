using UnityEngine;
using VContainer;

public class Spawner : MonoBehaviour
{
    [SerializeField] private float _minX;
    [SerializeField] private float _maxX;
    [SerializeField] private float _minZ;
    [SerializeField] private float _maxZ;

    [SerializeField] private int _enemiesNumber;

    [Inject] private System.Func<BehaviourManager> _createEnemy;

    private void Start()
    {
        for (int i = 0; i<_enemiesNumber; i++)
        {
            SummonEnemy();
        }
    }

    private void SummonEnemy()
    {
        var create = _createEnemy();
        create.transform.position = GetRandomPosition();
    }

    private Vector3 GetRandomPosition()
    {
        var randomX = Random.Range(_minX, _maxX);
        var randomZ = Random.Range(_minZ, _maxZ);
        return new Vector3(randomX, 0f, randomZ);
    }
}
