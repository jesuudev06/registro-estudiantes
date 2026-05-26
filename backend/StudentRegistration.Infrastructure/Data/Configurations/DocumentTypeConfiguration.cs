using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentRegistration.Domain.Entities;

namespace StudentRegistration.Infrastructure.Data.Configurations;

public class DocumentTypeConfiguration : IEntityTypeConfiguration<DocumentType>
{
    public void Configure(EntityTypeBuilder<DocumentType> builder)
    {
        builder.ToTable("document_types");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(10).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        builder.HasIndex(x => x.Code).IsUnique();

        var seed = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        builder.HasData(
            new DocumentType { Id = 1, Code = "CC", Name = "Cédula de Ciudadanía", CreatedAt = seed, UpdatedAt = seed },
            new DocumentType { Id = 2, Code = "TI", Name = "Tarjeta de Identidad", CreatedAt = seed, UpdatedAt = seed },
            new DocumentType { Id = 3, Code = "CE", Name = "Cédula de Extranjería", CreatedAt = seed, UpdatedAt = seed },
            new DocumentType { Id = 4, Code = "PP", Name = "Pasaporte", CreatedAt = seed, UpdatedAt = seed }
        );
    }
}
