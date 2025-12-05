using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSOService.Domain.Entities;

namespace SSOService.Infrastructure.Data.Configurations
{
    public class UserDivisionConfiguration : IEntityTypeConfiguration<UserDivision>
    {
        public void Configure(EntityTypeBuilder<UserDivision> builder)
        {
            builder.HasKey(ud => new { ud.UserId, ud.DivisionId });

            builder.HasOne(ud => ud.User)
                .WithMany(u => u.UserDivisions)
                .HasForeignKey(ud => ud.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ud => ud.Division)
                .WithMany(d => d.UserDivisions)
                .HasForeignKey(ud => ud.DivisionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
