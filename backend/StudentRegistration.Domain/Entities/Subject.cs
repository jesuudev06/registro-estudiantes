namespace StudentRegistration.Domain.Entities;

public class Subject : AuditableEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Credits { get; set; } = 3;
    public ICollection<ProfessorSubject> ProfessorSubjects { get; set; } = new List<ProfessorSubject>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
