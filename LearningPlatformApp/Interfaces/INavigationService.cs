namespace LearningPlatformApp.Interfaces;

public interface INavigationService
{
    Task NavigateToAsync<TPage>(INavigation navigation) where TPage : Page;
    Task NavigateToAsync<TPage, TParam>(INavigation navigation, TParam parameter) where TPage : Page;
    Task NavigateBackAsync(INavigation navigation);
}
