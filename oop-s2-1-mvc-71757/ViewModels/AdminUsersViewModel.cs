namespace oop_s2_1_mvc_71757.ViewModels;

public class AdminUsersViewModel
{
    public IReadOnlyList<AdminUserItemViewModel> Users { get; init; } = Array.Empty<AdminUserItemViewModel>();
    public IReadOnlyList<string> AllRoles { get; init; } = Array.Empty<string>();
}

public class AdminUserItemViewModel
{
    public string UserId { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public IReadOnlyList<string> Roles { get; init; } = Array.Empty<string>();
}
