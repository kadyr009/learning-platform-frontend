using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningPlatformApp.Models.Course;

public class QuizModel
{
    public int Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public List<QuizOptionModel> Options { get; set; } = new();
}

public class QuizOptionModel
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
}
