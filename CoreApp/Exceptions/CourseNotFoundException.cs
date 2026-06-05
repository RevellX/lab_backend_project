namespace CoreApp.Exceptions;

public class CourseNotFoundException : Exception
{
    public CourseNotFoundException(string msg): base(msg)
    {
    }
}
