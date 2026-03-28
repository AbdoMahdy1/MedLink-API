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
    internal class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> R)
        {
            R.ToTable("Reviews");

            R.HasKey(r => r.Id);

            R.Property(r => r.Rating)
                .IsRequired();

            R.Property(r => r.Comment)
                .HasMaxLength(500);
        }
    }
}
