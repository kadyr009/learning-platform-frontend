using LearningPlatformApp.Models.Course;
using LearningPlatformApp.Services;
using LearningPlatformApp.Interfaces;

namespace LearningPlatformApp.Pages;

public partial class LessonEditorPage : ContentPage, IQueryAttributablePage<LessonModel>
{
    private readonly ApiService _apiService;
    private LessonModel _lesson = new();

    public LessonEditorPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    public void ApplyParameter(LessonModel parameter)
    {
        _lesson = parameter;
        LoadData();
    }

    private void LoadData()
    {
        TitleEntry.Text = _lesson.Title;

        TypePicker.SelectedIndex = (int)_lesson.Type;

        ContentEditor.Text = _lesson.Content;
        VideoEntry.Text = _lesson.VideoUrl;

        OnTypeChanged(null, null);
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        _lesson.Title = TitleEntry.Text;
        _lesson.Type = (LessonType)TypePicker.SelectedIndex;

        // ?? THEORY
        if (_lesson.Type == LessonType.Theory)
        {
            _lesson.Content = ContentEditor.Text;
            _lesson.VideoUrl = VideoEntry.Text;
        }

        // ?? QUIZ
        if (_lesson.Type == LessonType.Quiz)
        {
            var quiz = new
            {
                question = QuestionEntry.Text,
                lessonId = _lesson.Id,
                options = new[]
                {
                new { text = Option1Entry.Text, isCorrect = CorrectIndexEntry.Text == "1" },
                new { text = Option2Entry.Text, isCorrect = CorrectIndexEntry.Text == "2" },
                new { text = Option3Entry.Text, isCorrect = CorrectIndexEntry.Text == "3" },
                new { text = Option4Entry.Text, isCorrect = CorrectIndexEntry.Text == "4" }
            }
            };

            var quizCreated = await _apiService.CreateQuiz(quiz);

            if (!quizCreated)
            {
                ResultLabel.Text = "Ошибка создания квиза ?";
                return;
            }
        }

        // ?? CODE
        if (_lesson.Type == LessonType.Code)
        {
            var codeTask = new
            {
                title = CodeTitleEntry.Text,
                description = CodeDescriptionEntry.Text,
                expectedOutput = ExpectedOutputEntry.Text,
                lessonId = _lesson.Id
            };

            var codeTaskCreated = await _apiService.CreateCodeTask(codeTask); // ?? нужно добавить

            if (!codeTaskCreated)
            {
                ResultLabel.Text = "Ошибка создания кода ?";
                return;
            }
        }
        
        var success = await _apiService.UpdateLesson(_lesson);

        if (success)
        {
            ResultLabel.TextColor = Colors.Green;
            ResultLabel.Text = "Сохранено ??";

            await Task.Delay(800);
            await Navigation.PopAsync();
        }
        else
        {
            ResultLabel.TextColor = Colors.Red;
            ResultLabel.Text = "Ошибка ?";
        }
    }

    private void OnTypeChanged(object sender, EventArgs e)
    {
        var index = TypePicker.SelectedIndex;

        TheoryLayout.IsVisible = index == 0;
        QuizLayout.IsVisible = index == 1;
        CodeLayout.IsVisible = index == 2;
    }
}