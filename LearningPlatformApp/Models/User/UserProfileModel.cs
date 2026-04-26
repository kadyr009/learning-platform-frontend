using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningPlatformApp.Models.User;
public class UserProfileModel
{
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public int Xp { get; set; }
    public int Level { get; set; }
    public int CompletedLessons { get; set; }
    public int AchievementsCount { get; set; }
}
