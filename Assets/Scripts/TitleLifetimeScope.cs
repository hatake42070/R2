using Korori.Title;
using VContainer;
using VContainer.Unity;

public class TitleLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<TitleView>();
        builder.RegisterEntryPoint<TitlePresenter>(Lifetime.Scoped);
        builder.RegisterComponentInHierarchy<OptionPanelView>();
        builder.RegisterComponentInHierarchy<ExitPanelView>();
    }
}
