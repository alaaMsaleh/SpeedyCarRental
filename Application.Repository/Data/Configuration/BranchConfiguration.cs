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
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Id)
                .UseIdentityColumn(1, 1);

            builder.Property(b => b.Name)
                .IsRequired()
                .HasColumnType("varchar")
                .HasMaxLength(50);
            builder.Property(b => b.City)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(50);

            builder.Property(b => b.Address)
              .IsRequired()
              .HasColumnType("varchar")
              .HasMaxLength(100);

            builder.Property(b => b.PhoneNumber)
             .IsRequired()
             .HasMaxLength(15);

           



        }
    }
}
