namespace LearningPlatformApp.Models.Course;

public enum LessonType
{
    Theory = 0,
    Quiz = 1,
    Code = 2
}

public class CourseDetails
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<ModuleModel> Modules { get; set; } = new();
    public int ProgressPercent { get; set; }
}

public class ModuleModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Order { get; set; }
    public List<LessonModel> Lessons { get; set; } = new();
}

public class LessonModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsCompleted { get; set; }
    public LessonType Type { get; set; }
}
