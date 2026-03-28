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
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> O)
        {
            O.ToTable("Orders");

            O.HasKey(o => o.Id);

            O.Property(o => o.Type)
                .IsRequired()
                .HasMaxLength(50);

            O.Property(o => o.Address)
                .IsRequired()
                .HasMaxLength(200);

            O.Property(O => O.Description)
                .HasMaxLength(500);

            O.Property(o => o.Status)
                .IsRequired()
                .HasMaxLength(20);

            O.Property(o => o.TotalPrice)
                .IsRequired();

            O.Property(o => o.Date)
                .IsRequired();
        }
    }
}
