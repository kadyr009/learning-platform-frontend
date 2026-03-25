using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using LearningPlatformApp.Models.Auth;
using LearningPlatformApp.Models.Course;

namespace LearningPlatformApp.Services;

public class ApiService
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _options;

    public ApiService(JsonSerializerOptions options)
    {
        _client = new HttpClient();
        _client.BaseAddress = new Uri("http://10.238.118.71:5069");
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
            order = 1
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
            order = lesson.Order
        };

        var response = await _client.PutAsJsonAsync(
            $"api/Lesson/{lesson.Id}",
            data
        );

        return response.IsSuccessStatusCode;
    }
}