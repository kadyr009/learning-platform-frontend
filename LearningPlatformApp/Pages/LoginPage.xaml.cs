using LearningPlatformApp.Services;
using LearningPlatformApp.Interfaces;
using LearningPlatformApp.Models.Auth;

namespace LearningPlatformApp.Pages;

public partial class LoginPage : ContentPage
{
	private readonly ApiService _apiService;
	private readonly INavigationService _navigationService;

	public LoginPage(ApiService apiService, INavigationService navigationService)
	{
		InitializeComponent();
		_apiService = apiService;
		_navigationService = navigationService;
	}

	private async void OnLoginClicked(object sender, EventArgs e)
	{
		var request = new LoginRequest
		{
			Email = EmailEntry.Text,
			Password = PasswordEntry.Text
		};

		var result = await _apiService.Login(request);

		if (result != null)
		{
			await AuthStorage.SaveToken(result.Token);

			ResultLabel.TextColor = Colors.Green;
			ResultLabel.Text = "Успешный вход";

            await _navigationService.NavigateToAsync<CoursesPage>(Navigation);
        }
		else
		{
			ResultLabel.TextColor = Colors.Red;
			ResultLabel.Text = "Ошибка входа";

        }
	}

	private async void OnGoToRegisterClicked(object sender, EventArgs e)
	{
        await _navigationService.NavigateToAsync<RegisterPage>(Navigation);
    }
}