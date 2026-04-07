using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
        .IsRequired()
        .HasMaxLength(150);

        builder.Property(s => s.Email)
        .IsRequired()
        .HasMaxLength(150);

        builder.Property(s => s.Age)
        .IsRequired();

        builder.HasMany(s => s.Enrollments)
        .WithOne(e => e.Student)
        .HasForeignKey(e => e.StudentId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}
