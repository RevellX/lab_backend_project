namespace CoreApp.Entities;

public class Course : EntityBase
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string EctsCredits { get; set; }
    public CompletionType CompletionType { get; set; }
    public Semester Semester { get; set; }
    public Guid AcademicYearId { get; set; }
    public AcademicYear? AcademicYear { get; set; }
    public Guid DegreeProgramId { get; set; }
    public DegreeProgram? DegreeProgram { get; set; }
    private List<Student> _enrollments;
    public IReadOnlyList<Student> Enrollments => _enrollments;

    public Course()
    {
        _enrollments = new List<Student>();
    }

    public void EnrollStudent(Student student)
    {
        if (_enrollments.All(enrollment => enrollment.Id != student.Id))
        {
            _enrollments.Add(student);
        }
    }

    public bool RemoveStudent(Guid studentId)
    {
        return _enrollments.RemoveAll(enrollment => enrollment.Id == studentId) > 0;
    }
}
