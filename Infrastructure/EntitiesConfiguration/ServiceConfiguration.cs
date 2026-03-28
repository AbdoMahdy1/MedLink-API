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
    internal class ServiceConfiguration : IEntityTypeConfiguration<NurseService>
    {
        public void Configure(EntityTypeBuilder<NurseService> S)
        {
            S.ToTable("NurseServices");
            S.HasKey(s => s.Id);

            S.Property(s => s.ServiceName)
                .IsRequired()
                .HasMaxLength(100);

            S.Property(s => s.Price)
                .IsRequired();
        }
    }
}
