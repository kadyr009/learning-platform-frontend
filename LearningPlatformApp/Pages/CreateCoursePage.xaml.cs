using LearningPlatformApp.Interfaces;
using LearningPlatformApp.Models.Course;
using LearningPlatformApp.Services;

namespace LearningPlatformApp.Pages;

public partial class CreateCoursePage : ContentPage
{
    private readonly ApiService _apiService;
    private readonly INavigationService _navigation;

    public CreateCoursePage(ApiService apiService, INavigationService navigation)
    {
        InitializeComponent();
        _apiService = apiService;
        _navigation = navigation;
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        // ?? Валидация
        if (string.IsNullOrWhiteSpace(TitleEntry.Text) ||
            string.IsNullOrWhiteSpace(DescriptionEntry.Text) ||
            string.IsNullOrWhiteSpace(CategoryEntry.Text))
        {
            ResultLabel.TextColor = Colors.Red;
            ResultLabel.Text = "?? Заполни все поля!";
            return;
        }

        var request = new CreateCourseRequest
        {
            Title = TitleEntry.Text,
            Description = DescriptionEntry.Text,
            Category = CategoryEntry.Text
        };

        ResultLabel.TextColor = Colors.Gray;
        ResultLabel.Text = "? Создание курса...";

        var course = await _apiService.CreateCourse(request);

        if (course != null)
        {
            ResultLabel.TextColor = Colors.Green;
            ResultLabel.Text = "?? Курс создан!";

            await DisplayAlert("Успех", "Ты создал новый курс ??", "OK");

            await Task.Delay(800);

            await _navigation.NavigateToAsync<EditCoursePage, int>(Navigation, course.Id);
        }
        else
        {
            ResultLabel.TextColor = Colors.Red;
            ResultLabel.Text = "? Ошибка создания";
        }
    }
}