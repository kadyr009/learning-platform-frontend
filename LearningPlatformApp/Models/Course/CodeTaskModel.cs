using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningPlatformApp.Models.Course;
public class CodeTaskModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExpectedOutput { get; set; } = string.Empty;
    public int LessonId { get; set; }
}

public class RunCodeRequest
{
    public int CodeTaskId { get; set; }
    public string SourceCode { get; set; } = string.Empty;
}

public class RunCodeResult
{
    public bool IsCorrect { get; set; }
    public string Output { get; set; } = string.Empty;
}
