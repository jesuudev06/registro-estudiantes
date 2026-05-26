using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentRegistration.Domain.Entities;

namespace StudentRegistration.Infrastructure.Data.Configurations;

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("subjects");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Credits).HasColumnName("credits").HasDefaultValue(3);
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");

        var seed = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        builder.HasData(
            new Subject { Id = 1, Name = "Matemáticas", Credits = 3, CreatedAt = seed, UpdatedAt = seed },
            new Subject { Id = 2, Name = "Estadística", Credits = 3, CreatedAt = seed, UpdatedAt = seed },
            new Subject { Id = 3, Name = "Física", Credits = 3, CreatedAt = seed, UpdatedAt = seed },
            new Subject { Id = 4, Name = "Química", Credits = 3, CreatedAt = seed, UpdatedAt = seed },
            new Subject { Id = 5, Name = "Programación", Credits = 3, CreatedAt = seed, UpdatedAt = seed },
            new Subject { Id = 6, Name = "Estructuras de Datos", Credits = 3, CreatedAt = seed, UpdatedAt = seed },
            new Subject { Id = 7, Name = "Historia", Credits = 3, CreatedAt = seed, UpdatedAt = seed },
            new Subject { Id = 8, Name = "Geografía", Credits = 3, CreatedAt = seed, UpdatedAt = seed },
            new Subject { Id = 9, Name = "Inglés", Credits = 3, CreatedAt = seed, UpdatedAt = seed },
            new Subject { Id = 10, Name = "Comunicación", Credits = 3, CreatedAt = seed, UpdatedAt = seed }
        );
    }
}
