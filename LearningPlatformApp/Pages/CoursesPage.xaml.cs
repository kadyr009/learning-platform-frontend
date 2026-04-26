using LearningPlatformApp.Interfaces;
using LearningPlatformApp.Models.Course;
using LearningPlatformApp.Services;

namespace LearningPlatformApp.Pages;

public partial class CoursesPage : ContentPage
{
    private readonly ApiService _apiService;
    private readonly INavigationService _navigation;

    private Course? _continueCourse;

    public CoursesPage(ApiService apiService, INavigationService navigation)
    {
        InitializeComponent();
        _apiService = apiService;
        _navigation = navigation;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadProfile();
        await LoadCourses();
    }

    private async Task LoadProfile()
    {
        var user = await _apiService.GetProfile();

        if (user == null)
            return;

        WelcomeLabel.Text = $"Привет, {user.Username} ??";
        LevelLabel.Text = $"Уровень {user.Level} • {user.Xp} XP";
    }

    private async Task LoadCourses()
    {
        var courses = await _apiService.GetCourses();

        if (courses == null)
        {
            await DisplayAlert("Ошибка", "Не удалось загрузить курсы", "OK");
            return;
        }

        CoursesCollection.ItemsSource = courses;

        // ?? Простейшая логика "продолжить"
        _continueCourse = courses.FirstOrDefault();

        if (_continueCourse != null)
        {
            ContinueCourseTitle.Text = _continueCourse.Title;
            ContinueCourseDescription.Text = _continueCourse.Description;

            // пока фейковый прогресс
            ContinueProgress.Progress = 0.3;
        }
    }

    private async void OnContinueTapped(object sender, EventArgs e)
    {
        if (_continueCourse == null)
            return;

        await _navigation.NavigateToAsync<CourseDetailsPage, int>(
            Navigation,
            _continueCourse.Id
        );
    }

    private async void OnCourseSelected(object sender, SelectionChangedEventArgs e)
    {
        var course = e.CurrentSelection.FirstOrDefault() as Course;

        if (course == null)
            return;

        if (sender is VisualElement view)
        {
            await view.ScaleTo(0.97, 80);
            await view.ScaleTo(1, 80);
        }

        await _navigation.NavigateToAsync<CourseDetailsPage, int>(
            Navigation,
            course.Id
        );
    }
}