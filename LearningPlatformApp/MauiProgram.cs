using Microsoft.Extensions.Logging;
using System.Text.Json;
using LearningPlatformApp.Services;
using LearningPlatformApp.Interfaces;
using LearningPlatformApp.Pages;

namespace LearningPlatformApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

        builder.Services.AddSingleton(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<CoursesPage>();
        builder.Services.AddTransient<CreateCoursePage>();
        builder.Services.AddTransient<CourseDetailsPage>();
        builder.Services.AddTransient<LessonPage>();
        builder.Services.AddTransient<EditCoursePage>();
        builder.Services.AddTransient<LessonEditorPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<LeaderboardPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
