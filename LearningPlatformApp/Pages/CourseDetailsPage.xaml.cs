using LearningPlatformApp.Models.Course;
using LearningPlatformApp.Services;
using LearningPlatformApp.Interfaces;

namespace LearningPlatformApp.Pages;

public partial class CourseDetailsPage : ContentPage, IQueryAttributablePage<int>
{
    private readonly ApiService _apiService;
    private readonly INavigationService _navigation;
    private int _courseId;

    public CourseDetailsPage(ApiService apiService, INavigationService navigation)
    {
        InitializeComponent();
        _apiService = apiService;
        _navigation = navigation;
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
            TitleLabel.Text = course.Title;
            CourseProgress.Progress = course.ProgressPercent / 100.0;

            ModulesCollection.ItemsSource = course.Modules;
        }
    }

    private async void OnLessonSelected(object sender, SelectionChangedEventArgs e)
    {
        var collection = sender as CollectionView;
        var lesson = e.CurrentSelection.FirstOrDefault() as LessonModel;

        if (lesson == null)
            return;

        if (collection != null)
            collection.SelectedItem = null;
        
        await _navigation.NavigateToAsync<LessonPage, LessonModel>(Navigation, lesson);
    }
}