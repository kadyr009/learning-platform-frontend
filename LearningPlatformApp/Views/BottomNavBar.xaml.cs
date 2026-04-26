using LearningPlatformApp.Interfaces;
using LearningPlatformApp.Pages;

namespace LearningPlatformApp.Views;

public enum TabType
{
    Courses,
    Create,
    Profile,
    Leaderboard
}

public partial class BottomNavBar : ContentView
{
    private readonly INavigationService _navigation;

    public BottomNavBar()
    {
        InitializeComponent();

        _navigation = Application.Current
            .Handler
            .MauiContext
            .Services
            .GetRequiredService<INavigationService>();
    }

    public static readonly BindableProperty ActiveTabProperty =
    BindableProperty.Create(
        nameof(ActiveTab),
        typeof(TabType),
        typeof(BottomNavBar),
        TabType.Courses,
        propertyChanged: OnTabChanged);

    public TabType ActiveTab
    {
        get => (TabType)GetValue(ActiveTabProperty);
        set => SetValue(ActiveTabProperty, value);
    }

    private async void OnCoursesTapped(object sender, EventArgs e)
    {
        ActiveTab = TabType.Courses;
        await _navigation.NavigateToAsync<CoursesPage>(Navigation);
    }

    private async void OnCreateTapped(object sender, EventArgs e)
    {
        ActiveTab = TabType.Create;
        await _navigation.NavigateToAsync<CreateCoursePage>(Navigation);
    }

    private async void OnProfileTapped(object sender, EventArgs e)
    {
        ActiveTab = TabType.Profile;
        await _navigation.NavigateToAsync<ProfilePage>(Navigation);
    }

    private async void OnLeaderboardTapped(object sender, EventArgs e)
    {
        ActiveTab = TabType.Leaderboard;
        await _navigation.NavigateToAsync<LeaderboardPage>(Navigation);
    }

    private static void OnTabChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var view = (BottomNavBar)bindable;
        view.UpdateUI();
    }

    private void UpdateUI()
    {
        var activeColor = (Color)Application.Current.Resources["PrimaryColor"];
        var inactiveColor = Colors.Gray;

        void Set(Label icon, Label text, bool isActive)
        {
            var color = isActive ? activeColor : inactiveColor;
            icon.TextColor = color;
            text.TextColor = color;
        }

        Set(CoursesIcon, CoursesText, ActiveTab == TabType.Courses);
        Set(CreateIcon, CreateText, ActiveTab == TabType.Create);
        Set(ProfileIcon, ProfileText, ActiveTab == TabType.Profile);
        Set(LeaderboardIcon, LeaderboardText, ActiveTab == TabType.Leaderboard);
    }
}