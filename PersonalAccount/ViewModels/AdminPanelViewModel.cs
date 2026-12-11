namespace PersonalAccount.ViewModels;

public class AdminPanelStudentViewModel : ViewModel
{
    public int AccountId { get; set; }
    public int GroupId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
}

public class AdminPanelTeacherViewModel : ViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public int AccountId { get; set; }
}

public class AdminPanelGroupViewModel : ViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
}

public class AdminPanelDisciplineViewModel : ViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class AdminPanelViewModel : ViewModel
{
    public List<AdminPanelStudentViewModel> Students { get; set; } = [];
    public List<AdminPanelTeacherViewModel> Teachers { get; set; } = [];
    public List<AdminPanelGroupViewModel> Groups { get; set; } = [];
    public List<AdminPanelDisciplineViewModel> Disciplines { get; set; } = [];
}