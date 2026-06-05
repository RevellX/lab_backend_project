using System.ComponentModel;
using System.Reflection;

namespace CoreApp.Entities;

public enum StudentStatus
{
    Active,
    OnLeave,
    Expelled,
    Graduate
}

public static class StudentStatusExtensions
{
    public static string ToDisplayString(this StudentStatus status)
    {
        return status switch
        {
            StudentStatus.Active => "Active",
            StudentStatus.OnLeave => "OnLeave",
            StudentStatus.Expelled => "Expelled",
            StudentStatus.Graduate => "Graduate",
            _ => status.ToString()
        };
    }
}


