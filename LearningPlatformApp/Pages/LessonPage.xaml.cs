using LearningPlatformApp.Models.Course;
using LearningPlatformApp.Services;
using LearningPlatformApp.Interfaces;

namespace LearningPlatformApp.Pages;

public partial class LessonPage : ContentPage, IQueryAttributablePage<LessonModel>
{
    private readonly ApiService _apiService;
    private readonly INavigationService _navigation;

    private LessonModel _lesson;
    private QuizModel? _quiz;
    private QuizOptionModel? _selectedOption;
    private CodeTaskModel? _codeTask;

    public LessonPage(ApiService apiService, INavigationService navigation)
    {
        InitializeComponent();
        _apiService = apiService;
        _navigation = navigation;
    }

    public void ApplyParameter(LessonModel parameter)
    {
        _lesson = parameter;
        LoadLesson();
    }

    private async void LoadLesson()
    {
        TitleLabel.Text = _lesson.Title;
        UpdateStatus();

        // ? Скрываем ВСЁ
        TheoryLayout.IsVisible = false;
        QuizLayout.IsVisible = false;
        CodeLayout.IsVisible = false;

        switch (_lesson.Type)
        {
            case LessonType.Theory:
                LoadTheory();
                break;

            case LessonType.Quiz:
                await LoadQuiz();
                break;

            case LessonType.Code:
                await LoadCodeTask();
                break;
        }
    }

    private void LoadTheory()
    {
        TheoryLayout.IsVisible = true;

        ContentLabel.Text = _lesson.Content;
        VideoView.Source = _lesson.VideoUrl;
    }

    private async Task LoadQuiz()
    {
        _quiz = await _apiService.GetQuiz(_lesson.Id);

        if (_quiz == null)
            return;

        QuizLayout.IsVisible = true;

        QuizQuestionLabel.Text = _quiz.Question;
        OptionsCollection.ItemsSource = _quiz.Options;

        OptionsCollection.SelectionChanged += (s, e) =>
        {
            _selectedOption = e.CurrentSelection.FirstOrDefault() as QuizOptionModel;
        };
    }

    private async Task LoadCodeTask()
    {
        _codeTask = await _apiService.GetCodeTask(_lesson.Id);

        if (_codeTask == null)
            return;

        CodeLayout.IsVisible = true;

        CodeTitleLabel.Text = _codeTask.Title;
        CodeDescriptionLabel.Text = _codeTask.Description;
    }

    private void UpdateStatus()
    {
        if (_lesson.IsCompleted)
        {
            StatusLabel.Text = "Урок завершён";
            StatusLabel.TextColor = Colors.Green;
        }
        else
        {
            StatusLabel.Text = "Не завершён";
            StatusLabel.TextColor = Colors.Red;
        }
    }

    private async void OnCompleteClicked(object sender, EventArgs e)
    {
        var success = await _apiService.CompleteLesson(_lesson.Id);

        if (success)
        {
            _lesson.IsCompleted = true;
            UpdateStatus();
            await Navigation.PopAsync();
        }
    }

    private async void OnAnswerClicked(object sender, EventArgs e)
    {
        if (_quiz == null || _selectedOption == null)
            return;

        var result = await _apiService.AnswerQuiz(_quiz.Id, _selectedOption.Id);

        if (result == true)
        {
            await _apiService.CompleteLesson(_lesson.Id);
            _lesson.IsCompleted = true;
            UpdateStatus();
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Ошибка", "Неправильный ответ", "OK");
        }
    }

    private async void OnRunCodeClicked(object sender, EventArgs e)
    {
        if (_codeTask == null || string.IsNullOrWhiteSpace(CodeEditor.Text))
            return;

        var result = await _apiService.RunCode(_codeTask.Id, CodeEditor.Text);

        if (result == true)
        {
            await _apiService.CompleteLesson(_lesson.Id);
            _lesson.IsCompleted = true;
            UpdateStatus();
            await DisplayAlert("Успех", "Код верный!", "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Ошибка", "Неверный результат", "OK");
        }
    }
}