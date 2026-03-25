using LearningPlatformApp.Interfaces;
using LearningPlatformApp.Models.Course;
using LearningPlatformApp.Services;

namespace LearningPlatformApp.Pages;

public partial class CoursesPage : ContentPage
{
	private readonly ApiService _apiService;
	private readonly INavigationService _navigation;

	public CoursesPage(ApiService apiService, INavigationService navigation)
	{
		InitializeComponent();
		_apiService = apiService;
		_navigation = navigation;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		var courses = await _apiService.GetCourses();

		if (courses != null)
		{
			CoursesCollection.ItemsSource = courses;
		}
		else
		{
			await DisplayAlert("Ошибка", "Не удалось загрузить курсы", "OK");
		}
	}

    private async void OnCreateCourseClicked(object sender, EventArgs e)
    {
		await _navigation.NavigateToAsync<CreateCoursePage>(Navigation);
    }

	private async void OnCourseSelected(object sender, SelectionChangedEventArgs e)
	{
		var course = e.CurrentSelection.FirstOrDefault() as Course;

		if (course == null) return;

		await _navigation.NavigateToAsync<CourseDetailsPage, int>(Navigation, course.Id);
	}
}