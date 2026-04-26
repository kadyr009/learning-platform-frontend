using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using LearningPlatformApp.Models.Auth;
using LearningPlatformApp.Models.Course;
using LearningPlatformApp.Models.User;

namespace LearningPlatformApp.Services;

public class ApiService
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _options;

    public ApiService(JsonSerializerOptions options)
    {
        _client = new HttpClient();
        _client.BaseAddress = new Uri("http://10.135.98.71:5069");
        _options = options;
    }

    public async Task<AuthResponse?> Login(LoginRequest request)
    {
        var json = JsonSerializer.Serialize(request);

        var response = await _client.PostAsync(
            "/api/Auth/login",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<AuthResponse>(_options);
    }

    public async Task<bool> Register(RegisterRequest request)
    {
        var json = JsonSerializer.Serialize(request);

        var response = await _client.PostAsync(
            "api/Auth/register",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        return response.IsSuccessStatusCode;
    }

    public async Task<List<Course>?> GetCourses()
    {
        var response = await _client.GetAsync("api/Course");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<List<Course>>(_options);
    }

    public async Task<Course?> CreateCourse(CreateCourseRequest request)
    {
        var token = await AuthStorage.GetToken();
        
        if (token == null) 
            return null;

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var json = JsonSerializer.Serialize(request);

        var response = await _client.PostAsync(
            "api/Course",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Course>(_options);
    }

    public async Task<CourseDetails?> GetCourseDetails(int courseId)
    {
        var token = await AuthStorage.GetToken();
        
        if (token == null)
            return null;

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync($"/api/Progress/course/{courseId}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<CourseDetails>(_options);
    }

    public async Task<bool> CompleteLesson(int lessonId)
    {
        var data = new
        {
            lessonId = lessonId
        };

        var json = JsonSerializer.Serialize(data);

        var response = await _client.PostAsync(
            "/api/Progress/complete",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        return response.IsSuccessStatusCode;
    }

    public async Task<ModuleModel?> CreateModule(string title, int courseId)
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var data = new
        {
            title = title,
            courseId = courseId,
            order = 1
        };

        var response = await _client.PostAsJsonAsync("api/Module", data);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<ModuleModel>();
    }

    public async Task<LessonModel?> CreateLesson(string title, int moduleId)
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var data = new
        {
            title = title,
            content = "",
            videoUrl = "",
            moduleId = moduleId,
            order = 1,
            type = 0
        };

        var response = await _client.PostAsJsonAsync("api/Lesson", data);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<LessonModel>();
    }

    public async Task<bool> UpdateLesson(LessonModel lesson)
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var data = new
        {
            title = lesson.Title,
            content = lesson.Content,
            videoUrl = lesson.VideoUrl,
            order = lesson.Order,
            type = lesson.Type
        };

        var response = await _client.PutAsJsonAsync(
            $"api/Lesson/{lesson.Id}",
            data
        );

        return response.IsSuccessStatusCode;
    }

    public async Task<QuizModel?> GetQuiz(int lessonId)
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync($"/api/Quiz/lesson/{lessonId}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<QuizModel>(_options);
    }

    public async Task<bool?> AnswerQuiz(int quizId, int optionId)
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var data = new
        {
            quizId = quizId,
            selectedOptionId = optionId
        };

        var response = await _client.PostAsJsonAsync("/api/Quiz/answer", data);

        if (!response.IsSuccessStatusCode)
            return null;

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();

        return result.GetProperty("correct").GetBoolean();
    }

    public async Task<CodeTaskModel?> GetCodeTask(int lessonId)
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync($"/api/CodeTask/lesson/{lessonId}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<CodeTaskModel>(_options);
    }

    public async Task<bool?> RunCode(int codeTaskId, string sourceCode)
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var data = new
        {
            codeTaskId = codeTaskId,
            sourceCode = sourceCode
        };

        var response = await _client.PostAsJsonAsync("/api/Code/run", data);

        if (!response.IsSuccessStatusCode)
            return null;

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();

        // ⚠️ предполагаем что бэк возвращает что-то вроде:
        // { "correct": true }

        if (result.TryGetProperty("correct", out var correct))
            return correct.GetBoolean();

        return null;
    }

    public async Task<UserProfileModel?> GetProfile()
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/User/me");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<UserProfileModel>(_options);
    }

    public async Task<List<UserAchievementModel>?> GetAchievements()
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/User/achievements");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<List<UserAchievementModel>>(_options);
    }

    public async Task<List<LeaderboardUserModel>?> GetLeaderboard()
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/User/leaderboard");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<List<LeaderboardUserModel>>(_options);
    }

    public async Task<bool> CreateQuiz(object quiz)
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.PostAsJsonAsync("/api/Quiz", quiz);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> CreateCodeTask(object codeTask)
    {
        var token = await AuthStorage.GetToken();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.PostAsJsonAsync("/api/CodeTask", codeTask);

        return response.IsSuccessStatusCode;
    }
}