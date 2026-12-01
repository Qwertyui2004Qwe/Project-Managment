using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Infrastructure.Persistence.Configuration
{
    public class ProjectConfiguration: IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("projects");
            builder.HasKey(project => project.Id);
            builder.Property(project => project.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();
            builder.Property(project => project.Name)
                .HasColumnName("name")
                .HasMaxLength(100).IsRequired();
            builder.Property(project => project.Description)
                .HasColumnName("description")
                .HasMaxLength(500);
           builder.Property(project => project.IsArchived)
                .HasColumnName("is_archived");
        }
    }
}
