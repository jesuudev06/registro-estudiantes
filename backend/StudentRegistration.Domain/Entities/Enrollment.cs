namespace StudentRegistration.Domain.Entities;

public class Enrollment : AuditableEntity
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public Student Student { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
}
