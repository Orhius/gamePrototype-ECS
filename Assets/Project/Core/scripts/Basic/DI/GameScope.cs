using Core.Global;
using VContainer;
using VContainer.Unity;

public class GameScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterEntryPoint<EntryPoint>();
        builder.Register<InputActions>(Lifetime.Singleton).AsSelf().WithParameter(() => new InputActions());
        //builder.Register<ActionAIRegistrationService>(Lifetime.Singleton);
    }
}
