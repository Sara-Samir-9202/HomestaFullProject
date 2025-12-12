using Microsoft.EntityFrameworkCore;
using HomeFinish.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFinish.DataAccess.Mapping
{
    internal class ReviewDbMapping : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Review").HasKey(x => x.ReviewId);
            
            builder.Property(x => x.Comment).IsRequired();
            builder.Property(x => x.Rating).HasMaxLength(1000);
            builder.Property(x => x.ReviewDate).IsRequired();
         
            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Store)
               .WithMany()
               .HasForeignKey(x => x.StoreId)
               .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
