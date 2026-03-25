using LearningPlatformApp.Models.Course;
using LearningPlatformApp.Services;
using LearningPlatformApp.Interfaces;

namespace LearningPlatformApp.Pages;

public partial class LessonPage : ContentPage, IQueryAttributablePage<LessonModel>
{
    private readonly ApiService _apiService;
    private readonly INavigationService _navigation;
    private LessonModel _lesson;

    public LessonPage(ApiService apiService, INavigationService navigation)
    {
        InitializeComponent();
        _apiService = apiService;
        _navigation = navigation;
    }
    public void ApplyParameter(LessonModel parameter)
    {
        _lesson = parameter;
        LoadLesson();
    }

    private void LoadLesson()
    {
        TitleLabel.Text = _lesson.Title;
        ContentLabel.Text = _lesson.Content;

        VideoView.Source = _lesson.VideoUrl;

        UpdateStatus();
    }

    private void UpdateStatus()
    {
        if (_lesson.IsCompleted)
        {
            StatusLabel.Text = "Урок завершён";
            StatusLabel.TextColor = Colors.Green;
        }
        else
        {
            StatusLabel.Text = "Не завершён";
            StatusLabel.TextColor = Colors.Red;
        }
    }

    private async void OnCompleteClicked(object sender, EventArgs e)
    {
        var success = await _apiService.CompleteLesson(_lesson.Id);

        if (success)
        {
            _lesson.IsCompleted = true;
            UpdateStatus();

            await Task.Delay(1000);
            await _navigation.NavigateBackAsync(Navigation);
        }
    }
}