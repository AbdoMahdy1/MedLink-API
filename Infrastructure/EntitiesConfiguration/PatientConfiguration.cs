using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.EntitiesConfiguration
{
    internal class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> P)
        {
            P.ToTable("Patients");

            P.HasKey(p => p.Id);

            P.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            P.Property(p => p.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            P.Property(p => p.Email)
                .IsRequired()
                .HasMaxLength(100);

            P.Property(p => p.Address)
                .IsRequired()
                .HasMaxLength(200);

            P.Property(p => p.Age)
                .IsRequired();

            P.Property(p => p.Gender)
                .IsRequired()
                .HasMaxLength(10);

            P.HasOne(p => p.User)
                .WithOne()
                .HasForeignKey<Patient>(p => p.Id)
                .OnDelete(DeleteBehavior.Restrict);

            P.HasMany(p => p.Orders)
                .WithOne(o => o.Patient)
                .HasForeignKey(o => o.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            P.HasMany(p => p.Reviews)
                .WithOne(r => r.Patient)
                .HasForeignKey(r => r.PatientId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
