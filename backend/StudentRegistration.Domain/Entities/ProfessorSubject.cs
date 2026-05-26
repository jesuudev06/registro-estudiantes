namespace StudentRegistration.Domain.Entities;

public class ProfessorSubject : AuditableEntity
{
    public int Id { get; set; }
    public int ProfessorId { get; set; }
    public int SubjectId { get; set; }
    public Professor Professor { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
}
