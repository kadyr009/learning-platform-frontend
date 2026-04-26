using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningPlatformApp.Models.User;

public class LeaderboardUserModel
{
    public string Username { get; set; } = string.Empty;
    public int Xp { get; set; }
    public int Level { get; set; }
    public int Rank { get; set; }
}
