using UnityEngine;
using UnityEngine.Serialization;
using VContainer;
using VContainer.Unity;

public class RootLifetimeScope : LifetimeScope
{
    [SerializeField] private AudioManager _audioManager;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<SequenceManager>(Lifetime.Singleton);
        builder.Register<StageProgressManager>(Lifetime.Singleton);
        builder.Register<SaveManager>(Lifetime.Singleton);

        builder.RegisterComponent(_audioManager);
    }
}
