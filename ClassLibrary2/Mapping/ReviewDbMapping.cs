using Microsoft.EntityFrameworkCore;
using HomeFinish.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFinish.DataAccess.Mapping
{
    internal class ReviewDbMapping : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews");
            builder.HasKey(x => x.ReviewId);

            builder.Property(x => x.Comment).IsRequired();
            builder.Property(x => x.Rating);
            builder.Property(x => x.ReviewDate).IsRequired();

            builder.HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Store)
                .WithMany() // أو .WithMany(s => s.Reviews) لو أضفتيها
                .HasForeignKey(r => r.StoreId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
