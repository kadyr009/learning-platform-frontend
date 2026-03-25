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
		var request = new CreateCourseRequest
		{
			Title = TitleEntry.Text,
			Description = DescriptionEntry.Text,
			Category = CategoryEntry.Text
		};

		var course = await _apiService.CreateCourse(request);

		if (course != null)
		{
			ResultLabel.TextColor = Colors.Green;
			ResultLabel.Text = "Курс создан";

			await Task.Delay(1000);
            await _navigation.NavigateToAsync<EditCoursePage, int>(Navigation, course.Id);
        }
		else
		{
            ResultLabel.TextColor = Colors.Red;
            ResultLabel.Text = "Ошибка создания";
        }
	}
}