using LearningPlatformApp.Models.Auth;
using LearningPlatformApp.Services;
using LearningPlatformApp.Interfaces;

namespace LearningPlatformApp.Pages;

public partial class RegisterPage : ContentPage
{
	private readonly ApiService _apiService;
	private readonly INavigationService _navigationService;
	public RegisterPage(ApiService apiService, INavigationService navigationService)
	{
		InitializeComponent();
		_apiService = apiService;
		_navigationService = navigationService;
	}

	private async void OnRegisterClicked(object sender, EventArgs e)
	{
		var request = new RegisterRequest
		{
			Username = UsernameEntry.Text,
			Email = EmailEntry.Text,
			Password = PasswordEntry.Text
		};

		var success = await _apiService.Register(request);

		if (success)
		{
            ResultLabel.TextColor = Colors.Green;
            ResultLabel.Text = "Регистрация успешна";

			await Task.Delay(1000);
			await _navigationService.NavigateBackAsync(Navigation);
        }
		else
		{
			ResultLabel.TextColor = Colors.Red;
			ResultLabel.Text = "Ошибка регистрации";

        }
	}

	private async void OnGoToLoginClicked(object sender, EventArgs e)
	{
		await _navigationService.NavigateBackAsync(Navigation);
	}
}