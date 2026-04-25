using ThiTracNghiem.Web.Entities;

namespace ThiTracNghiem.Web.Models.Dashboard;

public class DashboardViewModel
{
    public string Role { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int SubjectCount { get; set; }
    public int QuestionCount { get; set; }
    public int SessionCount { get; set; }
    public int UserCount { get; set; }
    public int StudentCount { get; set; }
    public List<Subject> ManagedSubjects { get; set; } = [];
    public List<ExamSession> ManagedSessions { get; set; } = [];
    public List<ExamSession> AvailableSessions { get; set; } = [];
    public List<ExamAttempt> RecentAttempts { get; set; } = [];
}
