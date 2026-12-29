#region Usings

using LiveRoom.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

#endregion

namespace LiveRoom.Data.Configuration
{
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.ToTable("Rooms");

            builder.HasKey(room => room.Id);

            builder.Property(room => room.Id)
                .ValueGeneratedNever();

            builder.Property(room => room.Name)
                .IsRequired()
                .HasMaxLength(80);

            builder.Property(room => room.Description)
                .HasMaxLength(500);

            builder.Property(room => room.OwnerId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(room => room.AccessType)
                .IsRequired();

            builder.Property(room => room.PasswordHash)
                .HasMaxLength(1000);

            builder.Property(room => room.JoinTokenHash)
                .IsRequired()
                .HasMaxLength(64);

            builder.Property(room => room.CreatedAtUtc)
                .IsRequired();

            builder.Property(room => room.JoinTokenHash)
                .IsUnicode();

            builder.HasIndex(room => room.OwnerId);

            //relations
            builder.HasOne(room => room.Owner)
                .WithMany()
                .HasForeignKey(room => room.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(room => room.Members)
                .WithOne(member => member.Room)
                .HasForeignKey(member => member.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
