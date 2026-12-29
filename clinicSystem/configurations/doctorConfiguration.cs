using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace clinicSystem.configurations
{
    public class doctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(f => f.FullName).IsRequired().HasMaxLength(100);
            builder.HasIndex(x => x.FullName).IsUnique();

            builder.Property(f => f.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(f => f.Phone).IsUnique();

            builder.HasOne(x => x.Clinic)
            .WithMany(x => x.doctors)
            .HasForeignKey(x => x.clinicId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}