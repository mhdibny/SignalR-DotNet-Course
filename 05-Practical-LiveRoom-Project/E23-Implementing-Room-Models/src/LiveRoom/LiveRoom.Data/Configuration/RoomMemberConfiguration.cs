#region Usings

using LiveRoom.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

#endregion

namespace LiveRoom.Data.Configuration
{
    public class RoomMemberConfiguration : IEntityTypeConfiguration<RoomMember>
    {
        public void Configure(EntityTypeBuilder<RoomMember> builder)
        {
            builder.ToTable("RoomMembers");

            builder.HasKey(member => new
            {
                member.RoomId,
                member.UserId
            });

            builder.Property(member => member.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(member => member.JoinedAtUtc)
                .IsRequired();

            //relations
            builder.HasOne(member => member.User)
                .WithMany()
                .HasForeignKey(member => member.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(member => member.UserId);

        }
    }
}
