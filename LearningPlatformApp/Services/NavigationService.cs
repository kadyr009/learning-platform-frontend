using LearningPlatformApp.Interfaces;

namespace LearningPlatformApp.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _provider;

    public NavigationService(IServiceProvider provider)
    {
        _provider = provider;
    }

    public async Task NavigateToAsync<TPage>(INavigation navigation) where TPage : Page
    {
        var page = _provider.GetRequiredService<TPage>();

        await navigation.PushAsync(page);
    }

    public async Task NavigateToAsync<TPage, TParam>(
        INavigation navigation,
        TParam parameter)
        where TPage : Page
    {
        var page = _provider.GetRequiredService<TPage>();

        if (page is IQueryAttributablePage<TParam> paramPage)
        {
            paramPage.ApplyParameter(parameter);
        }

        await navigation.PushAsync(page);
    }

    public async Task NavigateBackAsync(INavigation navigation)
    {
        await navigation.PopAsync();
    }
}