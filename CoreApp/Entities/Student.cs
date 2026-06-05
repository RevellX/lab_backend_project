namespace CoreApp.Entities;

public class Student : Person
{
    public string AlbumId {get; set;}
    public int YearOfStudy {get; set;}
    public Guid? DegreeProgramId { get; set; }
    public DegreeProgram? DegreeProgram {get; set;}
    public Guid? EnrollmentYearId { get; set; }
    public AcademicYear? EnrollmentYear {get; set;}
    public StudentStatus Status {get; set;}
    public List<Grade> Grades;
    public string ProgramName {get; set;}

    public Student()
    {
        Grades = new List<Grade>();
    }
    
    
}
