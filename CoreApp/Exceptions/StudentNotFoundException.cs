namespace CoreApp.Exceptions;

public class StudentNotFoundException : Exception
{
    public StudentNotFoundException(string msg): base(msg)
    {
    }
}
