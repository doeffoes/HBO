using Lionsgate_setup.src.model.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.User;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.ToTable("user");
        builder.HasIndex(u => u.UserName)
               .IsUnique(); // Unieke index op UserName

        builder.Property(u => u.UserType)
            .IsRequired()
            .HasMaxLength(50); // Max lengte als je dat wilt specificeren


        builder.ToTable("user", t =>
                   {
                       t.HasCheckConstraint("CK_User_UserType", "UserType IN (0, 1, 2, 3)");
                       t.HasCheckConstraint("CK_User_Province", "Province IN (0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11)");
                   });
    }
}
