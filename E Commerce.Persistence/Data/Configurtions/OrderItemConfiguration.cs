using E_Commerce.Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.Configurtions
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {

            builder.OwnsOne(x => x.Product, OEntiy=>
            {
                OEntiy.Property(x => x.ProductName)
                .HasMaxLength(100);

                OEntiy.Property(x => x.PictureUrl)
                .HasMaxLength(200); 

            }); 

            builder.Property(X => X.Price)
                 .HasPrecision(8, 2);

          

        }
    }
}
