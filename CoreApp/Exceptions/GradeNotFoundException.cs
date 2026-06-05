namespace CoreApp.Exceptions;

public class GradeNotFoundException : Exception
{
    public GradeNotFoundException(string msg): base(msg)
    {
    }
}
