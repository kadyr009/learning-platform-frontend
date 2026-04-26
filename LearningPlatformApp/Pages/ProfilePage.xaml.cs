using LearningPlatformApp.Models.User;
using LearningPlatformApp.Services;
using LearningPlatformApp.Interfaces;

namespace LearningPlatformApp.Pages;

public partial class ProfilePage : ContentPage
{
    private readonly ApiService _apiService;

    public ProfilePage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadProfile();
        await LoadAchievements();
    }

    private async Task LoadProfile()
    {
        var profile = await _apiService.GetProfile();

        if (profile == null)
            return;

        UsernameLabel.Text = profile.Username;
        EmailLabel.Text = profile.Email;

        LevelLabel.Text = $"Уровень {profile.Level}";
        XpLabel.Text = $"{profile.Xp} XP";

        // ?? логика прогресса (простая)
        var xpForNextLevel = profile.Level * 100;
        var progress = (double)profile.Xp / xpForNextLevel;

        XpProgress.Progress = progress;

        LessonsLabel.Text = profile.CompletedLessons.ToString();
        AchievementsCountLabel.Text = profile.AchievementsCount.ToString();
    }

    private async Task LoadAchievements()
    {
        var achievements = await _apiService.GetAchievements();

        if (achievements == null)
            return;

        AchievementsCollection.ItemsSource = achievements;
    }
}