using LearningPlatformApp.Models.Course;
using LearningPlatformApp.Services;
using LearningPlatformApp.Interfaces;

namespace LearningPlatformApp.Pages;

public partial class LessonEditorPage : ContentPage, IQueryAttributablePage<LessonModel>
{
    private readonly ApiService _apiService;
    private LessonModel _lesson = new();

    public LessonEditorPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    public void ApplyParameter(LessonModel parameter)
    {
        _lesson = parameter;

        LoadData();
    }

    private void LoadData()
    {
        TitleEntry.Text = _lesson.Title;
        ContentEditor.Text = _lesson.Content;
        VideoEntry.Text = _lesson.VideoUrl;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        _lesson.Title = TitleEntry.Text;
        _lesson.Content = ContentEditor.Text;
        _lesson.VideoUrl = VideoEntry.Text;

        var success = await _apiService.UpdateLesson(_lesson);

        if (success)
        {
            ResultLabel.TextColor = Colors.Green;
            ResultLabel.Text = "Сохранено ?";

            await Task.Delay(800);
            await Navigation.PopAsync();
        }
        else
        {
            ResultLabel.TextColor = Colors.Red;
            ResultLabel.Text = "Ошибка ?";
        }
    }
}