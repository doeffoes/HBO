using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities
{
    public class UserConfiguration : IEntityTypeConfiguration<User.User>
    {
        public void Configure(EntityTypeBuilder<User.User> builder)
        {
            builder.ToTable("user");

            builder.HasKey(u => u.BSN);

            builder.HasIndex(u => u.UserName)
                   .IsUnique(); // Unieke index op UserName

            builder.Property(u => u.UserType)
                .IsRequired()
                .HasMaxLength(50)
                .HasConversion<string>(); // Max lengte als je dat wilt specificeren

            builder.Property(u => u.BSN)
                .ValueGeneratedNever(); // Zorg ervoor dat BSN niet automatisch wordt gegenereerd

            builder.ToTable(t => t.HasCheckConstraint("CK_User_UserType", "UserType IN ('Patient', 'MedicalProfessional')"));
            builder.ToTable(t => t.HasCheckConstraint("CK_User_Province", "Province IN ('Groningen', 'Friesland', 'Drenthe', 'Overijssel', 'Flevoland', 'Gelderland', 'Utrecht', 'Noord-Holland', 'Zuid-Holland', 'Zeeland', 'Noord-Brabant', 'Limburg')"));
        }
    }
}