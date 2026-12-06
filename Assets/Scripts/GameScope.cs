using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;
using VContainer.Unity;

public class GameScope : LifetimeScope
{
    [SerializeField] private GameObject[] patrolPoints;
    [SerializeField] private BehaviourManager _enemy;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<PlayerInput>();

        builder.RegisterFactory<BehaviourManager>(container => () => container.Instantiate(_enemy), Lifetime.Singleton);
    }
}
