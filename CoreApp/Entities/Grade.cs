namespace CoreApp.Entities;

public class Grade : EntityBase
{
    public Guid StudentId { get; set; }
    public Student Student {get; set;}
    public Guid CourseId { get; set; }
    public Course Course {get; set;}
    public DateTime Date {get; set;}
    public GradeType GradeType {get; set;}
    public Guid? LecturerId { get; set; }
    public Lecturer? Lecturer { get; set; }
    public Guid? AcademicYearId { get; set; }
    public AcademicYear? AcademicYear {get; set;}
    public GradeValue GradeValue {get; set;}
}