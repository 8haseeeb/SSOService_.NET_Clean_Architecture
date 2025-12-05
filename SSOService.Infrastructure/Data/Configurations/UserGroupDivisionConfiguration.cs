using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSOService.Domain.Entities;

namespace SSOService.Infrastructure.Data.Configurations
{
    public class UserGroupDivisionConfiguration : IEntityTypeConfiguration<UserGroupDivision>
    {
        public void Configure(EntityTypeBuilder<UserGroupDivision> builder)
        {
            builder.HasKey(ugd => new { ugd.UserId, ugd.GroupId, ugd.DivisionId });

            builder.HasOne(ugd => ugd.User)
                .WithMany(u => u.UserGroupDivisions)
                .HasForeignKey(ugd => ugd.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ugd => ugd.Group)
                .WithMany(g => g.UserGroupDivisions)
                .HasForeignKey(ugd => ugd.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ugd => ugd.Division)
                .WithMany(d => d.UserGroupDivisions)
                .HasForeignKey(ugd => ugd.DivisionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
