using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Infrastructure.Persistence.Configuration
{
    public class ProjectTaskConfiguration: IEntityTypeConfiguration<ProjectTask>
    {
        public void Configure(EntityTypeBuilder<ProjectTask> builder)
        {
            builder.ToTable("tasks");
            builder.HasKey(task => task.Id);
            builder.Property(task => task.Id).HasColumnName("id").ValueGeneratedNever();
            builder.Property(task => task.ProjectId).HasColumnName("project_id");           
            builder.Property(task => task.Title).HasColumnName("title").HasMaxLength(100).IsRequired();
            builder.Property(task => task.IsCompleted).HasColumnName("is_completed");
            builder.HasOne<Project>()
                .WithMany()
                .HasForeignKey(task => task.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
