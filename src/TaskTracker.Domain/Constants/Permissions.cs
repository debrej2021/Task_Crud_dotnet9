namespace TaskTracker.Domain.Constants;

public static class Permissions
{
    // Task permissions
    public const string TasksRead = "tasks.read";
    public const string TasksWrite = "tasks.write";
    public const string TasksDelete = "tasks.delete";
    
    // Admin permissions
    public const string UsersManage = "users.manage";
    public const string AdminAccess = "admin.access";
}

public static class Policies
{
    public const string RequireTasksRead = "RequireTasksRead";
    public const string RequireTasksWrite = "RequireTasksWrite";
    public const string RequireTasksDelete = "RequireTasksDelete";
    public const string RequireAdminRole = "RequireAdminRole";
}


