using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Entities.Session;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("session");
        // Primary Key
        builder.HasKey(p => p.SessionId);
        // Foreign Key for User
        builder.HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.BSN)
            .OnDelete(DeleteBehavior.Cascade);
        // Configure UserName property
        builder.Property(p => p.UserName)
            .IsRequired();
    }
}
