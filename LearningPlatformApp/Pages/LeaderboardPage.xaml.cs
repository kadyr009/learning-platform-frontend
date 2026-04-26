using LearningPlatformApp.Services;

namespace LearningPlatformApp.Pages;

public partial class LeaderboardPage : ContentPage
{
    private readonly ApiService _apiService;

    public LeaderboardPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var users = await _apiService.GetLeaderboard();

        if (users == null)
            return;

        var top3 = users.Take(3).ToList();
        var rest = users.Skip(3).ToList();

        TopCollection.ItemsSource = top3;
        LeaderboardCollection.ItemsSource = rest;
    }
}