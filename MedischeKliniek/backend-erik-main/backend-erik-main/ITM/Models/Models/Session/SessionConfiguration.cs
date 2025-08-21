using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lionsgate_setup.src.Models.Session
{
    public class SessionConfiguration : IEntityTypeConfiguration<model.Session.Session>
    {
        public void Configure(EntityTypeBuilder<model.Session.Session> builder)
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
}