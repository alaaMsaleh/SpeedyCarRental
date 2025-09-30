using Application.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Data.Configuration
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id).UseIdentityColumn(1, 1);
           
            builder.Property(c => c.Brand)
                .IsRequired(true)
                .HasMaxLength(50)
                .HasColumnType("varchar");

            builder.Property(c=>c.Model)
                 .IsRequired(true)
                .HasMaxLength(50)
                .HasColumnType("varchar");

            builder.Property(c => c.Year)
                .IsRequired(true)
                .HasColumnType("date");

            builder.Property(c => c.PricePerDay)
                .HasPrecision(18, 2)
                .IsRequired()
                .HasDefaultValue(0);

           builder.Property(c => c.IsAvailable)
              .IsRequired()
              .HasDefaultValue(true);

            builder.HasOne(c => c.branch)
                .WithMany(b => b.Car)
                .HasForeignKey(c => c.Branch)
                .OnDelete(DeleteBehavior.SetNull);

          //builder.HasCheckConstraint("CK_Vehicle_PricePerDay", "[PricePerDay] >= 0");
        }
    }
}
