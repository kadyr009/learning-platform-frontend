using LearningPlatformApp.Services;
using LearningPlatformApp.Models.Course;
using LearningPlatformApp.Interfaces;

namespace LearningPlatformApp.Pages;

public partial class EditCoursePage : ContentPage, IQueryAttributablePage<int>
{
    private readonly ApiService _apiService;
    private readonly INavigationService _navigationService;

    private int _courseId;
    private List<ModuleModel> _modules = new();

    public EditCoursePage(ApiService apiService, INavigationService navigationService)
    {
        InitializeComponent();
        _apiService = apiService;
        _navigationService = navigationService;
    }

    public void ApplyParameter(int parameter)
    {
        _courseId = parameter;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var course = await _apiService.GetCourseDetails(_courseId);

        if (course != null)
        {
            _modules = course.Modules;
            ModulesList.ItemsSource = _modules;
        }
    }

    private async void OnAddModuleClicked(object sender, EventArgs e)
    {
        var title = await DisplayPromptAsync("?? Новый модуль", "Введите название модуля");

        if (string.IsNullOrWhiteSpace(title))
            return;

        var module = await _apiService.CreateModule(title, _courseId);

        if (module != null)
        {
            _modules.Add(module);
            RefreshModules();

            await DisplayAlert("Успех", "Модуль добавлен ??", "OK");
        }
    }

    private async void OnAddLessonClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var module = button?.BindingContext as ModuleModel;

        if (module == null)
            return;

        var title = await DisplayPromptAsync("?? Новый урок", "Введите название урока");

        if (string.IsNullOrWhiteSpace(title))
            return;

        var lesson = await _apiService.CreateLesson(title, module.Id);

        if (lesson != null)
        {
            module.Lessons.Add(lesson);
            RefreshModules();

            await DisplayAlert("Успех", "Урок добавлен ??", "OK");
        }
    }

    private async void OnLessonTapped(object sender, EventArgs e)
    {
        var label = sender as Label;
        var lesson = label?.BindingContext as LessonModel;

        if (lesson == null)
            return;

        await _navigationService.NavigateToAsync<LessonEditorPage, LessonModel>(Navigation, lesson);
    }

    private void RefreshModules()
    {
        ModulesList.ItemsSource = null;
        ModulesList.ItemsSource = _modules;
    }
}