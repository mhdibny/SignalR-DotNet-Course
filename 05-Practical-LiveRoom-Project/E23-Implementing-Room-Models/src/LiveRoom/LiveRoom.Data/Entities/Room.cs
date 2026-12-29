namespace LiveRoom.Data.Entities
{
    public class Room
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string OwnerId { get; set; } = string.Empty;

        public ApplicationUser Owner { get; set; } = null!;

        public string? PasswordHash { get; set; }

        public string JoinTokenHash { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }

        public DateTime UpdatedAtUtc { get; set; }

        public RoomAccessType AccessType { get; set; }

        public ICollection<RoomMember> Members { get; set; } = new List<RoomMember>();
    }
}
