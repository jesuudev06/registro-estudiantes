using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentRegistration.Domain.Entities;

namespace StudentRegistration.Infrastructure.Data.Configurations;

public class ProfessorSubjectConfiguration : IEntityTypeConfiguration<ProfessorSubject>
{
    public void Configure(EntityTypeBuilder<ProfessorSubject> builder)
    {
        builder.ToTable("professor_subjects");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.ProfessorId).HasColumnName("professor_id");
        builder.Property(x => x.SubjectId).HasColumnName("subject_id");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");

        builder.HasOne(x => x.Professor).WithMany(x => x.ProfessorSubjects).HasForeignKey(x => x.ProfessorId);
        builder.HasOne(x => x.Subject).WithMany(x => x.ProfessorSubjects).HasForeignKey(x => x.SubjectId);

        var seed = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        builder.HasData(
            new ProfessorSubject { Id = 1, ProfessorId = 1, SubjectId = 1, CreatedAt = seed, UpdatedAt = seed },
            new ProfessorSubject { Id = 2, ProfessorId = 1, SubjectId = 2, CreatedAt = seed, UpdatedAt = seed },
            new ProfessorSubject { Id = 3, ProfessorId = 2, SubjectId = 3, CreatedAt = seed, UpdatedAt = seed },
            new ProfessorSubject { Id = 4, ProfessorId = 2, SubjectId = 4, CreatedAt = seed, UpdatedAt = seed },
            new ProfessorSubject { Id = 5, ProfessorId = 3, SubjectId = 5, CreatedAt = seed, UpdatedAt = seed },
            new ProfessorSubject { Id = 6, ProfessorId = 3, SubjectId = 6, CreatedAt = seed, UpdatedAt = seed },
            new ProfessorSubject { Id = 7, ProfessorId = 4, SubjectId = 7, CreatedAt = seed, UpdatedAt = seed },
            new ProfessorSubject { Id = 8, ProfessorId = 4, SubjectId = 8, CreatedAt = seed, UpdatedAt = seed },
            new ProfessorSubject { Id = 9, ProfessorId = 5, SubjectId = 9, CreatedAt = seed, UpdatedAt = seed },
            new ProfessorSubject { Id = 10, ProfessorId = 5, SubjectId = 10, CreatedAt = seed, UpdatedAt = seed }
        );
    }
}
