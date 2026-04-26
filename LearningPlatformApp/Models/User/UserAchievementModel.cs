using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningPlatformApp.Models.User;
public class UserAchievementModel
{
    public int Id { get; set; }
    public AchievementModel Achievement { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class AchievementModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
}
