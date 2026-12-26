using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace clinicSystem.configurations
{
    public class clinicConfiguration : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(100);
            builder.HasIndex(x => x.Name).IsUnique();

            builder.Property(x => x.Specialty).HasMaxLength(100);
            builder.Property(x => x.Location).HasMaxLength(200);
            builder.Property(x => x.Phone).HasMaxLength(20);

        }
    }
}