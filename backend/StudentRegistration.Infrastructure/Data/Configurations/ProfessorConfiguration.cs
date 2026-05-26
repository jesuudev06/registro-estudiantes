using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentRegistration.Domain.Entities;

namespace StudentRegistration.Infrastructure.Data.Configurations;

public class ProfessorConfiguration : IEntityTypeConfiguration<Professor>
{
    public void Configure(EntityTypeBuilder<Professor> builder)
    {
        builder.ToTable("professors");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");

        var seed = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        builder.HasData(
            new Professor { Id = 1, Name = "Prof. Carlos Mendoza", CreatedAt = seed, UpdatedAt = seed },
            new Professor { Id = 2, Name = "Prof. Ana Rodríguez", CreatedAt = seed, UpdatedAt = seed },
            new Professor { Id = 3, Name = "Prof. Luis Herrera", CreatedAt = seed, UpdatedAt = seed },
            new Professor { Id = 4, Name = "Prof. María Torres", CreatedAt = seed, UpdatedAt = seed },
            new Professor { Id = 5, Name = "Prof. Jorge Ramírez", CreatedAt = seed, UpdatedAt = seed }
        );
    }
}
