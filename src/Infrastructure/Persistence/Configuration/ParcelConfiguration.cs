using Domain.Entities.Parcels;
using Domain.Entities.ProductEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configuration
{
    public class ParcelConfiguration : IEntityTypeConfiguration<Parcel>
    {
        public void Configure(EntityTypeBuilder<Parcel> builder)
        {
            builder.Property(x => x.Uniquecode).HasMaxLength(24);
            builder.Property(x => x.Description).HasMaxLength(200);
            builder.Property(x => x.Summary).HasMaxLength(100);
            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.CreatedBy);
            builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.lastModifiedBy);

            builder.OwnsOne(x => x.Senders, a =>
            {
                a.WithOwner();
            });
            builder.OwnsOne(x => x.Receivers, a =>
            {
                a.WithOwner();
            });
        }
    }
}
