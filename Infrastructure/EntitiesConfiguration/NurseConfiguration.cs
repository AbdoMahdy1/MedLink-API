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
    internal class NurseConfiguration : IEntityTypeConfiguration<Nurse>
    {
        public void Configure(EntityTypeBuilder<Nurse> N)
        {
            N.ToTable("Nurses");

            N.HasKey(n => n.Id);

            N.Property(n => n.Name)
                .IsRequired()
                .HasMaxLength(100);

            N.Property(n => n.Age)
                .IsRequired();

            N.Property(n => n.Email)
                .IsRequired()
                .HasMaxLength(100);

            N.Property(n => n.Address)
                .IsRequired()
                .HasMaxLength(200);

            N.Property(n => n.PhoneNumber)
                .HasMaxLength(20);

            N.Property(n => n.Description)
                .HasMaxLength(500);

            N.Property(n => n.Gender)
                .IsRequired()
                .HasMaxLength(10);

            N.Property(n => n.Experience)
                .IsRequired();

            N.HasOne(n => n.User)
                .WithOne()
                .HasForeignKey<Nurse>(n => n.Id)
                .OnDelete(DeleteBehavior.Restrict);

            N.HasMany(n => n.NurseServices)
                .WithOne(ns => ns.Nurse)
                .HasForeignKey(ns => ns.NurseId)
                .OnDelete(DeleteBehavior.Restrict);

            N.HasMany(n => n.Orders)
                .WithOne(o => o.Nurse)
                .HasForeignKey(o => o.NurseId)
                .OnDelete(DeleteBehavior.Restrict);

            N.HasMany(n => n.Reviews)
                .WithOne(r => r.Nurse)
                .HasForeignKey(r => r.NurseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
